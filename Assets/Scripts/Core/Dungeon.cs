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

    internal enum RoomShape { Standard, Nook, Gallery, Shaft, Hall }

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
        public RoomShape Shape { get; private set; }
        public int HalfW { get; private set; }=207;
        public int HalfH { get; private set; }=99;
        public int Left => 240-HalfW;
        public int Right => 240+HalfW;
        public int Top => 168-HalfH;
        public int Bottom => 168+HalfH;
        public int PanX => Math.Max(0,HalfW-207);
        public int PanY => Math.Max(0,HalfH-99);
        public V Door(int d) => Center+Directions[d]*(d%2==0?HalfH:HalfW);
        public bool Inside(V p,int margin) => p.X>=Left+margin && p.X<=Right-margin &&
            p.Y>=Top+margin && p.Y<=Bottom-margin;
        public bool ClearOfDoors(V p,int gap)
        {
            for(int i=0;i<4;i++) if((p-Door(i)).Squared<=gap*gap) return false;
            return true;
        }
        public void Size(RoomShape shape)
        {
            Shape=shape;
            (HalfW,HalfH)=shape switch {
                RoomShape.Nook=>(141,81), RoomShape.Gallery=>(345,75),
                RoomShape.Shaft=>(129,219), RoomShape.Hall=>(321,189),
                _=>(207,99)
            };
        }
        public static readonly V[] Directions = {
            new V(0,-1), new V(1,0), new V(0,1), new V(-1,0)
        };
    }

    internal static class Dungeon
    {
        public const int Radius=4;
        public static int Count(int floor) => 13+3*floor;

        // Keep the original sequence of random calls for saves made before 1.2.
        // New floors start from three arms. Extra cross-links never gate critical rooms.
        public static List<Room> Generate(Random rng, int floor, int branch = 0, Reuse<Enemy> pool = null, bool classic=false)
        {
            int radius=classic?2:Radius;
            Chapter area = Catalog.Regions[(int)Catalog.Route(floor, branch)];
            var rooms = new List<Room> { new Room { Kind = RoomKind.Start, Seed = rng.Next() } };
            int first = rng.Next(4);
            while (rooms.Count < (classic?7+floor:Count(floor)-2))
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
                        if (Math.Abs(x) > radius || Math.Abs(y) > radius) continue;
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
                    if ((branch == 1 || !classic && rooms.Count<9) ? other.Item1.Depth > edge.Item1.Depth : other.Item1.Depth < edge.Item1.Depth)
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
            AddSecret(rooms,rng,radius);
            AddTrial(rooms,radius);
            if(!classic) VaryFloor(rooms);

            foreach (Room room in rooms) Populate(room, floor, area,pool);
            return rooms;
        }

        static void VaryFloor(List<Room> rooms)
        {
            var random=new Random(rooms[0].Seed^0x45718);
            var fights=rooms.Where(r=>r.Kind==RoomKind.Battle).OrderBy(r=>random.Next()).ToArray();
            RoomShape[] shapes={RoomShape.Gallery,RoomShape.Shaft,RoomShape.Hall,RoomShape.Nook,
                RoomShape.Standard,RoomShape.Standard,RoomShape.Nook};
            int links=0;
            for(int i=0;i<fights.Length;i++)
            {
                var a=fights[i];
                a.Size(shapes[i%shapes.Length]);
                // Only join consecutive depths, so existing shortest paths stay valid.
                if(links>=rooms.Count/8) continue;
                for(int d=0;d<4;d++)
                {
                    if(a.Exits[d]!=null) continue;
                    V v=Room.Directions[d];
                    var b=Array.Find(fights,r=>r.X==a.X+v.X && r.Y==a.Y+v.Y && r.Depth==a.Depth+1);
                    if(b==null) continue;
                    a.Exits[d]=b;
                    b.Exits[(d+2)%4]=a;
                    links++;
                    break;
                }
            }
        }

        // Append one optional leaf without advancing the route RNG used by old saves.
        static void AddTrial(List<Room> rooms,int radius)
        {
            foreach(var parent in rooms.OrderBy(r=>r.Kind==RoomKind.Battle?0:r.Kind==RoomKind.Start?1:2))
            {
                if(parent.Kind==RoomKind.Secret || parent.Kind==RoomKind.Boss) continue;
                for(int d=0;d<4;d++)
                {
                    int x=parent.X+(int)Room.Directions[d].X, y=parent.Y+(int)Room.Directions[d].Y;
                    if(Math.Abs(x)>radius || Math.Abs(y)>radius || rooms.Any(r=>r.X==x && r.Y==y)) continue;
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
        static void AddSecret(List<Room> rooms, Random rng,int radius)
        {
            var candidates = new List<Room>();
            for (int y = -radius; y <= radius; y++)
            for (int x = -radius; x <= radius; x++)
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

        // Staggered alcoves leave a clear axial path from every door to the reward.
        static void PopulateSized(Room room,int floor,Chapter area,Random rng,Reuse<Enemy> pool)
        {
            bool tall=room.Shape==RoomShape.Shaft;
            bool small=room.Shape==RoomShape.Nook;
            bool hall=room.Shape==RoomShape.Hall;
            int side=rng.Next(2)==0?1:-1;
            int variant=rng.Next(3);
            V Place(int u,int v) => Room.Center+(tall?new V(v,u):new V(u,v));
            int step=small?72:tall?69:hall?94:100;
            int count=small?1:tall?2:3;
            bool terrain=Room.Pulses(area.Ground)||Room.Slows(area.Ground);
            for(int i=-count;i<=count;i++)
            {
                if(i==0) continue;
                int sign=(i%2==0?-1:1)*side*Math.Sign(i);
                int u=i*step,v=sign*(hall?82:tall?65:43);
                if(terrain && (i+variant)%2==0) room.Patches.Add(Place(u,v));
                else room.Rocks.Add(Place(u,v));
                if(hall || tall && variant==1) room.Rocks.Add(Place(u,-v));
                if(hall) room.Rocks.Add(Place(u,sign*119));
            }
            var spots=new List<V>();
            for(int x=room.Left+30;x<=room.Right-26;x+=42)
            for(int y=room.Top+29;y<=room.Bottom-24;y+=40)
            {
                var p=new V(x+rng.Next(-4,5),y+rng.Next(-4,5));
                if(room.ClearOfDoors(p,60) && room.Rocks.All(r=>(r-p).Squared>24*24)) spots.Add(p);
            }
            int n=small?3:3+floor/2+(hall?1:0);
            int offset=rng.Next(area.Enemies.Length);
            // Spread spawns along the long axis, without changing the route RNG.
            var candidates=spots.OrderBy(p=>tall?p.Y:p.X).ToArray();
            for(int i=0;i<n;i++)
            {
                int k=rng.Next(i*candidates.Length/n,(i+1)*candidates.Length/n);
                Monster kind=area.Enemies[(offset+i)%area.Enemies.Length];
                room.Enemies.Add((pool?.Rent()??new Enemy()).Reset(kind,candidates[k],floor,1+.23f*i));
            }
        }

        // Keep the reward zone and the approach to each door clear.
        static void PopulateBattle(Room room, int floor, Chapter area, Random rng, Reuse<Enemy> pool)
        {
            if(room.Shape!=RoomShape.Standard)
            {
                PopulateSized(room,floor,area,rng,pool);
                return;
            }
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
                if (room.Rocks.All(r => (r-p).Length > 23) && room.ClearOfDoors(p,58))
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
