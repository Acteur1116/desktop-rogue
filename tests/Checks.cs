using System;
using System.Collections.Generic;
using System.Drawing;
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

        static void Maps()
        {
            for (int seed = 0; seed < 1000; seed++)
            for (int f = 1; f <= 3; f++)
            {
                var rooms = Dungeon.Generate(new Random(seed), f);
                var replay = Dungeon.Generate(new Random(seed), f);
                Require(rooms.Select(r => new { r.Seed, r.X, r.Y, r.Kind })
                    .SequenceEqual(replay.Select(r => new { r.Seed, r.X, r.Y, r.Kind })), "seed replay");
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
                    foreach (V rock in room.Rocks)
                        Require(room.Enemies.All(e => (e.Pos-rock).Length > 19), "spawn overlap");
                }
                Require(reached.Count == 7 + f && reached.Count == rooms.Count,"unreachable");
                foreach (RoomKind k in new[] { RoomKind.Shrine, RoomKind.Shop, RoomKind.Boss })
                    Require(rooms.Count(r => r.Kind == k) == 1, "missing special room");
            }
        }

        static void Play()
        {
            var game = new Game(46);
            game.Pause();
            game.Tick(new V(1,0),new V(1,0),true);
            Require(game.Time == 0 && game.Bombs == 3 && game.Shots.Count == 0,"paused");
            game.Pause();
            for (int i = 0; i < 56; i++) game.Tick(new V(0,-1),Zero,false);
            Require(game.Here != game.Rooms[0] && game.Here.Visited,"door");
            var chamber = game.Here;
            chamber.Enemies.Clear();
            chamber.Drops.Clear();
            chamber.Rocks.Clear();
            chamber.Kind = RoomKind.Battle;
            chamber.Enemies.Add(new Enemy(Monster.Wisp,new V(240,180),1,1));
            for (int i = 0; i < 8; i++) game.Tick(new V(0,1),Zero,false);
            Require(game.Here == chamber, "locked door");
            for (int i = 0; i < 60; i++) game.Tick(Zero,new V(0,-1),false);
            Require(chamber.Clear && game.Kills == 1 && chamber.Drops.Count == 3,"clear once");
            for (int i = 0; i < 8; i++) game.Tick(new V(0,1),Zero,false);
            Require(game.Here == game.Rooms[0],"return");
            game.Here = game.Rooms.Single(r => r.Kind == RoomKind.Shop);
            game.Player = Room.Center;
            game.Tick(Zero,Zero,false);
            Require(game.Here.Drops.Count == 3,"no credit");
            game.Coins = 5;
            game.Tick(Zero,Zero,false);
            Require(game.Here.Drops.Count == 2 && game.Coins == 0 && game.Inventory.Sum()==1,"sale");
            game.Here = game.Rooms.Single(r => r.Kind == RoomKind.Shrine);
            game.Player = game.Here.Drops[1].Pos;
            game.Tick(Zero,Zero,false);
            Require(game.Here.Drops.Count == 0 && game.Inventory.Sum()==2,"choice");

            for (int floor = 1; floor <= 3; floor++)
            {
                game.Here = game.Rooms.Single(r => r.Kind == RoomKind.Boss);
                game.Player = new V(240,210);
                game.Here.Enemies[0].Hp = 12;
                game.Tick(Zero,Zero,true);
                Require(game.Here.Clear, "boss defeat");
                if (floor == 3) break;
                game.Player = Room.Center;
                game.Tick(new V(0,-1),Zero,false);
                Require(game.Floor == floor+1 && game.Inventory.Sum()==2 && game.Bombs==3, "descent");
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
            Require(room.Rocks.Count == 1 && game.Shots.Count == 0 && game.Bombs == 2,"blast");
            Require(near.Hp == near.MaxHp - 12 && far.Hp == far.MaxHp,"blast radius");
        }

        static void Render()
        {
            var game = new Game(23);
            using (var renderer = new Renderer())
            using (var bitmap = new Bitmap(960,600))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                foreach (var kind in new[] { RoomKind.Start, RoomKind.Battle, RoomKind.Shop,
                                             RoomKind.Shrine, RoomKind.Boss })
                {
                    game.Here = game.Rooms.First(r => r.Kind == kind);
                    game.Shots.Clear();
                    game.Sparks.Clear();
                    game.Here.Visited = true;
                    if (!game.Intro) game.Player = new V(240,237);
                    if (!game.Here.Clear)
                        for (int i = 0; i < 36; i++) game.Tick(Zero,new V(1,-1),false);
                    renderer.Draw(graphics, bitmap.Size, game);
                    bitmap.Save("bin/" + kind + ".png", System.Drawing.Imaging.ImageFormat.Png);
                    game.Intro = false;
                }
            }
        }

        [STAThread]
        public static void Main()
        {
            Maps();
            Play();
            Interactions();
            Render();
            Console.WriteLine("PASS: 3000 maps, state transitions, combat, economy, progression and five renders.");
        }
    }
}
