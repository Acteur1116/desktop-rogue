using System;

namespace DesktopRogue
{
    internal static partial class Dungeon
    {
        internal static int Population(Room r,int floor)
        {
            int extra=r.Depth>2 && r.Seed%3==0?1:0;
            return r.Shape switch
            {
                RoomShape.Nook => 4+(floor-1)/2,
                RoomShape.Standard => 5+floor/2+extra,
                RoomShape.Cross => 5+floor/2,
                RoomShape.Tee => 5+floor/2+extra,
                RoomShape.Hall => 7+floor+extra,
                RoomShape.Elbow => 6+floor+extra,
                _ => 5+floor+extra
            };
        }

        static bool Free(Room r,V p,V player,int gap)
        {
            if(!r.Inside(p,17) || !r.ClearOfDoors(p,65) || (player-p).Squared<(r.Shape==RoomShape.Nook?32*32:60*60)) return false;
            if(r.Clockwork && (p-r.Plate).Squared<26*26) return false;
            foreach(var rock in r.Rocks) if((rock-p).Squared<25*25) return false;
            foreach(var jar in r.Containers) if((jar-p).Squared<24*24) return false;
            foreach(var patch in r.Patches) if((patch-p).Squared<24*24) return false;
            foreach(var foe in r.Enemies) if((foe.Pos-p).Squared<gap*gap) return false;
            return true;
        }

        // Prefer additional mobile enemies to stacking stationary turrets, splitters and rings.
        static Monster PackMember(Room r,Chapter area,int index)
        {
            var types=area.Enemies;
            if(r.Clockwork) return r.Enemies[index%3].Kind;
            if(r.Kind==RoomKind.Observatory) return r.Wave==1?Monster.Moth:Monster.Dancer;
            for(int i=0;i<types.Length;i++)
            {
                var type=types[(index+i)%types.Length];
                bool rangedSlot=index%3==0 && (type==Monster.Eye || type==Monster.Beetle);
                if(type==Monster.Wisp || type==Monster.Moth || rangedSlot) return type;
            }
            return types[index%types.Length];
        }

        internal static void Reinforce(Room room,int floor,Chapter area,Reuse<Enemy> pool,V player)
        {
            int original=room.Enemies.Count;
            int target=room.Kind==RoomKind.Battle?Population(room,floor):original+1;
            var rng=new Random(room.Seed ^ (room.Wave*191) ^ 0x7331);
            int first=rng.Next(area.Enemies.Length);
            for(int i=original;i<target;i++)
            {
                V p=default;
                int attempt=0;
                for(;attempt<96;attempt++)
                {
                    p=new V(rng.Next(room.Left+18,room.Right-17),rng.Next(room.Top+18,room.Bottom-17));
                    if(Free(room,p,player,attempt<40?42:28)) break;
                }
                if(attempt==96)
                {
                    // A narrow room can have only a few free pockets between its door approaches.
                    bool found=false;
                    for(int y=room.Top+18;y<room.Bottom-17 && !found;y+=6)
                    for(int x=room.Left+18;x<room.Right-17;x+=6)
                    {
                        p=new V(x,y);
                        if(Free(room,p,player,28)) { found=true; break; }
                    }
                    if(!found) break;
                }
                var type=PackMember(room,area,first+i-original);
                // Extra bodies use first-floor health. Movement and attack speed still follow the chapter.
                room.Enemies.Add((pool?.Rent()??new Enemy()).Reset(type,p,1,1.15f+.23f*i));
            }
        }
    }
}
