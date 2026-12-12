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
                g=Game.Restore(p.Run);
                Check(g.State==Phase.Paused && g.Here.Clear && g.Here.Drops.Count==3,"restore clear");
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
            g.Player=Room.Doors[dir]-Room.Directions[dir]*7;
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
                store.Data.Begin(999,Hero.Oracle);
                Check(store.Save() && store.Save(),"atomic replace");
                var read=new SaveStore(folder);
                Check(read.Data.Muted && read.Data.Volume==4 && read.Data.Gift==0 &&
                    Game.Restore(read.Data.Run).Character==Hero.Oracle,"disk reload");
                var bytes=File.ReadAllBytes(file);
                Check(bytes[4]==2,"save format");
                bytes[4]=1;
                using(var sha=System.Security.Cryptography.SHA256.Create())
                    sha.ComputeHash(bytes,0,bytes.Length-32).CopyTo(bytes,bytes.Length-32);
                File.WriteAllBytes(file,bytes);
                read=new SaveStore(folder);
                Check(read.Notice=="" && read.Data.HasRun && read.Save(),"migrate profile");
                bytes=File.ReadAllBytes(file);
                Check(bytes[4]==2,"migrated version");
                bytes[21]^=1;
                File.WriteAllBytes(file,bytes);
                read=new SaveStore(folder);
                Check(read.Data.HasRun && read.Notice!="" && read.Save(),"backup");
                bytes=File.ReadAllBytes(file);
                bytes[4]=99;
                File.WriteAllBytes(file,bytes);
                read=new SaveStore(folder);
                Check(read.ReadOnly && !read.Save() && bytes.SequenceEqual(File.ReadAllBytes(file)),"future save overwritten");
                File.WriteAllBytes(file,new byte[]{1});
                File.WriteAllBytes(file+".bak",new byte[]{1});
                Check(new SaveStore(folder).ReadOnly,"both files damaged");
            }
            finally
            {
                foreach(var path in new[]{file,file+".tmp",file+".bak"}) File.Delete(path);
                if(Directory.Exists(folder)) Directory.Delete(folder);
            }
        }
    }
}
