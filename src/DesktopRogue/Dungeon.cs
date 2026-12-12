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
        public float Length { get { return (float)Math.Sqrt(X * X + Y * Y); } }
        public V Unit { get { float d = Length; return d < .001f ? new V() : this * (1 / d); } }
        public V Turn(float angle)
        {
            float c = (float)Math.Cos(angle), s = (float)Math.Sin(angle);
            return new V(X * c - Y * s, X * s + Y * c);
        }
    }

    internal enum RoomKind { Start, Battle, Shrine, Shop, Boss }
    internal enum Monster { Wisp, Eye, Beetle, Keeper }
    internal enum Loot { Coin, Heart, Bomb, Relic, Portal }

    internal sealed class Enemy
    {
        public Monster Kind;
        public V Pos, Velocity;
        public float Cooldown, Flash, Windup, Dash;
        public int Hp, MaxHp, Pattern;
        public int Radius { get { return Kind == Monster.Keeper ? 17 : 8; } }
        public Enemy(Monster kind, V pos, int floor, float delay)
        {
            Kind = kind;
            Pos = pos;
            Cooldown = delay;
            MaxHp = Hp = kind == Monster.Keeper ? 48 + 24 * floor :
                         (kind == Monster.Wisp ? 3 : 5) + floor;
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
        public int X, Y, Seed, Depth;
        public RoomKind Kind;
        public bool Visited;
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
        public static List<Room> Generate(Random rng, int floor)
        {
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
                var edge = edges[rng.Next(edges.Count)];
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
            foreach (Room room in rooms) Populate(room, floor);
            return rooms;
        }

        static void Populate(Room room, int floor)
        {
            var rng = new Random(room.Seed);
            switch (room.Kind)
            {
                case RoomKind.Boss:
                    room.Enemies.Add(new Enemy(Monster.Keeper, Room.Center, floor, 1.2f));
                    break;
                case RoomKind.Shrine:
                    int id = rng.Next(Game.Relics.Length);
                    room.Drops.Add(new Drop(Loot.Relic, new V(198,168), 0, id));
                    room.Drops.Add(new Drop(Loot.Relic, new V(282,168), 0,
                        (id + rng.Next(1, Game.Relics.Length)) % Game.Relics.Length));
                    break;
                case RoomKind.Shop:
                    room.Drops.Add(new Drop(Loot.Heart, new V(160,168), 2));
                    room.Drops.Add(new Drop(Loot.Relic, Room.Center, 5, rng.Next(Game.Relics.Length)));
                    room.Drops.Add(new Drop(Loot.Bomb, new V(320,168), 2));
                    break;
                case RoomKind.Battle:
                    var spots = new List<V>();
                    for (int x = 110; x <= 370; x += 65)
                        for (int y = 110; y <= 226; y += 58)
                            spots.Add(new V(x + rng.Next(-10,11), y + rng.Next(-7,8)));
                    spots = spots.OrderBy(p => rng.Next()).ToList();
                    int n = 2 + floor + rng.Next(2);
                    for (int j = 0; j < n; j++)
                        room.Enemies.Add(new Enemy((Monster)((j + room.Seed % 3) % 3),
                            spots[j], floor, .8f + .28f * j));
                    room.Rocks.AddRange(spots.Skip(n).Take(rng.Next(2, 6)));
                    break;
            }
        }
    }
}
