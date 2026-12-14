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

    internal enum RoomKind { Start = 0, Battle = 1, Shrine = 2, Shop = 3, Boss = 4, Secret = 5, Trial = 6, Vault = 7, Spring = 8, Forge = 9, Observatory = 10, Bazaar = 11, Eclipse = 12, Sentinel = 13 }
    internal enum Monster { Wisp = 0, Eye = 1, Beetle = 2, Moth = 3, Spore = 4, Totem = 5, Shade = 6, Keeper = 7, Dancer = 8, Chime = 9 }
    internal enum Loot { Coin = 0, Heart = 1, Bomb = 2, Relic = 3, Portal = 4, Charm = 5, Gate = 6, Water = 7, Ward = 8, Chest = 9, Offer = 10 }

    internal sealed class Enemy
    {
        public Monster Kind;
        public V Pos, Velocity, Push;
        public float Poison, Burn, Frozen, PoisonTick, BurnTick;
        public float Cooldown, Flash, Windup, Dash, Chill, FlareReady;
        public int Hp, MaxHp, Pattern;
        public bool Ascended;
        public float AwakenedAt, PulseTimer;
        public int Mutation;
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
            Velocity=Push=default;
            Cooldown=delay;
            Poison=Burn=Frozen=PoisonTick=BurnTick=0;
            Flash=Windup=Dash=Chill=FlareReady=0;
            Pattern=0;
            Ascended=false;
            AwakenedAt=0;
            Mutation=0;
            PulseTimer=1.75f;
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

    internal enum RoomShape { Standard, Nook, Gallery, Shaft, Hall, Elbow, Cross, Tee }

    internal sealed class Room
    {
        public int X, Y, Seed, Depth, Wave;
        public RoomKind Kind;
        public bool Visited, Sealed;
        public int Layout, Elite;
        public bool Refreshed;
        public bool Guardian => Kind==RoomKind.Boss || Kind==RoomKind.Eclipse || Kind==RoomKind.Sentinel;
        public readonly List<V> Patches = new List<V>();
        public const int PatchRadius = 22;
        public static bool Slows(Terrain t) => t == Terrain.Water || t == Terrain.Void;
        public static bool Pulses(Terrain t) => t == Terrain.Thorns || t == Terrain.Heat ||
            t == Terrain.Light || t == Terrain.Shadow;
        // Clockwise from north. The reverse exit is always (direction + 2) % 4.
        public readonly Room[] Exits = new Room[4];
        public readonly List<Enemy> Enemies = new List<Enemy>();
        public readonly List<Drop> Drops = new List<Drop>();
        // Fixed positions from the room seed. A bit per container stores one-time breakage.
        public readonly List<V> Containers=new List<V>();
        public int Broken;
        public bool BrokenAt(int i) => (Broken & (1<<i))!=0;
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
        // The anchor holds the external doors. Signed extensions occupy adjacent cells.
        public int ExtX, ExtY;
        public int Cells => Shape==RoomShape.Elbow?3:(1+Math.Abs(ExtX))*(1+Math.Abs(ExtY));
        public (int x,int y) Cell(int i) =>
            (X+(i==1 || i==3?ExtX:0),Y+(i>=2 || i==1 && ExtX==0?ExtY:0));
        public bool Occupies(int x,int y)
        {
            for(int i=0;i<Cells;i++) if(Cell(i)==(x,y)) return true;
            return false;
        }
        public V Door(int d) => Center+Directions[d]*(d%2==0?HalfH:HalfW)-
            (d%2==0?new V(ExtX*(HalfW/2),0):new V(0,ExtY*(HalfH/2)));
        public const int CutX=48,CutY=42;
        public V Plate => Center+new V((Seed%2==0?-1:1)*55,-58);
        public bool Clockwork => Shape==RoomShape.Cross || Shape==RoomShape.Tee;
        public int CornerX => Clockwork?84:CutX;
        public int CornerY => Clockwork?45:CutY;
        public bool Notch(V p,int margin=0)
        {
            if(Shape==RoomShape.Elbow)
                return (p.X-240)*ExtX>CutX-margin && (p.Y-168)*ExtY>CutY-margin;
            return Clockwork && Math.Abs(p.X-240)>CornerX-margin &&
                (Shape==RoomShape.Cross?Math.Abs(p.Y-168):p.Y-168)>CornerY-margin;
        }
        public V Clamp(V p,int margin)
        {
            p.X=Math.Max(Left+margin,Math.Min(Right-margin,p.X));
            p.Y=Math.Max(Top+margin,Math.Min(Bottom-margin,p.Y));
            if(Notch(p,margin))
            {
                int sx=Math.Sign(p.X-240),sy=Math.Sign(p.Y-168);
                if(Math.Abs(p.X-240)-CornerX < Math.Abs(p.Y-168)-CornerY)
                    p.X=240+sx*(CornerX-margin);
                else p.Y=168+sy*(CornerY-margin);
            }
            return p;
        }
        public bool Inside(V p,int margin) => p.X>=Left+margin && p.X<=Right-margin &&
            p.Y>=Top+margin && p.Y<=Bottom-margin && !Notch(p,margin);
        public bool ClearOfDoors(V p,int gap)
        {
            for(int i=0;i<4;i++) if((p-Door(i)).Squared<=gap*gap) return false;
            return true;
        }
        public void Size(RoomShape shape)
        {
            Shape=shape;
            (HalfW,HalfH)=shape switch {
                RoomShape.Cross=>(236,130), RoomShape.Tee=>(226,126),
                RoomShape.Nook=>(141,81), RoomShape.Gallery=>(345,75),
                RoomShape.Shaft=>(129,219), RoomShape.Hall=>(321,189),RoomShape.Elbow=>(321,189),
                _=>(207,99)
            };
        }
        public static readonly V[] Directions = {
            new V(0,-1), new V(1,0), new V(0,1), new V(-1,0)
        };
    }

    internal static partial class Dungeon
    {
        public const int Radius=4;
        static int BaseCount(int floor) => 13+3*floor;
        public static int Count(int floor) => BaseCount(floor)+6;

        // Keep the original sequence of random calls for saves made before 1.2.
        // New floors start from three arms. Extra cross-links never gate critical rooms.
        public static List<Room> Generate(Random rng, int floor, int branch = 0, Reuse<Enemy> pool = null, bool classic=false,bool singleCell=false,bool annexes=true,bool stars=true,bool night=true,bool ecology=true,bool packs=true)
        {
            List<Room> rooms;
            night=night && stars && annexes && !singleCell && !classic;
            ecology=ecology && night;
            // Retry before renting enemies if a dense graph has no legal footprint assignment.
            do { rooms=Graph(rng,floor,branch,classic); }
            while(!classic && !singleCell && (!FitRooms(rooms) ||
                annexes && (!Annex(rooms,RoomKind.Spring) || !Annex(rooms,RoomKind.Forge) ||
                    stars && !Annex(rooms,RoomKind.Observatory) ||
                    night && (!Annex(rooms,RoomKind.Bazaar) || !Annex(rooms,RoomKind.Eclipse)) ||
                    ecology && !Annex(rooms,RoomKind.Sentinel))));
            if(ecology)
            {
                var chosen=rooms.Where(r=>r.Kind==RoomKind.Battle && r.Shape==RoomShape.Standard)
                    .OrderByDescending(r=>r.Depth).ThenBy(r=>r.Seed).Take(2).ToArray();
                chosen[0].Size(RoomShape.Cross);
                chosen[1].Size(RoomShape.Tee);
            }
            var area=Catalog.Regions[(int)Catalog.Route(floor,branch)];
            foreach(var room in rooms)
            {
                if(stars && annexes && !classic && !singleCell && room.Kind==RoomKind.Battle)
                    room.Layout=1+room.Seed%6;
                Populate(room,floor,area,pool);
                if(annexes && !classic && !singleCell && room.Kind==RoomKind.Battle)
                    Furnish(room);
            }
            if(night)
            {
                int k=0;
                foreach(var room in rooms.Where(r=>r.Kind==RoomKind.Battle && r.Depth>1)
                    .OrderByDescending(r=>r.Depth).ThenBy(r=>r.Seed).Take(3))
                {
                    room.Elite=1+(k+rooms[0].Seed%3)%3;
                    k++;
                    room.Enemies[room.Seed%room.Enemies.Count].Mutation=room.Elite;
                }
            }
            // Keep the original layout, container positions and elite selection intact.
            if(packs && ecology)
                foreach(var room in rooms)
                    if(room.Kind==RoomKind.Battle || room.Kind==RoomKind.Trial || room.Kind==RoomKind.Observatory)
                        Reinforce(room,floor,area,pool,Room.Center);
            return rooms;
        }

        static bool Annex(List<Room> rooms,RoomKind kind)
        {
            var rng=new Random(rooms[0].Seed^(int)kind*7919);
            bool star=kind==RoomKind.Observatory;
            var source=star?RoomKind.Forge:kind==RoomKind.Eclipse?RoomKind.Bazaar:RoomKind.Battle;
            var candidates=rooms.Where(r=>r.Kind==source).OrderBy(r=>rng.Next()).ToArray();
            foreach(var parent in candidates)
            {
                int first=rng.Next(4);
                for(int i=0;i<4;i++)
                {
                    int d=(i+first)%4;
                    if(parent.Exits[d]!=null) continue;
                    int x=parent.X+(int)Room.Directions[d].X,y=parent.Y+(int)Room.Directions[d].Y;
                    if(Math.Abs(x)>Radius || Math.Abs(y)>Radius || rooms.Any(r=>r.Occupies(x,y))) continue;
                    var child=new Room { X=x,Y=y,Kind=kind,Depth=parent.Depth+1,Seed=rng.Next() };
                    parent.Exits[d]=child;
                    child.Exits[(d+2)%4]=parent;
                    if(star || kind==RoomKind.Eclipse) child.Sealed=true;
                    else if(kind==RoomKind.Bazaar)
                    {
                        int pair=child.Seed%3*2;
                        child.Drops.Add(new Drop(Loot.Offer,new V(164,168),0,pair));
                        child.Drops.Add(new Drop(Loot.Offer,new V(316,168),0,pair+1));
                    }
                    else if(kind!=RoomKind.Sentinel) child.Drops.Add(kind==RoomKind.Spring?new Drop(Loot.Water,Room.Center):
                        new Drop(Loot.Ward,Room.Center,3));
                    // Trial stays last for checkpoints that omit the unvisited trial.
                    rooms.Insert(rooms.Count-1,child);
                    return true;
                }
            }
            return false;
        }

        static void Furnish(Room room)
        {
            var rng=new Random(room.Seed^0x14ad);
            int wanted=room.Cells>1?3:2;
            for(int i=0;i<40 && room.Containers.Count<wanted;i++)
            {
                int u=rng.Next(2)==0?-1:1,v=rng.Next(2)==0?-1:1;
                V p=Room.Center+new V(u*rng.Next(55,room.HalfW-20),v*(room.HalfH-24));
                if(!room.Inside(p,18) || !room.ClearOfDoors(p,55) ||
                    room.Clockwork && (p-room.Plate).Squared<30*30 ||
                    room.Containers.Any(q=>(p-q).Squared<42*42) || room.Rocks.Any(q=>(p-q).Squared<25*25) ||
                    room.Patches.Any(q=>(p-q).Squared<32*32) ||
                    room.Enemies.Any(e=>(p-e.Pos).Squared<24*24)) continue;
                room.Containers.Add(p);
            }
        }

        static List<Room> Graph(Random rng,int floor,int branch,bool classic)
        {
            int radius=classic?2:Radius;
            var rooms = new List<Room> { new Room { Kind = RoomKind.Start, Seed = rng.Next() } };
            int first = rng.Next(4);
            while (rooms.Count < (classic?7+floor:BaseCount(floor)-2))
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

            return rooms;
        }

        static readonly RoomShape[] Large={RoomShape.Hall,RoomShape.Elbow,RoomShape.Gallery,RoomShape.Shaft};
        static bool FitRooms(List<Room> rooms)
        {
            var order=new Random(rooms[0].Seed^0x13b9);
            var fights=rooms.Where(r=>r.Kind==RoomKind.Battle).OrderBy(r=>order.Next()).ToArray();
            var taken=new bool[2*Radius+1,2*Radius+1];
            foreach(var r in rooms) taken[r.X+Radius,r.Y+Radius]=true;
            foreach(var r in fights) r.Size(RoomShape.Standard);

            bool Place(int index)
            {
                if(index==Large.Length) return true;
                var shape=Large[index];
                foreach(var r in fights)
                {
                    if(r.Cells!=1) continue;
                    int x=r.X+Radius,y=r.Y+Radius;
                    for(int n=0;n<4;n++)
                    {
                        int turn=(n+r.Seed%4)%4;
                        int dx=shape==RoomShape.Shaft?0:(turn&1)==0?-1:1;
                        int dy=shape==RoomShape.Gallery?0:(turn&2)==0?-1:1;
                        int u=x+dx,v=y+dy;
                        if(u<0 || v<0 || u>2*Radius || v>2*Radius ||
                            dx!=0 && taken[u,y] || dy!=0 && taken[x,v] ||
                            shape==RoomShape.Hall && taken[u,v]) continue;
                        r.ExtX=dx; r.ExtY=dy;
                        r.Size(shape);
                        void Mark(bool value)
                        {
                            if(dx!=0) taken[u,y]=value;
                            if(dy!=0) taken[x,v]=value;
                            if(shape==RoomShape.Hall) taken[u,v]=value;
                        }
                        Mark(true);
                        if(Place(index+1)) return true;
                        Mark(false);
                        r.ExtX=r.ExtY=0;
                        r.Size(RoomShape.Standard);
                    }
                }
                return false;
            }
            if(!Place(0)) return false;
            int small=0;
            foreach(var r in fights)
                if(r.Cells==1 && small++%3==0) r.Size(RoomShape.Nook);
            return true;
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

        public static void StarWave(Room room,int floor,Reuse<Enemy> pool,V player)
        {
            room.Wave++;
            bool second=room.Wave==2;
            var kinds=second ? new[]{Monster.Chime,Monster.Dancer,Monster.Dancer,Monster.Eye}
                             : new[]{Monster.Totem,Monster.Moth,Monster.Moth,Monster.Beetle};
            var points=new[]{new V(122,119),new V(358,119),new V(122,217),new V(358,217),
                new V(192,168),new V(288,168)};
            int i=0;
            foreach(var p in points.OrderByDescending(p=>(p-player).Squared))
            {
                room.Enemies.Add((pool?.Rent()??new Enemy()).Reset(kinds[i],p,floor,1.1f+i*.25f));
                if(++i==(floor>=3 || second?4:3)) break;
            }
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
                case RoomKind.Observatory:
                    StarWave(room,floor,pool,Room.Center);
                    break;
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
                case RoomKind.Sentinel:
                    var sentinel=(pool?.Rent()??new Enemy()).Reset(Monster.Keeper,Room.Center,floor,1.3f);
                    sentinel.Hp=sentinel.MaxHp=24+floor*8;
                    room.Enemies.Add(sentinel);
                    break;
                case RoomKind.Eclipse:
                    var hidden=(pool?.Rent()??new Enemy()).Reset(Monster.Keeper,Room.Center,floor,1.45f);
                    hidden.MaxHp=hidden.Hp=52+floor*16;
                    room.Enemies.Add(hidden);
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

        // Legacy layouts keep the same room seed stream. Leave a clear cross for rewards and space around each door.
        static void WingLayout(Room room,int floor,Chapter area,Random rng,Reuse<Enemy> pool)
        {
            bool tall=room.Shape==RoomShape.Shaft;
            bool open=room.Shape==RoomShape.Hall || room.Shape==RoomShape.Elbow;
            int variant=rng.Next(3),flip=rng.Next(2)==0?-1:1;
            if(room.Layout!=0) variant=room.Layout-1;
            bool terrain=Room.Pulses(area.Ground) || Room.Slows(area.Ground);
            void Cover(int u,int v,bool patch)
            {
                V p=Room.Center+(tall?new V(v,u):new V(u,v));
                if(!room.Inside(p,27) || !room.ClearOfDoors(p,53)) return;
                if(terrain && patch) room.Patches.Add(p);
                else room.Rocks.Add(p);
            }
            int step=tall?58:86;
            int offset=open?75:tall?64:42;
            for(int i=-3;i<=3;i++)
            {
                if(i==0) continue;
                int sign=Math.Sign(i)*flip;
                int u=i*step;
                if(variant==0) // Broken colonnade
                {
                    Cover(u,offset,i==-2);
                    if(open || i%2!=0) Cover(u,-offset,i==1);
                }
                else if(variant==1) // Alternating slalom
                {
                    int side=i%2==0?-sign:sign;
                    Cover(u,side*offset,Math.Abs(i)==2);
                    if(open) Cover(u,side*127,false);
                }
                else if(variant==3) // Broad central aisle, narrow at the ends.
                {
                    int v=offset+(3-Math.Abs(i))*(open?26:tall?12:2);
                    Cover(u,v,i<0);
                    Cover(u,-v,i>0);
                }
                else if(variant==4) // Opposed hooks.
                {
                    Cover(u,sign*offset,Math.Abs(i)==1);
                    if(Math.Abs(i)==2) Cover(u,-sign*offset,false);
                    if(open && Math.Abs(i)==1) Cover(u+sign*41,sign*124,false);
                }
                else if(variant==5) // Twin galleries with a gap in each row.
                {
                    if(i!=-1) Cover(u,offset,Math.Abs(i)==2);
                    if(i!=1) Cover(u,-offset,Math.Abs(i)==3);
                    if(open && Math.Abs(i)!=2) Cover(u,-sign*132,false);
                }
                else // Paired islands
                {
                    Cover(u,sign*offset,Math.Abs(i)==1);
                    if(open || Math.Abs(i)==2) Cover(u,-sign*offset,i==-2);
                    if(open && Math.Abs(i)==2) Cover(u+sign*45,-sign*123,false);
                }
            }
            var spots=new List<V>();
            for(int x=room.Left+32;x<room.Right-24;x+=42)
            for(int y=room.Top+30;y<room.Bottom-23;y+=40)
            {
                var p=new V(x+rng.Next(-4,5),y+rng.Next(-4,5));
                if(room.Inside(p,18) && room.ClearOfDoors(p,64) &&
                   room.Rocks.All(r=>(r-p).Squared>25*25)) spots.Add(p);
            }
            var ordered=spots.OrderBy(p=>tall?p.Y:p.X).ToArray();
            int count=3+floor/2+(open?1:0),first=rng.Next(area.Enemies.Length);
            for(int i=0;i<count;i++)
            {
                int k=rng.Next(i*ordered.Length/count,(i+1)*ordered.Length/count);
                var kind=area.Enemies[(first+i)%area.Enemies.Length];
                room.Enemies.Add((pool?.Rent()??new Enemy()).Reset(kind,ordered[k],floor,1+.23f*i));
            }
        }

        // Keep the reward zone and the approach to each door clear.
        static void PopulateBattle(Room room, int floor, Chapter area, Random rng, Reuse<Enemy> pool)
        {
            if(room.Clockwork)
            {
                var visitor=room.Seed%3;
                var types=visitor==0?new[]{Monster.Moth,Monster.Wisp,Monster.Dancer}:
                    visitor==1?new[]{Monster.Beetle,Monster.Eye,Monster.Wisp}:
                    new[]{Monster.Chime,Monster.Moth,Monster.Eye};
                int sign=rng.Next(2)==0?-1:1;
                V[] points={new V(-132,0),new V(132,0),new V(0,61),new V(0,-61),new V(52,0)};
                int n=3+floor/2;
                for(int i=0;i<n;i++)
                {
                    var p=Room.Center+points[i]*sign;
                    room.Enemies.Add((pool?.Rent()??new Enemy()).Reset(area.Enemies.Length==1?area.Enemies[0]:types[i%3],p,floor,1.2f+.22f*i));
                }
                return;
            }
            if(room.Cells>1)
            {
                WingLayout(room,floor,area,rng,pool);
                return;
            }
            if(room.Shape!=RoomShape.Standard)
            {
                PopulateSized(room,floor,area,rng,pool);
                return;
            }
            int mirror = rng.Next(2)==0 ? 1 : -1;
            void Rock(int x, int y) => room.Rocks.Add(Room.Center + new V(mirror*x,y));
            void Patch(int x, int y) => room.Patches.Add(Room.Center + new V(mirror*x,y));
            bool hazard=Room.Pulses(area.Ground) || Room.Slows(area.Ground);
            if(room.Layout==5)
            {
                foreach(int sign in new[]{-1,1})
                {
                    Rock(sign*112,sign*44);
                    Rock(sign*148,sign*44);
                    if(hazard) Patch(sign*76,-sign*42);
                    else Rock(sign*76,-sign*42);
                }
            }
            else if(room.Layout==6)
            {
                foreach(int sign in new[]{-1,1})
                {
                    Rock(sign*86,0);
                    Rock(sign*126,-sign*43);
                    if(hazard) Patch(sign*126,sign*43);
                }
            }
            else switch (area.Layout)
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
