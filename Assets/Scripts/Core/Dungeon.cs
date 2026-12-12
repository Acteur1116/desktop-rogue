using System;
using System.Collections.Generic;
using System.Linq;

namespace DesktopRogue
{
    internal struct V
    {
        public float X, Y;
        public V(float x, float y) { X = x; Y = y; }
        public static V operator +(V a, V b) { return new V(a.X + b.X, a.Y + b.Y); }
        public static V operator -(V a, V b) { return new V(a.X - b.X, a.Y - b.Y); }
        public static V operator *(V a, float n) { return new V(a.X * n, a.Y * n); }
        public float Squared => X*X+Y*Y;
        public float Length => (float)Math.Sqrt(Squared);
        public V Unit { get { float d = Length; return d < .001f ? new V() : this * (1 / d); } }
        public V Turn(float angle)
        {
            float c = (float)Math.Cos(angle), s = (float)Math.Sin(angle);
            return new V(X * c - Y * s, X * s + Y * c);
        }
    }

    internal enum RoomKind { Start = 0, Battle = 1, Shrine = 2, Shop = 3, Boss = 4, Secret = 5, Trial = 6, Vault = 7 }
    internal enum Monster { Wisp = 0, Eye = 1, Beetle = 2, Moth = 3, Spore = 4, Totem = 5, Shade = 6, Keeper = 7, Dancer = 8, Chime = 9 }
    internal enum Loot { Coin = 0, Heart = 1, Bomb = 2, Relic = 3, Portal = 4, Charm = 5, Gate = 6 }

    internal sealed class Enemy
    {
        public Monster Kind;
        public V Pos, Velocity;
        public float Poison, Burn, Frozen, PoisonTick, BurnTick;
        public float Cooldown, Flash, Windup, Dash, Chill;
        public int Hp, MaxHp, Pattern;
        public bool Ascended;
        public int Radius { get { return Kind == Monster.Keeper ? 17 : 8; } }
        public Enemy() { }
        public Enemy(Monster kind, V pos, int floor, float delay)
        {
            Reset(kind,pos,floor,delay);
        }

        public Enemy Reset(Monster kind,V pos,int floor,float delay)
        {
            Kind=kind;
            Pos=pos;
            Velocity=default;
            Cooldown=delay;
            Poison=Burn=Frozen=PoisonTick=BurnTick=0;
            Flash=Windup=Dash=Chill=0;
            Pattern=0;
            Ascended=false;
            var info=Catalog.Monsters[(int)kind];
            MaxHp=Hp=info.Hp+floor*info.Growth;
            return this;
        }
    }

    internal sealed class Drop
    {
        public Loot Kind;
        public V Pos;
        public int Price, Id;
        public Drop(Loot kind, V pos, int price = 0, int id = 0)
        {
            Kind = kind;
            Pos = pos;
            Price = price;
            Id = id;
        }
    }

    internal sealed class Room
    {
        public int X, Y, Seed, Depth, Wave;
        public RoomKind Kind;
        public bool Visited, Sealed;
        public readonly List<V> Patches = new List<V>();
        public const int PatchRadius = 22;
        public static bool Slows(Terrain t) => t == Terrain.Water || t == Terrain.Void;
        public static bool Pulses(Terrain t) => t == Terrain.Thorns || t == Terrain.Heat ||
            t == Terrain.Light || t == Terrain.Shadow;
        // Clockwise from north. The reverse exit is always (direction + 2) % 4.
        public readonly Room[] Exits = new Room[4];
        public readonly List<Enemy> Enemies = new List<Enemy>();
        public readonly List<Drop> Drops = new List<Drop>();
        public readonly List<V> Rocks = new List<V>();
        public bool Clear { get { return Enemies.Count == 0; } }

        public static readonly V Center = new V(240, 168);
        public static readonly V[] Doors = {
            new V(240, 69), new V(447, 168), new V(240, 267), new V(33, 168)
        };
        public static readonly V[] Directions = {
            new V(0,-1), new V(1,0), new V(0,1), new V(-1,0)
        };
    }

    internal static class Dungeon
    {
        // Grow a tree on a 5x5 map. Every later room has exactly one parent.
        public static List<Room> Generate(Random rng, int floor, int branch = 0, Reuse<Enemy> pool = null)
        {
            Chapter area = Catalog.Regions[(int)Catalog.Route(floor, branch)];
            var rooms = new List<Room> { new Room { Kind = RoomKind.Start, Seed = rng.Next() } };
            int first = rng.Next(4);
            while (rooms.Count < 7 + floor)
            {
                var edges = new List<Tuple<Room, int>>();
                foreach (var room in rooms)
                {
                    if (rooms.Count <= 3 && room != rooms[0]) continue;
                    if (rooms.Count > 3 && room == rooms[0]) continue;
                    for (int i = 0; i < 4; i++)
                    {
                        int d = (first + i) % 4;
                        int x = room.X + (int)Room.Directions[d].X;
                        int y = room.Y + (int)Room.Directions[d].Y;
                        if (Math.Abs(x) > 2 || Math.Abs(y) > 2) continue;
                        if (rooms.Count <= 3 && d == (floor == 1 ? 2 : first)) continue;
                        if (rooms.Count > 3 && Math.Abs(x) + Math.Abs(y) == 1) continue;
                        if (!rooms.Any(r => r.X == x && r.Y == y))
                            edges.Add(Tuple.Create(room, d));
                    }
                }
                // Alternate paths favor long passages; main paths favor shorter branches.
                var edge = edges[rng.Next(edges.Count)];
                if (rooms.Count > 3)
                {
                    var other = edges[rng.Next(edges.Count)];
                    if (branch == 1 ? other.Item1.Depth > edge.Item1.Depth : other.Item1.Depth < edge.Item1.Depth)
                        edge = other;
                }
                Room parent = edge.Item1;
                int dir = edge.Item2;
                var child = new Room {
                    X = parent.X + (int)Room.Directions[dir].X,
                    Y = parent.Y + (int)Room.Directions[dir].Y,
                    Depth = parent.Depth + 1, Kind = RoomKind.Battle, Seed = rng.Next()
                };
                parent.Exits[dir] = child;
                child.Exits[(dir + 2) % 4] = parent;
                rooms.Add(child);
            }
            var leaves = rooms.Where(r => r.Exits.Count(e => e != null) == 1)
                              .OrderByDescending(r => r.Depth).ToList();
            leaves[0].Kind = RoomKind.Boss;
            leaves[leaves.Count - 1].Kind = RoomKind.Shrine;
            leaves[1].Kind = RoomKind.Shop;
            AddSecret(rooms,rng);
            AddTrial(rooms);
            foreach (Room room in rooms) Populate(room, floor, area,pool);
            return rooms;
        }

        // Append one optional leaf without advancing the route RNG used by old saves.
        static void AddTrial(List<Room> rooms)
        {
            foreach(var parent in rooms.OrderBy(r=>r.Kind==RoomKind.Battle?0:r.Kind==RoomKind.Start?1:2))
            {
                if(parent.Kind==RoomKind.Secret || parent.Kind==RoomKind.Boss) continue;
                for(int d=0;d<4;d++)
                {
                    int x=parent.X+(int)Room.Directions[d].X, y=parent.Y+(int)Room.Directions[d].Y;
                    if(Math.Abs(x)>2 || Math.Abs(y)>2 || rooms.Any(r=>r.X==x && r.Y==y)) continue;
                    var trial=new Room { X=x,Y=y,Kind=RoomKind.Trial,Depth=parent.Depth+1,
                        Seed=parent.Seed^0x531ab };
                    trial.Exits[(d+2)%4]=parent;
                    parent.Exits[d]=trial;
                    rooms.Add(trial);
                    return;
                }
            }
            throw new InvalidOperationException("No trial site");
        }

        public static void Wave(Room room,int floor,Chapter area,Reuse<Enemy> pool,V player)
        {
            room.Wave++;
            var rng=new Random(room.Seed+room.Wave);
            int offset=rng.Next(area.Enemies.Length);
            int count=2+floor/3+room.Wave;
            var spots=new List<V>();
            foreach(int x in new[]{112,176,304,368})
                foreach(int y in new[]{118,218}) spots.Add(new V(x,y));
            int i=0;
            foreach(var p in spots.OrderByDescending(p=>(p-player).Length))
            {
                Monster kind=area.Enemies[(offset+i)%area.Enemies.Length];
                room.Enemies.Add((pool?.Rent()??new Enemy()).Reset(kind,p,floor,1+.24f*i));
                if(++i==count) break;
            }
        }

        // Score empty sites by adjacency. Opening one crack reveals all its passages.
        static void AddSecret(List<Room> rooms, Random rng)
        {
            var candidates = new List<Room>();
            for (int y = -2; y <= 2; y++)
            for (int x = -2; x <= 2; x++)
            {
                if (rooms.Any(r => r.X == x && r.Y == y)) continue;
                var site = new Room { Kind = RoomKind.Secret, X=x, Y=y, Sealed=true };
                for (int d=0; d<4; d++)
                {
                    var dir = Room.Directions[d];
                    site.Exits[d] = rooms.Find(r => r.X == x+dir.X && r.Y == y+dir.Y &&
                        (r.Kind == RoomKind.Battle || r.Kind == RoomKind.Start));
                }
                if (site.Exits.Any(r => r != null)) candidates.Add(site);
            }
            var secret = candidates.OrderByDescending(s => s.Exits.Count(r => r != null))
                .ThenBy(s => rng.Next()).First();
            secret.Seed = rng.Next();
            for (int d=0; d<4; d++)
                if (secret.Exits[d] != null) secret.Exits[d].Exits[(d+2)%4] = secret;
            rooms.Add(secret);
        }

        static void Populate(Room room, int floor, Chapter area, Reuse<Enemy> pool)
        {
            var rng = new Random(room.Seed);
            switch (room.Kind)
            {
                case RoomKind.Trial:
                    Wave(room,floor,area,pool,Room.Center);
                    if(Room.Pulses(area.Ground) || Room.Slows(area.Ground))
                    {
                        room.Patches.Add(new V(190,168));
                        room.Patches.Add(new V(290,168));
                    }
                    else
                    {
                        room.Rocks.Add(new V(190,168));
                        room.Rocks.Add(new V(290,168));
                    }
                    break;
                case RoomKind.Boss:
                    room.Enemies.Add((pool?.Rent() ?? new Enemy()).Reset(Monster.Keeper, Room.Center, floor, 1.2f));
                    break;
                case RoomKind.Shrine:
                    var options = Catalog.ShrinePool;
                    int id = Catalog.Draw(rng,options);
                    int other = Catalog.Draw(rng,options,id);
                    room.Drops.Add(new Drop(Loot.Relic,new V(174,168),0,id));
                    room.Drops.Add(new Drop(Loot.Relic,new V(306,168),0,other));
                    break;
                case RoomKind.Secret:
                    room.Drops.Add(new Drop(Loot.Relic,Room.Center,0,
                        Catalog.Draw(rng,Catalog.SecretPool)));
                    room.Drops.Add(new Drop(Loot.Bomb,new V(174,168)));
                    room.Drops.Add(new Drop(Loot.Coin,new V(306,168)));
                    break;
                case RoomKind.Shop:
                    room.Drops.Add(new Drop(Loot.Heart, new V(90,168), 2));
                    room.Drops.Add(new Drop(Loot.Relic, new V(240,168), 5,
                        Catalog.Draw(rng,Catalog.ShopPool)));
                    room.Drops.Add(new Drop(Loot.Bomb, new V(390,168), 2));
                    room.Drops.Add(new Drop(Loot.Charm, new V(312,110), 4,Catalog.Draw(rng)));
                    break;
                case RoomKind.Battle:
                    PopulateBattle(room, floor, area, rng,pool);
                    break;
            }
        }

        // Keep the reward zone and the approach to each door clear.
        static void PopulateBattle(Room room, int floor, Chapter area, Random rng, Reuse<Enemy> pool)
        {
            int mirror = rng.Next(2)==0 ? 1 : -1;
            void Rock(int x, int y) => room.Rocks.Add(Room.Center + new V(mirror*x,y));
            void Patch(int x, int y) => room.Patches.Add(Room.Center + new V(mirror*x,y));
            switch (area.Layout)
            {
                case 0: Rock(-91,-46); Rock(91,46); Rock(136,-46); break;
                case 1: Rock(-138,-45); Rock(-92,-45); Rock(-92,0); Rock(92,45); Rock(138,45); break;
                case 2: Patch(-100,-40); Patch(100,40); Rock(-140,42); Rock(140,-42); break;
                case 3: Patch(-74,0); Patch(74,0); Rock(-140,44); Rock(140,-44); break;
                case 4: foreach (int x in new[]{-120,120}) { Rock(x,-46); Rock(x,0); Rock(x,46); } break;
                case 5: Patch(-105,-48); Patch(105,48); Patch(105,-48); Rock(-105,48); break;
                case 6: Patch(-138,0); Patch(0,-45); Patch(138,0); Rock(-90,48); Rock(90,-48); break;
                case 7: Patch(-96,0); Patch(96,0); Rock(-144,-48); Rock(144,-48); Rock(144,48); Rock(-144,48); break;
                case 8: Patch(-135,-45); Patch(135,45); Patch(-80,40); Patch(80,-40); Rock(0,-42); break;
            }
            // Vary sight lines within one region without blocking the door approaches.
            int cover = rng.Next(4);
            if ((cover & 1) != 0) Rock(-48,-52);
            if ((cover & 2) != 0) Rock(48,52);
            var spots = new List<V>();
            for (int x = 96; x <= 384; x += 48)
            for (int y = 120; y <= 216; y += 48)
            {
                var p = new V(x + rng.Next(-5,6), y + rng.Next(-5,6));
                if (room.Rocks.All(r => (r-p).Length > 23) && Room.Doors.All(d => (d-p).Length > 58))
                    spots.Add(p);
            }
            spots = spots.OrderBy(p => rng.Next()).ToList();
            int count = Math.Min(3 + floor/2 + rng.Next(2), spots.Count);
            int first = rng.Next(area.Enemies.Length);
            for (int j=0; j<count; j++)
                room.Enemies.Add((pool?.Rent() ?? new Enemy()).Reset(area.Enemies[(j+first)%area.Enemies.Length],
                    spots[j],floor,.8f+.28f*j));
        }
    }
}
