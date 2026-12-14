using System;
using System.IO;
using System.Linq;

namespace DesktopRogue
{
    internal static class ProgressChecks
    {
        static void Check(bool ok,string what)
        {
            if (!ok) throw new InvalidOperationException("Progress: "+what);
        }

        static readonly V Zero=new V();
        public static void Run()
        {
            foreach(Cue c in Enum.GetValues(typeof(Cue)))
            {
                if(c==Cue.None) continue;
                float[] pcm=Synth.Render(c);
                Check(pcm.All(s=>Math.Abs(s)<1) && pcm.Any(s=>Math.Abs(s)>.05f) &&
                    pcm[0]==0 && pcm[pcm.Length-1]==0,"bad audio "+c);
            }
            for(int t=0;t<Catalog.LastFloor+2;t++)
            {
                var song=Synth.Score(t);
                Check(song[0]==0 && song[song.Length-1]==0 && song.Max()>.1f && song.All(s=>Math.Abs(s)<.6),"music loop");
            }
            var keys=new Preferences { Row=0 };
            Check(!keys.Bind(UnityEngine.KeyCode.S) && !keys.Bind(UnityEngine.KeyCode.K) &&
                keys.Bind(UnityEngine.KeyCode.Z),"key conflicts");
            keys.ResetKeys();
            Check(keys.Keys[0]==UnityEngine.KeyCode.W && !keys.Bind(UnityEngine.KeyCode.I) &&
                !keys.Bind(UnityEngine.KeyCode.R) && !keys.Bind(UnityEngine.KeyCode.M),"reset and reserved keys");
            var p=new Progress();
            p.Cycle(1);
            Check(p.Gift==-1,"locked gift");
            var g=p.Begin(101,Hero.Lantern);
            g.Tick(Zero,new V(1,0),false);
            Check(g.Events==Cue.Shot,"shot");
            g.Tick(Zero,Zero,false,true);
            Check(g.Events==Cue.None,"failed charm should be silent");
            byte[] start=p.Run;
            for(int i=0;i<3;i++)
            {
                g.Here=g.Rooms.First(r=>r.Kind==RoomKind.Battle && !r.Clear);
                g.Here.Visited=true;
                g.Player=Room.Center;
                g.Tick(Zero,Zero,false);
                Check(!p.Observe(g,out _) && p.Run==start,"combat changed checkpoint");
                g.Here.Enemies.Clear();
                g.Here.Enemies.Add(new Enemy(Monster.Wisp,g.Player,1,1));
                g.Tick(Zero,Zero,true);
                Check(p.Observe(g,out var reward) && (reward!=null)==(i==2),"clear milestone");
                int rewards=g.Here.Drops.Count;
                g=Game.Restore(p.Run);
                Check(g.State==Phase.Paused && g.Here.Clear && rewards>=3 && g.Here.Drops.Count==rewards,"restore clear");
                g.Pause();
                g.Tick(Zero,Zero,false);
                Check(!p.Observe(g,out _) && p.Clears==i+1,"duplicate clear");
                start=p.Run;
            }

            var secret=g.Rooms.Single(r=>r.Kind==RoomKind.Secret);
            g.Here=secret.Exits.First(r=>r!=null);
            g.Here.Visited=true;
            g.Here.Enemies.Clear();
            int dir=Array.IndexOf(g.Here.Exits,secret);
            g.Player=g.Here.Door(dir)-Room.Directions[dir]*7;
            g.Tick(Zero,Zero,true);
            g.Tick(Room.Directions[dir],Zero,false);
            Check(p.Observe(g,out var name) && name=="磁石","hidden room");
            g.Player=Room.Center;
            g.Tick(Zero,Zero,false);
            Check(p.Observe(g,out _) && g.Inventory.Sum()==1,"pickup");
            g=Game.Restore(p.Run);
            Check(!g.Here.Sealed && g.Here.Drops.Count==2 && g.Inventory.Sum()==1,"duplicate loot");
            g.Pause();
            g.Here=g.Rooms.Single(r=>r.Kind==RoomKind.Shop);
            g.Here.Visited=true;
            g.Coins=4;
            g.Player=g.Here.Drops.Single(d=>d.Kind==Loot.Charm).Pos;
            g.Tick(Zero,Zero,false);
            Check(p.Observe(g,out _) && g.Events==Cue.Sale,"shop");
            var restored=Game.Restore(p.Run);
            Check(restored.Active==g.Active && restored.Coins==0 && restored.Here.Drops.Count==3,"purchase");
            Check(restored.Snapshot().SequenceEqual(p.Run),"round trip");

            for(int f=1;f<=Catalog.LastFloor;f++)
            {
                g.Here=g.Rooms.Single(r=>r.Kind==RoomKind.Boss);
                g.Here.Visited=true;
                g.Player=Room.Center;
                g.Here.Enemies[0].Hp=0;
                g.Tick(Zero,Zero,false);
                Check(p.Observe(g,out var gift) && p.Keepers==f,"keeper");
                if(f==1) Check(gift=="月环","boss gift");
                if(f==Catalog.LastFloor)
                {
                    Check(gift=="双月" && !p.HasRun && p.Wins==1 && !p.Observe(g,out _),"one win");
                    break;
                }
                var copy=Game.Restore(p.Run);
                copy.Pause();
                foreach(Game run in new[]{g,copy})
                {
                    for(int i=0;i<40;i++) run.Tick(Zero,Zero,false);
                    run.Player=run.Here.Drops[f%2].Pos;
                    run.Tick(new V(1,0),Zero,false);
                }
                Check(g.Floor==f+1 && g.Snapshot().SequenceEqual(copy.Snapshot()),"next map RNG");
                g=copy;
                Check(p.Observe(g,out _),"save on descent");
            }
            for(int i=0;i<4;i++)
            {
                p.Cycle(1);
                g=p.Begin(21,Hero.Falcon);
                Check(g.Count(Progress.Gifts[i])==1 && g.Inventory.Sum()==1 &&
                    g.Shield==(i==2 ? 1 : 0),"new run gift");
            }
            g.Hp=1;
            g.Invincible=0;
            g.Here.Enemies.Add(new Enemy(Monster.Wisp,g.Player,1,1));
            g.Tick(Zero,Zero,false);
            Check(p.Observe(g,out _) && !p.HasRun && !p.Observe(g,out _) && p.Losses==1,"one death");
            Disk();
        }

        static void Disk()
        {
            string folder=Path.Combine(Path.GetTempPath(),"EmberChecks-"+Guid.NewGuid().ToString("N"));
            string file=Path.Combine(folder,"journey.sav");
            try
            {
                var store=new SaveStore(folder);
                store.Data.Volume=4;
                store.Data.Muted=true;
                store.Data.Clears=3;
                store.Data.Cycle(1);
                store.Data.Capture(new Game(999,Hero.Falcon) { Kills=65 });
                Check(store.Save(),"write v11 fixture");
                var legacy11=File.ReadAllBytes(file);
                legacy11[4]=11;
                using(var sha=System.Security.Cryptography.SHA256.Create())
                    sha.ComputeHash(legacy11,0,legacy11.Length-32).CopyTo(legacy11,legacy11.Length-32);
                File.WriteAllBytes(file,legacy11);
                var v11=new SaveStore(folder);
                var grown=Game.Restore(v11.Data.Run);
                Check(v11.Notice=="" && grown.Points==2 && grown.Learn(true),"v11 retroactive points");
                v11.Data.Capture(grown);
                Check(v11.Save() && Game.Restore(new SaveStore(folder).Data.Run).HeartRank==1,"v12 disk mastery");
                store.Data.Capture(new Game(999,Hero.Oracle,false,false,true,true,true,false));
                Check(store.Save(),"write v10 fixture");
                var oldNight=File.ReadAllBytes(file);
                oldNight[4]=10;
                using(var sha=System.Security.Cryptography.SHA256.Create())
                    sha.ComputeHash(oldNight,0,oldNight.Length-32).CopyTo(oldNight,oldNight.Length-32);
                File.WriteAllBytes(file,oldNight);
                var v10=new SaveStore(folder);
                Check(v10.Notice=="" && v10.Data.HasRun && v10.Save(),"v10 migration");
                var priorNight=Game.Restore(new SaveStore(folder).Data.Run);
                Check(priorNight.Night && !priorNight.Ecology && priorNight.Rooms.Count==21 &&
                    priorNight.Rooms.All(r=>!r.Clockwork),"v10 layout");
                byte[] PriorFormat()
                {
                    var data=File.ReadAllBytes(file);
                    return data.Take(41).Concat(data.Skip(45)).ToArray();
                }
                store.Data.Capture(new Game(999,Hero.Oracle,false,false,true,true,false));
                Check(store.Save(),"write v9 fixture");
                var stars=PriorFormat();
                stars[4]=9;
                using(var sha=System.Security.Cryptography.SHA256.Create())
                    sha.ComputeHash(stars,0,stars.Length-32).CopyTo(stars,stars.Length-32);
                File.WriteAllBytes(file,stars);
                var v9=new SaveStore(folder);
                Check(v9.Notice=="" && v9.Data.HasRun && v9.Save(),"v9 migration");
                var priorStars=Game.Restore(new SaveStore(folder).Data.Run);
                Check(!priorStars.Night && priorStars.Rooms.Count==19 &&
                    priorStars.Rooms.Any(r=>r.Kind==RoomKind.Observatory),"v9 layout");
                store.Data.Capture(new Game(999,Hero.Oracle,false,false,true,false));
                Check(store.Save(),"write v8 fixture");
                var annex=PriorFormat();
                annex[4]=8;
                using(var sha=System.Security.Cryptography.SHA256.Create())
                    sha.ComputeHash(annex,0,annex.Length-32).CopyTo(annex,annex.Length-32);
                File.WriteAllBytes(file,annex);
                var v8=new SaveStore(folder);
                Check(v8.Notice=="" && v8.Data.HasRun && v8.Save(),"v8 migration");
                var previous=Game.Restore(new SaveStore(folder).Data.Run);
                Check(previous.Rooms.Count==18 && previous.Rooms.All(r=>r.Layout==0) &&
                    previous.Rooms.Any(r=>r.Kind==RoomKind.Forge),"v8 map after resave");
                store.Data.Capture(new Game(999,Hero.Oracle,false,false,false));
                Check(store.Save(),"write v7 fixture");
                var multi=PriorFormat();
                multi[4]=7;
                using(var sha=System.Security.Cryptography.SHA256.Create())
                    sha.ComputeHash(multi,0,multi.Length-32).CopyTo(multi,multi.Length-32);
                File.WriteAllBytes(file,multi);
                var v7=new SaveStore(folder);
                Check(v7.Notice=="" && v7.Data.HasRun && v7.Save(),"v7 migration");
                var oldMulti=Game.Restore(new SaveStore(folder).Data.Run);
                Check(oldMulti.Rooms.Count==16 && oldMulti.Rooms.Any(r=>r.Cells==3) &&
                    oldMulti.Rooms.All(r=>r.Containers.Count==0),"v7 map after resave");
                store.Data.Capture(new Game(999,Hero.Oracle,false,true));
                Check(store.Save(),"write v6 fixture");
                var expanded=PriorFormat();
                expanded[4]=6;
                using(var sha=System.Security.Cryptography.SHA256.Create())
                    sha.ComputeHash(expanded,0,expanded.Length-32).CopyTo(expanded,expanded.Length-32);
                File.WriteAllBytes(file,expanded);
                var v6=new SaveStore(folder);
                Check(v6.Notice=="" && v6.Data.HasRun && v6.Save(),"v6 migration");
                var prior=Game.Restore(new SaveStore(folder).Data.Run);
                Check(prior.Rooms.Count==16 && prior.Rooms.All(r=>r.Cells==1) &&
                    prior.Rooms.Any(r=>r.Shape==RoomShape.Gallery),"v6 map after resave");
                store.Data.Capture(new Game(999,Hero.Oracle,true));
                Check(store.Save() && store.Save(),"atomic replace");
                var read=new SaveStore(folder);
                Check(read.Data.Muted && read.Data.Volume==4 && read.Data.Gift==0 &&
                    Game.Restore(read.Data.Run).Character==Hero.Oracle,"disk reload");
                var bytes=PriorFormat();
                Check(bytes[4]==12,"save format");
                // Versions 1–3 had no trial counter between gift and snapshot length.
                bytes[4]=5;
                using(var sha=System.Security.Cryptography.SHA256.Create())
                    sha.ComputeHash(bytes,0,bytes.Length-32).CopyTo(bytes,bytes.Length-32);
                File.WriteAllBytes(file,bytes);
                var oldGame=Game.Restore(new SaveStore(folder).Data.Run);
                Check(oldGame.Rooms.Count==10 && oldGame.Rooms.All(x=>x.Shape==RoomShape.Standard),"v5 map");
                bytes[4]=4;
                using(var sha=System.Security.Cryptography.SHA256.Create())
                    sha.ComputeHash(bytes,0,bytes.Length-32).CopyTo(bytes,bytes.Length-32);
                File.WriteAllBytes(file,bytes);
                Check(new SaveStore(folder).Data.HasRun,"v4 migration");
                var legacy=bytes.Take(37).Concat(bytes.Skip(41)).ToArray();
                for(int v=1;v<=3;v++)
                {
                    bytes=legacy.ToArray();
                    bytes[4]=(byte)v;
                    using(var sha=System.Security.Cryptography.SHA256.Create())
                        sha.ComputeHash(bytes,0,bytes.Length-32).CopyTo(bytes,bytes.Length-32);
                    File.WriteAllBytes(file,bytes);
                    read=new SaveStore(folder);
                    Check(read.Notice=="" && read.Data.HasRun && read.Save(),"migrate profile");
                    bytes=File.ReadAllBytes(file);
                    Check(bytes[4]==12 && read.Data.Trials==0 && read.Data.Gift==0 &&
                        Game.Restore(read.Data.Run).Seed==999,"migrated version");
                }
                var other=new SaveStore(folder,1);
                Check(!other.Exists && !other.Data.HasRun && !other.Data.Unlocked(0),"slot isolation");
                Check(!SessionBridge.Allowed(other,StartMode.Continue) && SessionBridge.Allowed(other,StartMode.Select),"empty slot launch");
                var g=other.Data.Begin(801,Hero.Lantern);
                Check(SessionBridge.Allowed(other,StartMode.Continue) &&
                    Game.Restore(other.Data.Run).State==Phase.Paused,"resume paused");
                g.Here=g.Rooms.Single(r=>r.Kind==RoomKind.Trial);
                g.Here.Visited=true;
                for(int i=0;i<6 && !g.Here.Clear;i++)
                {
                    foreach(var enemy in g.Here.Enemies) enemy.Hp=0;
                    g.Tick(Zero,Zero,false);
                }
                Check(other.Data.Observe(g,out var gift) && gift==Catalog.Items[(int)Relic.Focus].Name &&
                    other.Data.Trials==1 && other.Data.Clears==0,"trial milestone");
                other.Data.Cycle(1);
                Check(other.Data.Gift==4 && other.Save(),"save trial");
                other=new SaveStore(folder,1);
                var resume=Game.Restore(other.Data.Run);
                resume.Pause();
                resume.Tick(Zero,Zero,false);
                other.Data.Observe(resume,out _);
                Check(other.Data.Trials==1 && other.Data.Begin(802,Hero.Lantern).Count(Relic.Focus)==1,
                    "duplicate trial or lost gift");
                Check(Game.Restore(new SaveStore(folder).Data.Run).Seed==999,"cross slot overwrite");
                string third=Path.Combine(folder,"journey-3.sav");
                File.WriteAllBytes(third+".tmp",new byte[]{1});
                File.WriteAllBytes(third+".writing",bytes);
                var temp=new SaveStore(folder,2);
                Check(temp.Notice!="" && temp.Data.HasRun && temp.Save(),"interrupted write");
                File.WriteAllBytes(third,new byte[]{1});
                File.WriteAllBytes(third+".bak",new byte[]{1});
                Check(new SaveStore(folder,2).ReadOnly && !new SaveStore(folder,1).ReadOnly,"damage isolation");
                bytes[21]^=1;
                File.WriteAllBytes(file,bytes);
                read=new SaveStore(folder);
                Check(read.Data.HasRun && read.Notice!="" && read.Save(),"backup");
                bytes=File.ReadAllBytes(file);
                bytes[4]=99;
                File.WriteAllBytes(file,bytes);
                read=new SaveStore(folder);
                Check(!SessionBridge.Allowed(read,StartMode.Select) && !SessionBridge.Allowed(read,StartMode.Continue),"read-only launch");
                Check(read.ReadOnly && !read.Save() && bytes.SequenceEqual(File.ReadAllBytes(file)),"future save overwritten");
                File.WriteAllBytes(file,new byte[]{1});
                File.WriteAllBytes(file+".bak",new byte[]{1});
                Check(new SaveStore(folder).ReadOnly,"both files damaged");
                var badges=new SaveStore(folder,1);
                badges.Data.Badges=7;
                badges.Data.Gift=7;
                Check(badges.Save(),"write badges");
                var equipped=new SaveStore(folder,1).Data;
                Check(equipped.Unlocked(5) && equipped.Unlocked(6) && equipped.Unlocked(7) &&
                    equipped.Begin(3,Hero.Lantern).Count(Relic.Shock)==1,"persist gifts");
            }
            finally
            {
                if(Directory.Exists(folder))
                    foreach(var path in Directory.GetFiles(folder,"journey*.sav*")) File.Delete(path);
                if(Directory.Exists(folder)) Directory.Delete(folder);
            }
        }
    }
}
