using System;
using System.Collections.Generic;
using System.Linq;

namespace DesktopRogue
{
    internal static class Checks
    {
        static readonly V Zero = new V();
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }

        // Check a conservative grid for each distinct arrangement of rocks.
        static void Walkable(Room room)
        {
            var open = new HashSet<(int x, int y)>();
            int w=(room.HalfW-8)/6,h=(room.HalfH-8)/6;
            for (int x=-w; x<=w; x++)
            for (int y=-h; y<=h; y++)
            {
                var p=Room.Center+new V(x*6,y*6);
                if (room.Inside(p,8) && room.Rocks.All(r=>(r-p).Length>20)) open.Add((x,y));
            }
            var todo = new Queue<(int x, int y)>();
            Require(open.Remove((0,0)),"blocked reward");
            todo.Enqueue((0,0));
            var visited = new HashSet<(int x, int y)>();
            while (todo.Count>0)
            {
                var p=todo.Dequeue();
                visited.Add(p);
                foreach(var d in Room.Directions)
                {
                    var q=(p.x+(int)d.X,p.y+(int)d.Y);
                    if(open.Remove(q)) todo.Enqueue(q);
                }
            }
            foreach (var p in new[]{(-w,0),(w,0),(0,h),(0,-h),(-5,0),(5,0),(0,5)})
                Require(visited.Contains(p),"blocked door or loot");
            for(int d=0;d<4;d++)
            {
                V landing=room.Door(d)-Room.Directions[d]*13-Room.Center;
                Require(visited.Contains(((int)Math.Round(landing.X/6),(int)Math.Round(landing.Y/6))),"blocked landing");
            }
        }

        static void Maps()
        {
            var layouts=new HashSet<string>();
            for (int seed = 0; seed < 1000; seed++)
            for (int f = 1; f <= Catalog.LastFloor; f++)
            for (int branch = 0; branch < (f==1 ? 1 : 2); branch++)
            {
                var rooms = Dungeon.Generate(new Random(seed), f, branch);
                var replay = Dungeon.Generate(new Random(seed), f, branch);
                Require(rooms.Select(r => new { r.Seed, r.X, r.Y, r.Kind, r.Shape,r.ExtX,r.ExtY })
                    .SequenceEqual(replay.Select(r => new { r.Seed, r.X, r.Y, r.Kind, r.Shape,r.ExtX,r.ExtY })), "seed replay");
                var reached = new HashSet<Room> { rooms[0] };
                var queue = new Queue<Room>(reached);
                while (queue.Count > 0)
                {
                    Room room = queue.Dequeue();
                    for (int d = 0; d < 4; d++)
                    {
                        Room next = room.Exits[d];
                        if (next == null) continue;
                        Require(next.Exits[(d+2)%4] == room, "asymmetric door");
                        if (reached.Add(next)) queue.Enqueue(next);
                    }
                    if (room.Kind == RoomKind.Battle)
                    {
                        var layout=room.Shape+":"+room.ExtX+","+room.ExtY+":"+string.Join("|",room.Rocks.Select(p=>p.X+","+p.Y));
                        if (layouts.Add(layout)) Walkable(room);
                        Require(room.Enemies.Count==Dungeon.Population(room,f),"pack target "+room.Shape);
                        Require(room.Enemies.All(e =>
                            room.Inside(e.Pos,8) && room.ClearOfDoors(e.Pos,58)), "enemy at entrance");
                    }
                    if (room.Kind == RoomKind.Shrine)
                        Require(room.Drops.Count==2 && room.Drops[0].Id!=room.Drops[1].Id,"shrine pair");
                    foreach (V rock in room.Rocks)
                        Require(room.Enemies.All(e => (e.Pos-rock).Length > 19), "spawn overlap");
                }
                Require(reached.Count == Dungeon.Count(f) && reached.Count == rooms.Count,"unreachable");
                Require(rooms.Select(r=>r.Shape).Distinct().Count()==8,"room variety");
                var cells=new HashSet<(int,int)>();
                foreach(var r in rooms)
                {
                    for(int i=0;i<r.Cells;i++)
                    {
                        var (x,y)=r.Cell(i);
                        Require(Math.Abs(x)<=Dungeon.Radius && Math.Abs(y)<=Dungeon.Radius &&
                            cells.Add((x,y)),"map overlap or out of bounds");
                    }
                    for(int d=0;d<4;d++)
                        if(r.Exits[d]!=null) Require(!r.Occupies(r.X+(int)Room.Directions[d].X,
                            r.Y+(int)Room.Directions[d].Y),"door within footprint");
                    Require(r.Rocks.Concat(r.Patches).All(p=>r.Inside(p,10)),"obstacle in void");
                }
                Require(cells.Count==rooms.Count+7,"multi-cell coverage");
                var star=rooms.Single(r=>r.Kind==RoomKind.Observatory);
                Require(star.Sealed && star.Exits.Single(n=>n!=null).Kind==RoomKind.Forge &&
                    star.Wave==1 && !star.Clear,"star route");
                var moon=rooms.Single(r=>r.Kind==RoomKind.Eclipse);
                Require(moon.Sealed && moon.Exits.Single(n=>n!=null).Kind==RoomKind.Bazaar &&
                    rooms.Single(r=>r.Kind==RoomKind.Bazaar).Drops.Count==2,"moon branch");
                Require(rooms.Where(r=>r.Elite>0).Select(r=>r.Elite).Distinct().Count()==3,"elite variety");
                var patrol=rooms.Single(r=>r.Kind==RoomKind.Sentinel);
                Require(patrol.Exits.Count(n=>n!=null)==1 && patrol.Enemies.Single().Kind==Monster.Keeper,"optional patrol");
                Require(rooms.Count(r=>r.Clockwork)==2 && rooms.Where(r=>r.Clockwork).All(r=>r.Inside(r.Plate,14)),"mechanism sites");
                var trial=rooms.Single(r=>r.Kind==RoomKind.Trial);
                Require(trial.Exits.Count(n=>n!=null)==1 && !trial.Clear && trial.Wave==1,"optional trial");
                var secret = rooms.Single(r => r.Kind==RoomKind.Secret);
                Require(secret.Sealed && rooms.Skip(1).Where(r => !r.Sealed).All(r =>
                    r.Exits.Any(n => n != null && !n.Sealed && n.Depth==r.Depth-1)), "secret required");
                foreach (RoomKind k in new[] { RoomKind.Shrine, RoomKind.Shop, RoomKind.Boss, RoomKind.Spring, RoomKind.Forge })
                    Require(rooms.Count(r => r.Kind == k) == 1, "missing special room");
            }
        }

        static void Play()
        {
            var game = new Game(46);
            game.Pause();
            game.Tick(new V(1,0),new V(1,0),true);
            Require(game.Time == 0 && game.Bombs == 5 && game.Shots.Count == 0,"paused");
            game.Pause();
            for (int i = 0; i < 56; i++) game.Tick(new V(0,-1),Zero,false);
            Require(game.Here != game.Rooms[0] && game.Here.Visited,"door");
            var chamber = game.Here;
            chamber.Enemies.Clear();
            chamber.Drops.Clear();
            chamber.Rocks.Clear();
            chamber.Kind = RoomKind.Battle;
            chamber.Enemies.Add(new Enemy(Monster.Wisp,chamber.Door(2)-new V(0,83),1,1));
            for (int i = 0; i < 8; i++) game.Tick(new V(0,1),Zero,false);
            Require(game.Here == chamber, "locked door");
            for (int i = 0; i < 60; i++) game.Tick(Zero,new V(0,-1),false);
            Require(chamber.Clear && game.Kills == 1 && chamber.Drops.Count == 3,"clear once");
            for (int i = 0; i < 8; i++) game.Tick(new V(0,1),Zero,false);
            Require(game.Here == game.Rooms[0],"return");
            game.Here = game.Rooms.Single(r => r.Kind == RoomKind.Shop);
            game.Player = Room.Center;
            game.Tick(Zero,Zero,false);
            Require(game.Here.Drops.Count == 4,"no credit");
            game.Coins = 5;
            game.Tick(Zero,Zero,false);
            Require(game.Here.Drops.Count == 3 && game.Coins == 0 && game.Inventory.Sum()==1,"sale");
            game.Here = game.Rooms.Single(r => r.Kind == RoomKind.Shrine);
            game.Player = game.Here.Drops[1].Pos;
            game.Tick(Zero,Zero,false);
            Require(game.Here.Drops.Count == 0 && game.Inventory.Sum()==2,"choice");

            for (int floor = 1; floor <= Catalog.LastFloor; floor++)
            {
                game.Here = game.Rooms.Single(r => r.Kind == RoomKind.Boss);
                game.Player = new V(240,210);
                game.Here.Enemies[0].Hp = 12;
                game.Tick(Zero,Zero,true);
                Require(game.Here.Clear, "boss defeat");
                if (floor == Catalog.LastFloor) break;
                Require(game.Here.Drops.Count == 2, "fork");
                game.Player = game.Here.Drops[1].Pos;
                game.Tick(new V(0,-1),Zero,false);
                Require(game.Floor == floor,"accidental descent");
                for (int delay=0; delay<40; delay++) game.Tick(Zero,Zero,false);
                game.Tick(new V(0,-1),Zero,false);
                Require(game.Floor == floor+1 && game.Inventory.Sum()==2 && game.Bombs==5 && game.Location==Catalog.Route(floor+1,1), "descent");
            }
            Require(game.State == Phase.Won,"win");
            game = new Game(1);
            game.Invincible = 0;
            game.Here.Enemies.Add(new Enemy(Monster.Wisp,game.Player,1,0));
            for (int i = 0; i < 20; i++) game.Tick(Zero,Zero,false);
            Require(game.Hp == 5,"invincibility");
            for (int i = 0; i < 500; i++) game.Tick(Zero,Zero,false);
            Require(game.State == Phase.Lost && game.Hp == 0,"loss");
        }

        static void Interactions()
        {
            var game = new Game(101);
            game.Tick(Zero,Zero,false,true);
            Require(!game.Intro && game.Charge==Game.MaxCharge,"opening charm hint");
            var room = game.Here;
            V right = new V(1,0);
            foreach (int id in new[] { 0, 1, 2, 3, 4, 5 })
            {
                room.Drops.Add(new Drop(Loot.Relic, game.Player, 0, id));
                game.Tick(Zero, Zero, false);
            }
            Require(game.Hp == 7 && game.MaxHp == 7 && game.Speed == 125,"relic stats");
            Require(Math.Abs(game.FireDelay - .192f) < .0001f, "fire delay");
            room.Drops.Add(new Drop(Loot.Coin, game.Player + right*60));
            for (int i = 0; i < 20; i++) game.Tick(Zero, Zero, false);
            Require(game.Coins == 1, "magnet");
            game.Tick(Zero, right, false);
            Require(game.Shots.Count == 2 && game.Shots.All(s => s.Damage == 3), "multi shot");
            room.Rocks.Add(game.Player + right*35);
            room.Rocks.Add(game.Player + right*115);
            for (int i = 0; i < 10; i++) game.Tick(Zero, Zero, false);
            Require(game.Shots.Count == 0, "rocks stop both shots");
            game.Shots.Add(new Shot { Pos = game.Player + right*160, Hostile = true, Life = 4 });
            var near = new Enemy(Monster.Keeper, game.Player + right*64, 1, 1);
            var far = new Enemy(Monster.Eye, game.Player + right*144, 1, 1);
            room.Enemies.Add(near);
            room.Enemies.Add(far);
            game.Tick(Zero, Zero, true);
            Require(room.Rocks.Count == 1 && game.Shots.Count == 0 && game.Bombs == 4,"blast");
            Require(near.Hp == near.MaxHp - 12 && far.Hp == far.MaxHp,"blast radius");
        }

        public static void Run()
        {
            var active=Catalog.Data;
            active.Validate();
            ContentChecks.Pairs();
            Maps();
            Render();
            ScrollAndRestore();
            AnnexChecks();
            var tangent=new Game(8483,Hero.Weaver);
            tangent.Player=new V(346.98f,121.6f);
            tangent.Here.Rocks.Add(new V(330,120));
            var start=tangent.Player;
            var dir=Endurance.GridStep(tangent,new V(240,81));
            for(int i=0;i<4;i++) tangent.Tick(dir,Zero,false);
            Require((tangent.Player-start).Length>6.9f,"blocked navigation tangent");
            CornersAndPoses();
            Recovery();
            var bag=new Game(1);
            Require(bag.BagPages==1,"empty bag");
            for(int i=0;i<bag.Inventory.Length;i++) bag.Inventory[i]=1;
            Require(bag.BagPages==4,"full bag");
            var animation=new Game(23);
            var canvas=new PixelScene();
            animation.Tick(new V(1,0),new V(1,0),false);
            var snap=animation.Snapshot();
            canvas.Draw(animation);
            canvas.Help();
            canvas.Draw(animation);
            var pixels=canvas.Frame.ToArray();
            canvas.Draw(animation);
            Require(animation.Recoil>0 && pixels.SequenceEqual(canvas.Frame) && snap.SequenceEqual(animation.Snapshot()),"render side effects");
            for(int k=0;k<8;k++) animation.Tick(Zero,Zero,false);
            canvas.Draw(animation);
            Require(animation.Recoil==0 && !pixels.SequenceEqual(canvas.Frame),"animation progression");
            foreach(Hero hero in Enum.GetValues(typeof(Hero)))
            {
                var g=new Game(23,hero);
                Require(Game.Restore(g.Snapshot()).Snapshot().SequenceEqual(g.Snapshot()),"active content save");
            }
            try
            {
                // Fixture-specific numerical assertions must not prevent legitimate balancing.
                Catalog.Use(new ContentData());
                ProgressChecks.Run();
                Play();
                Interactions();
                Content();
                Routes();
                EffectChecks.Run();
                TrialChecks();
                VaultChecks();
                StarChecks();
                NightChecks.Run();
                CombatFeedback();
                EcologyChecks.Run();
                PackChecks();
                var stress=new Game(14,Hero.Weaver);
                foreach(var id in new[]{Relic.Shard,Relic.Moons,Relic.Echo,Relic.Prism,Relic.Feather,Relic.Needle})
                    stress.Inventory[(int)id]=3;
                for(int tick=0;tick<3600;tick++)
                {
                    stress.Tick(Zero,Room.Directions[tick/60%4],false);
                    Require(stress.Shots.Count<512,"unbounded shots");
                }
                for(int tick=0;tick<180;tick++) stress.Tick(Zero,Zero,false);
                Require(stress.Shots.Count==0 && stress.Sparks.Count==0,"pool cleanup");
                ContentChecks.Run();
            }
            finally { Catalog.Use(active); }
        }

        static void Content()
        {
            Require(Catalog.Heroes.Length==Enum.GetValues(typeof(Hero)).Length &&
                Catalog.Items.Length==Enum.GetValues(typeof(Relic)).Length &&
                Catalog.Charms.Length==Enum.GetValues(typeof(Charm)).Length,"incomplete catalog");
            Require(Catalog.ShrinePool.Concat(Catalog.ShopPool).Concat(Catalog.SecretPool)
                .Distinct().Count()==Catalog.Items.Length,"unobtainable relic");
            V right = new V(1,0);
            foreach (Hero h in Enum.GetValues(typeof(Hero)))
            {
                var hero = new Game(71,h);
                hero.Hp--;
                var enemy = new Enemy(Monster.Totem,new V(360,168),1,1);
                hero.Here.Enemies.Add(enemy);
                hero.Tick(Zero,right,false,true);
                if (h==Hero.Lantern) Require(hero.Hp==hero.MaxHp,"healing");
                if (h==Hero.Falcon) Require(hero.Shots.Count==2 && hero.Haste>0,"gale");
                if (h==Hero.Bulwark) Require(hero.Invincible>3 && hero.Shots.Single().Pierces==1,"shield");
                if(h==Hero.Frost) Require(enemy.Frozen>0,"ice charm");
                if(h==Hero.Weaver) Require(hero.Shield==2,"weaver charm");
                if (h==Hero.Oracle) Require(hero.Here.Clear && hero.Kills==1,"nova");
                Require(hero.Charge==(h==Hero.Oracle ? 1 : 0),"charge");
            }

            var game = new Game(87);
            var secret = game.Rooms.Single(r=>r.Kind==RoomKind.Secret);
            game.Here = secret.Exits.First(r=>r!=null);
            game.Here.Enemies.Clear();
            int d=Array.IndexOf(game.Here.Exits,secret);
            game.Player = game.Here.Door(d) - Room.Directions[d]*7;
            game.Tick(Room.Directions[d],Zero,false);
            Require(game.Here!=secret,"walked into a sealed passage");
            game.Tick(Zero,Zero,true);
            game.Tick(Room.Directions[d],Zero,false);
            Require(game.Here==secret && !secret.Sealed,"crack not revealed");

            game=new Game(101);
            foreach (Relic r in new[]{Relic.Needle,Relic.Prism,Relic.Frost,Relic.Furnace,
                Relic.Coin,Relic.Halo,Relic.Quill,Relic.Mercy})
            {
                game.Here.Drops.Add(new Drop(Loot.Relic,game.Player,0,(int)r));
                game.Tick(Zero,Zero,false);
            }
            Require(game.Shield==1 && game.Bombs==7,"grant on pickup");
            var a=new Enemy(Monster.Totem,new V(275,168),1,9);
            var b=new Enemy(Monster.Totem,new V(310,168),1,9);
            game.Here.Enemies.Add(a);
            game.Here.Enemies.Add(b);
            game.Tick(Zero,right,false);
            Require(game.Shots[0].Speed.X==276 && game.Shots[0].Bounces==1,"shot modifiers");
            for(int i=0;i<17;i++) game.Tick(Zero,Zero,false);
            Require(a.Hp==a.MaxHp-2 && b.Hp==b.MaxHp-2 && b.Chill>0,"pierce once and chill");
            game.Tick(Zero,Zero,true);
            Require(game.Here.Drops.Count(p=>p.Kind==Loot.Coin)==3,"coin reward");
            game.Player = new V(435,168);
            game.Tick(Zero,right,false);
            for(int i=0;i<4;i++) game.Tick(Zero,Zero,false);
            Require(game.Shots.Single().Speed.X<0,"reflection");
            game.Here.Enemies.Add(new Enemy(Monster.Spore,game.Player,1,1){Hp=0});
            game.Invincible=0;
            game.Tick(Zero,Zero,false);
            Require(game.Here.Enemies.Count==2 && !game.Here.Clear,"split blocks clear");
            game.Tick(Zero,Zero,false);
            Require(game.Shield==0 && game.Hp==game.MaxHp,"shield priority");
        }

        static void Routes()
        {
            var view = new PixelScene();
            for (int path=0;path<16;path++)
            {
                var game=new Game(991+path,(Hero)(path%Catalog.Heroes.Length));
                for(int floor=1;floor<=Catalog.LastFloor;floor++)
                {
                    var fight=game.Rooms.First(r=>r.Kind==RoomKind.Battle);
                    game.Here=fight;
                    if(fight.Patches.Count>0)
                    {
                        game.Player=fight.Patches[0];
                        game.RoomTime=2.5f;
                        game.Invincible=0;
                        int hp=game.Hp;
                        game.Tick(new V(1,0),Zero,false);
                        if(Room.Pulses(game.Area.Ground)) Require(game.Hp==hp-1,"terrain damage");
                        if(Room.Slows(game.Area.Ground))
                            Require(game.Player.X-fight.Patches[0].X < game.Speed*Game.Step*.6f,"water slow");
                    }
                    foreach(Room r in game.Rooms) { game.Here=r; view.Draw(game); }
                    game.Here=game.Rooms.Single(r=>r.Kind==RoomKind.Boss);
                    game.Player=new V(240,223);
                    game.Hp=game.MaxHp;
                    game.Invincible=20;
                    for(int j=0;j<300;j++) game.Tick(Zero,Zero,false);
                    Require(game.Here.Enemies.Single().Pattern>=3,"keeper attack cycle");
                    var boss=game.Here.Enemies[0];
                    boss.Cooldown=boss.Windup=boss.Dash=0;
                    boss.Pattern=2;
                    game.Tick(Zero,Zero,false);
                    Require(game.Seals.Count>0 && game.Seals.All(p=>game.Here.Inside(p,Game.SealRadius)),"regional warning");
                    boss.Hp=boss.MaxHp/2;
                    game.Tick(Zero,Zero,false);
                    Require(game.Seals.Count==0,"phase break");
                    for(int tick=1;tick<130;tick++) game.Tick(Zero,Zero,false);
                    Require(game.Here.Enemies[0].Ascended && game.Here.Enemies[0].Pattern>0,"phase two");
                    game.Here.Enemies[0].Hp=0;
                    game.Tick(Zero,Zero,false);
                    if(floor==Catalog.LastFloor) break;
                    for (int delay=0; delay<40; delay++) game.Tick(Zero,Zero,false);
                    int next=(path>>(floor-1))&1;
                    game.Player=game.Here.Drops[next].Pos;
                    game.Tick(new V(1,0),Zero,false);
                    Require(game.Location==Catalog.Route(floor+1,next),"wrong destination");
                }
                Require(game.State==Phase.Won,"route end");
            }
        }

        static void StarChecks()
        {
            foreach(bool springFirst in new[]{true,false})
            {
                var g=new Game(562);
                Room Find(RoomKind kind)=>g.Rooms.Single(r=>r.Kind==kind);
                void Cross(Room from,Room to,bool blast=false)
                {
                    int d=Array.IndexOf(from.Exits,to);
                    g.Here=from;
                    from.Visited=true;
                    from.Enemies.Clear();
                    g.Player=from.Door(d)-Room.Directions[d]*7;
                    g.Tick(Room.Directions[d],Zero,blast);
                }
                void Visit(Room room)=>Cross(room.Exits.First(n=>n!=null && n.Kind==RoomKind.Battle),room);
                var spring=Find(RoomKind.Spring);
                var forge=Find(RoomKind.Forge);
                var star=Find(RoomKind.Observatory);
                Visit(springFirst?spring:forge);
                Require(star.Sealed,"early star gate");
                if(!springFirst)
                {
                    Cross(forge,star,true);
                    Require(g.Here==forge && star.Sealed,"blast opened star gate");
                }
                Visit(springFirst?forge:spring);
                Require(!star.Sealed && spring.Drops.Count==1 && forge.Drops.Count==1,"star unlock");
                g=Game.Restore(g.Snapshot());
                g.Pause();
                forge=Find(RoomKind.Forge);
                star=Find(RoomKind.Observatory);
                Cross(forge,star);
                Require(g.Here==star && star.Wave==1,"enter star gate");
                foreach(var e in star.Enemies) e.Hp=0;
                g.Tick(Zero,Zero,false);
                Require(star.Wave==2 && star.Enemies.Count==5 && star.Drops.Count==0,"second constellation");
                foreach(var e in star.Enemies) e.Hp=0;
                g.Tick(Zero,Zero,false);
                Require(star.Drops.Count==3 && star.Drops[0].Id!=star.Drops[1].Id,"star choices");
                g.Player=star.Drops[springFirst?0:1].Pos;
                g.Tick(Zero,Zero,false);
                g=Game.Restore(g.Snapshot());
                Require(g.Here.Drops.Single().Kind==Loot.Gate && g.Inventory.Sum()==1,"star choice persisted");
                g.Pause();
                if(springFirst)
                {
                    for(int i=0;i<42;i++) g.Tick(Zero,Zero,false);
                    g.Player=g.Here.Drops.Single().Pos;
                    g.Tick(new V(1,0),Zero,false);
                    Require(g.Here.Kind==RoomKind.Boss,"star exit");
                }
                else
                {
                    Cross(g.Here,Find(RoomKind.Forge));
                    Require(g.Here.Kind==RoomKind.Forge,"star return");
                }
            }
        }

        static void VaultChecks()
        {
            var g=new Game(78,Hero.Frost);
            var secret=g.Rooms.Single(r=>r.Kind==RoomKind.Secret);
            secret.Sealed=false;
            secret.Visited=true;
            g.Here=secret;
            var trial=g.Rooms.Single(r=>r.Kind==RoomKind.Trial);
            trial.Enemies.Clear();
            trial.Visited=true;
            g=Game.Restore(g.Snapshot());
            g.Pause();
            for(int i=0;i<42;i++) g.Tick(Zero,Zero,false);
            g.Player=g.Here.Drops.Single(d=>d.Kind==Loot.Gate).Pos;
            g.Tick(new V(1,0),Zero,false);
            Require(g.Here.Kind==RoomKind.Vault && g.Here.Enemies.Count==3,"vault entry");
            g.Invincible=10;
            for(int i=0;i<105;i++) g.Tick(Zero,Zero,false);
            Require(g.Here.Enemies.All(m=>m.Pattern>0),"vault attack cycle");
            foreach(var m in g.Here.Enemies) m.Hp=0;
            g.Tick(Zero,Zero,false);
            g.Player=Room.Center;
            g.Tick(Zero,Zero,false);
            var data=g.Snapshot();
            foreach(int gate in new[]{1,2})
            {
                var copy=Game.Restore(data);
                Require(copy.Here.Drops.Count==2 && copy.Snapshot().SequenceEqual(data),"vault checkpoint");
                copy.Pause();
                for(int i=0;i<42;i++) copy.Tick(Zero,Zero,false);
                copy.Player=copy.Here.Drops.Single(d=>d.Id==gate).Pos;
                copy.Tick(new V(1,0),Zero,false);
                Require(copy.Here.Kind==(gate==1?RoomKind.Secret:RoomKind.Boss),"vault destination");
            }
        }

        static void PackChecks()
        {
            var old=new Game(1604,Hero.Lantern,false,packs:false);
            var current=new Game(1604);
            var prior=Game.Restore(old.Snapshot());
            var replay=Game.Restore(current.Snapshot());
            Require(!prior.Packs && replay.Packs,"pack flag");
            for(int i=0;i<current.Rooms.Count;i++)
            {
                var r=current.Rooms[i];
                var before=old.Rooms[i];
                Require(r.Seed==before.Seed && r.Shape==before.Shape &&
                    r.Rocks.SequenceEqual(before.Rocks) && r.Containers.SequenceEqual(before.Containers),"layout changed");
                Require(prior.Rooms[i].Enemies.Count==before.Enemies.Count &&
                    replay.Rooms[i].Enemies.Select(e=>(e.Kind,e.Pos,e.Cooldown,e.Hp,e.Mutation))
                    .SequenceEqual(r.Enemies.Select(e=>(e.Kind,e.Pos,e.Cooldown,e.Hp,e.Mutation))),"pack replay");
                if(r.Kind!=RoomKind.Battle && r.Kind!=RoomKind.Trial && r.Kind!=RoomKind.Observatory)
                {
                    Require(r.Enemies.Count==before.Enemies.Count,"unexpected reinforcements");
                    continue;
                }
                Require(r.Enemies.Count>before.Enemies.Count,"missing pack");
                for(int j=before.Enemies.Count;j<r.Enemies.Count;j++)
                {
                    var p=r.Enemies[j].Pos;
                    Require(r.ClearOfDoors(p,65) && r.Enemies.Take(j).All(e=>(e.Pos-p).Squared>=28*28)
                        && r.Containers.All(q=>(q-p).Squared>=24*24) && r.Patches.All(q=>(q-p).Squared>=24*24)
                        && (!r.Clockwork || (p-r.Plate).Squared>=26*26),"unsafe pack");
                }
            }
        }

        static void TrialChecks()
        {
            var g=new Game(77);
            var trial=g.Rooms.Single(r=>r.Kind==RoomKind.Trial);
            var parent=trial.Exits.Single(r=>r!=null);
            int d=Array.IndexOf(parent.Exits,trial);
            var fight=g.Rooms.First(r=>r.Kind==RoomKind.Battle);
            if(parent==fight) fight=g.Rooms.First(r=>r.Kind==RoomKind.Battle && r!=parent);
            Require(!g.HasKey,"free key");
            parent.Enemies.Clear();
            fight.Enemies.Clear();
            parent.Visited=true;
            g.Here=parent;
            g.Player=g.Here.Door(d)-Room.Directions[d]*7;
            Require(g.HasKey,"trial key");
            g.Tick(Room.Directions[d],Zero,false);
            Require(g.Here==trial && !g.HasKey,"unlock");
            g.Charge=0;
            foreach(var e in trial.Enemies) e.Hp=0;
            for(int step=0;step<3 && trial.Wave==1;step++)
            {
                g.Tick(Zero,Zero,false);
                foreach(var e in trial.Enemies) if(e.Kind==Monster.Wisp) e.Hp=0;
            }
            Require(trial.Enemies.Count==5 && trial.Drops.Count==0 && g.Charge==0,"premature reward");
            for(int i=0;i<3 && !trial.Clear;i++)
            {
                foreach(var e in trial.Enemies) e.Hp=0;
                g.Tick(Zero,Zero,false);
            }
            var copy=Game.Restore(g.Snapshot());
            Require(copy.Here.Clear && !copy.HasKey && copy.Charge==1 &&
                copy.Here.Drops.Count(r=>r.Kind==Loot.Relic)==1,"trial save");
            copy.Pause();
            copy.Player=Room.Center;
            copy.Tick(Zero,Zero,false);
            var again=Game.Restore(copy.Snapshot());
            Require(again.Inventory.Sum()==1 && again.Here.Drops.All(r=>r.Kind!=Loot.Relic),"duplicate reward");
        }

        static void CornersAndPoses()
        {
            foreach(int dx in new[]{-1,1})
            foreach(int dy in new[]{-1,1})
            {
                var g=new Game(13);
                var room=g.Here;
                room.Size(RoomShape.Elbow);
                room.ExtX=dx; room.ExtY=dy;
                g.Player=Room.Center+new V(dx*(Room.CutX-10),dy*100);
                for(int i=0;i<14;i++) g.Tick(new V(dx,0),i==0?new V(dx,0):Zero,false);
                Require(room.Inside(g.Player,7) && (g.Player.X-240)*dx==Room.CutX-7 &&
                    g.Shots.Count==0,"inner vertical wall");
                g.Player=Room.Center+new V(dx*110,dy*(Room.CutY-10));
                for(int i=0;i<14;i++) g.Tick(new V(0,dy),new V(0,dy),false);
                Require(room.Inside(g.Player,7) && (g.Player.Y-168)*dy==Room.CutY-7 &&
                    g.Shots.Count==0,"inner horizontal wall");
            }
            var scene=new PixelScene();
            foreach(Hero hero in Enum.GetValues(typeof(Hero)))
            {
                var g=new Game(23,hero){ Walking=true, Intro=false, Invincible=0 };
                var poses=new HashSet<int>();
                for(int i=0;i<4;i++)
                {
                    g.Time=PixelScene.StepPreviewTime(hero,i);
                    scene.Draw(g);
                    int hash=0;
                    for(int y=151;y<179;y++)
                    for(int x=224;x<256;x++)
                        hash=unchecked(hash*31+(int)scene.Frame[(299-y)*480+x]);
                    Require(poses.Add(hash),"duplicate walk pose "+hero);
                }
            }
        }

        static void Recovery()
        {
            var g=new Game(1604);
            g.Hp=g.MaxHp-2;
            int count=0;
            foreach(var room in g.Rooms.Where(r=>r.Kind==RoomKind.Battle).Take(3))
            {
                g.Here=room;
                room.Visited=true;
                room.Enemies.Clear();
                room.Enemies.Add(new Enemy(Monster.Wisp,Room.Center,1,1){ Hp=0 });
                g.Tick(Zero,Zero,false);
                Require(g.Hp==g.MaxHp-2+(++count/3),"third room recovery");
            }
            var copy=Game.Restore(g.Snapshot());
            copy.Pause();
            copy.Tick(Zero,Zero,false);
            Require(copy.Hp==copy.MaxHp-1,"duplicate recovery on load");
            foreach(var hero in new[]{Hero.Frost,Hero.Oracle})
            {
                var mage=new Game(18,hero);
                mage.Here=mage.Rooms.Single(r=>r.Kind==RoomKind.Boss);
                mage.Player=new V(240,222);
                mage.Tick(Zero,Zero,false,true);
                mage.Tick(Zero,Zero,false,true);
                Require(mage.Shield==1 && mage.Charge==0,"keeper charm shield");
            }
        }

        static void AnnexChecks()
        {
            var g=new Game(1604);
            g.Here=g.Rooms.Single(r=>r.Kind==RoomKind.Spring);
            g.Here.Visited=true;
            g.Player=Room.Center;
            g.Tick(Zero,Zero,false);
            Require(g.Here.Drops.Count==1,"full spring");
            g.Hp-=2;
            g.Charge=0;
            g.Tick(Zero,Zero,false);
            Require(g.Here.Drops.Count==0 && g.Hp==g.MaxHp && g.Charge==Game.MaxCharge,"spring");
            g.Here=g.Rooms.Single(r=>r.Kind==RoomKind.Forge);
            g.Here.Visited=true;
            g.Coins=2;
            g.Tick(Zero,Zero,false);
            Require(g.Coins==2 && g.Shield==0 && g.Here.Drops.Count==1,"forge credit");
            g.Coins=3;
            g.Tick(Zero,Zero,false);
            Require(g.Coins==0 && g.Shield==2 && g.Here.Drops.Count==0,"forge");
            g.Here=g.Rooms.First(r=>r.Kind==RoomKind.Battle && r.Containers.Count>=2);
            g.Here.Visited=true;
            g.Here.Enemies.Clear();
            g.Player=g.Here.Containers[0];
            g.Tick(Zero,new V(1,0),false);
            Require(g.Here.BrokenAt(0),"shot at container");
            g.Player=g.Here.Containers[1];
            g.Tick(Zero,Zero,true);
            Require(g.Here.BrokenAt(1),"blast at container");
            var copy=Game.Restore(g.Snapshot());
            Require(copy.Here.Broken==g.Here.Broken && copy.Here.Containers.Count==g.Here.Containers.Count &&
                copy.Rooms.Where(r=>r.Kind==RoomKind.Spring || r.Kind==RoomKind.Forge).All(r=>r.Drops.Count==0),
                "annex restore");
            copy.Pause();
            copy.Tick(Zero,Zero,true);
            Require(copy.Coins==g.Coins && copy.Here.Drops.Count==g.Here.Drops.Count,"container respawn");

            foreach(bool dodge in new[]{true,false})
            {
                var h=new Game(123);
                h.Here=h.Rooms.Single(r=>r.Kind==RoomKind.Boss);
                h.Player=new V(100,168);
                h.Invincible=0;
                var keeper=h.Here.Enemies.Single();
                keeper.Pattern=2;
                keeper.Cooldown=0;
                h.Tick(Zero,Zero,false);
                Require(h.Seals.Count==3,"cellar pattern");
                for(int i=0;i<50;i++) h.Tick(dodge?new V(0,1):Zero,Zero,false);
                Require(h.Seals.Count==3 && h.Hp==h.MaxHp,"early impact");
                for(int i=0;i<7;i++) h.Tick(Zero,Zero,false);
                Require(h.Seals.Count==0 && h.Hp==h.MaxHp-(dodge?0:1),"locked impact");
            }
        }

        internal static void CombatFeedback()
        {
            var scene=new PixelScene();
            foreach(Hero hero in Enum.GetValues(typeof(Hero)))
            {
                var seen=new HashSet<int>();
                for(int i=0;i<8;i++)
                {
                    V v=new V(1,0).Turn(.78539816f*i);
                    v=new V(Math.Sign(Math.Round(v.X,2)),Math.Sign(Math.Round(v.Y,2)));
                    var run=new Game(123,hero){Invincible=0};
                    run.Tick(v,default,false);
                    run.Player=Room.Center;
                    scene.Draw(run);
                    int hash=17;
                    for(int x=222;x<=258;x++)
                    for(int y=146;y<184;y++) hash=unchecked(31*hash+(int)scene.Frame[(299-y)*480+x]);
                    Require(seen.Add(hash),"duplicate direction "+hero+" "+i);
                }
            }
            var g=new Game(31);
            var foe=new Enemy(Monster.Wisp,new V(258,168),1,1){Hp=9};
            g.Here.Enemies.Add(foe);
            for(int i=0;i<4;i++) g.Tick(default,new V(1,0),false);
            Require(foe.Push.X>0 && g.Impacts.Count==1,"impact impulse");
            foe.Hp=0;
            g.Tick(default,default,false);
            Require(g.Impacts.Any(p=>p.killed) && g.Here.Clear,"death cue and immediate reward");
            for(int i=0;i<23;i++) g.Tick(default,default,false);
            Require(g.Impacts.Count==0,"stale death cue");
            g.Here.Enemies.Add(new Enemy(Monster.Wisp,g.Player,1,1));
            g.Shield=1;
            g.Invincible=0;
            g.Tick(default,default,false);
            Require(g.Guarded && g.Flinch>0 && g.Hp==g.MaxHp,"shield response");
        }

        static void ScrollAndRestore()
        {
            var legacy=new Game(1604,Hero.Lantern,false,true);
            var restored=Game.Restore(legacy.Snapshot());
            Require(restored.Rooms.Count==16 && restored.Rooms.All(r=>r.Cells==1) &&
                restored.Rooms.Any(r=>r.Shape==RoomShape.Hall),"v1.2 footprint changed");
            var view=new PixelScene();
            foreach(RoomShape shape in Enum.GetValues(typeof(RoomShape)))
            {
                var game=new Game(1604);
                var room=game.Rooms.First(r=>r.Kind==RoomKind.Battle && r.Shape==shape);
                game.Here=room;
                game.Intro=false;
                room.Enemies.Clear();
                room.Visited=true;
                for(int d=0;d<4;d++)
                {
                    game.Player=room.Door(d)-Room.Directions[d]*12;
                    view.Draw(game);
                    var frame=view.Frame.ToArray();
                    var copy=Game.Restore(game.Snapshot());
                    Require(copy.Here.Shape==shape && (copy.Player-game.Player).Squared==0,"room size after restore");
                    copy.Pause();
                    view.Draw(copy);
                    Require(frame.SequenceEqual(view.Frame),"camera after restore");

                    var next=copy.Here.Exits[d];
                    if(next==null || next.Sealed) continue;
                    for(int i=0;i<12 && copy.Here!=next;i++) copy.Tick(Room.Directions[d],Zero,false);
                    Require(copy.Here==next && next.Inside(copy.Player,7) &&
                        (copy.Player-next.Door((d+2)%4)).Length==13,"door on resized room");
                }
            }
        }

        static void Render()
        {
            var view = new PixelScene();
            view.NightSky();
            var sky=view.Frame.ToArray();
            view.NightSky();
            Require(sky.SequenceEqual(view.Frame) && sky.Distinct().Count()>64,"title backdrop");
            var game = new Game(23);
            // Exercise production density, including the far corners of a scrolling room.
            var hd=new PixelScene(PixelScene.PrintScale);
            Require(hd.RasterWidth==1440 && hd.RasterHeight==900,"storybook resolution");
            var probe=new Game(1604){ Intro=false, Invincible=0 };
            probe.Here=probe.Rooms.First(r=>r.Shape==RoomShape.Hall);
            foreach(int sign in new[]{-1,1})
            {
                probe.Player=Room.Center+new V(sign*probe.Here.PanX,sign*probe.Here.PanY);
                hd.Draw(probe);
                var image=hd.Frame.ToArray();
                hd.Draw(probe);
                Require(image.SequenceEqual(hd.Frame) && image.All(pixel=>(pixel>>24)==255),"high resolution viewport");
            }
            foreach (Room room in game.Rooms)
            {
                game.Here = room;
                game.Intro = room.Kind == RoomKind.Start;
                game.Here.Visited = true;
                view.Draw(game);
                Require(view.Frame.Length == 480*300 && view.Frame.Distinct().Take(32).Count() == 32, "empty frame");
            }
        }
    }
}
