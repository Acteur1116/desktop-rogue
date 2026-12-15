using System;
using System.IO;

namespace DesktopRogue
{
    // Checkpoints only exist outside combat. Replaying the route advances the same map RNG.
    // The immutable room graph is regenerated, then all mutable room data is restored.
    internal sealed partial class Game
    {
        // Branches uses four low bits. Older checkpoints have no generation flag.
        const int ExpandedMap=1<<16, MultiCell=1<<17, Annexes=1<<18, StarMap=1<<19, NightMap=1<<20, EcologyMap=1<<21, PackMap=1<<22;

        public byte[] Snapshot()
        {
            if (!Here.Clear || State==Phase.Lost || State==Phase.Won || State==Phase.Select)
                throw new InvalidOperationException("Not a safe room.");
            using var stream=new MemoryStream();
            using var w=new BinaryWriter(stream);
            w.Write(Seed);
            w.Write((int)Character);
            w.Write(Floor);
            w.Write(Branches | (ArtRank<<23) | (HeartRank<<25) | (classic?0:ExpandedMap) | (singleCell?0:MultiCell) | (annexes?Annexes:0) | (stars?StarMap:0) | (Night?NightMap:0) | (Ecology?EcologyMap:0) | (Packs?PackMap:0));
            // A negative index signals that the optional final room has been visited.
            bool trial=Rooms.Find(r=>r.Kind==RoomKind.Trial).Visited;
            int index=Rooms.IndexOf(Here);
            if(Rooms[Rooms.Count-1].Kind==RoomKind.Vault) index|=256;
            w.Write(trial?~index:index);
            w.Write(Player.X); w.Write(Player.Y);
            w.Write(Hp); w.Write(MaxHp); w.Write(Shield); w.Write(Coins); w.Write(Bombs); w.Write(Kills);
            w.Write((int)Active); w.Write(Charge);
            w.Write(Time); w.Write(Haste); w.Write(Invincible); w.Write(Intro);
            for(int i=0;i<14;i++) w.Write(Inventory[i]);
            foreach (Room room in Rooms)
            {
                if(room.Kind==RoomKind.Trial && !trial) continue;
                w.Write(room.Seed);
                w.Write(room.Visited); w.Write(room.Sealed); w.Write(room.Clear);
                if(annexes) w.Write(room.Broken);
                if(Night && room.Kind==RoomKind.Shop) w.Write(room.Refreshed);
                w.Write(room.Rocks.Count);
                foreach (var rock in room.Rocks) { w.Write(rock.X); w.Write(rock.Y); }
                w.Write(room.Drops.Count);
                foreach (var drop in room.Drops)
                {
                    w.Write((int)drop.Kind); w.Write(drop.Id); w.Write(drop.Price);
                    w.Write(drop.Pos.X); w.Write(drop.Pos.Y);
                }
            }
            // v1 kept 14 counters before the room data. Extend it only after the last room.
            for(int i=14;i<Inventory.Length;i++)
                if(Inventory[i]>0) { w.Write(i); w.Write(Inventory[i]); }
            w.Flush();
            return stream.ToArray();
        }

        public static Game Restore(byte[] data)
        {
            using var stream=new MemoryStream(data);
            using var r=new BinaryReader(stream);
            int Number(int max, int min=0)
            {
                int value=r.ReadInt32();
                if(value<min || value>max) throw new InvalidDataException("Invalid save value.");
                return value;
            }
            float Scalar(float low, float high)
            {
                float v=r.ReadSingle();
                if(!(v>=low && v<=high)) throw new InvalidDataException("Invalid time or position.");
                return v;
            }
            V Position(Room room)
            {
                var p=new V(Scalar(room.Left,room.Right),Scalar(room.Top,room.Bottom));
                if(room.Notch(p)) throw new InvalidDataException("Position inside a wall.");
                return p;
            }
            int seed=r.ReadInt32();
            var hero=(Hero)Number(Catalog.Heroes.Length-1);
            int floor=Number(Catalog.LastFloor,1), flags=r.ReadInt32();
            int art=(flags>>23)&3, heart=(flags>>25)&3;
            flags &= ~(15<<23);
            int branches=flags & ~(ExpandedMap|MultiCell|Annexes|StarMap|NightMap|EcologyMap|PackMap);
            if(branches<0 || branches>=(1<<(floor-1))) throw new InvalidDataException("Invalid route.");
            var game=new Game(seed,hero,(flags & ExpandedMap)==0,(flags & MultiCell)==0,(flags & Annexes)!=0,(flags & StarMap)!=0,(flags & NightMap)!=0,(flags & EcologyMap)!=0,(flags & PackMap)!=0);
            if(game.Packs!=((flags & PackMap)!=0) || game.Ecology!=((flags & EcologyMap)!=0) || game.Night!=((flags & NightMap)!=0) || game.stars!=((flags & StarMap)!=0)) throw new InvalidDataException("Invalid map flags.");
            for(int f=2;f<=floor;f++) game.NextFloor((branches>>(f-2))&1);
            int index=r.ReadInt32();
            bool trial=index<0;
            if(trial) index=~index;
            if(trial && (index&256)!=0)
            {
                game.Vault();
                index&=~256;
            }
            if(index>=game.Rooms.Count-(trial?0:1)) throw new InvalidDataException("Invalid room index.");
            game.Here=game.Rooms[index];
            game.Player=Position(game.Here);
            game.Hp=Number(100,1); game.MaxHp=Number(100,game.Hp); game.Shield=Number(100);
            game.Coins=Number(10000); game.Bombs=Number(1000); game.Kills=Number(10000);
            if(art+heart>game.Rank) throw new InvalidDataException("Invalid mastery ranks.");
            game.ArtRank=art;
            game.HeartRank=heart;
            game.Active=(Charm)Number(Catalog.Charms.Length-1);
            game.Charge=Number(MaxCharge);
            game.Time=Scalar(0,float.MaxValue); game.Haste=Scalar(float.MinValue,200);
            game.Invincible=Scalar(float.MinValue,200); game.Intro=r.ReadBoolean();
            for(int i=0;i<14;i++) game.Inventory[i]=Number(100);
            foreach(Room room in game.Rooms)
            {
                if(room.Kind==RoomKind.Trial && !trial) continue;
                if(r.ReadInt32()!=room.Seed) throw new InvalidDataException("Map generator mismatch.");
                room.Visited=r.ReadBoolean();
                room.Sealed=r.ReadBoolean();
                if (r.ReadBoolean())
                {
                    foreach(var e in room.Enemies) game.enemies.Return(e);
                    room.Enemies.Clear();
                }
                else if (room.Clear || room.Visited) throw new InvalidDataException("Invalid combat state.");
                if(room.Kind==RoomKind.Trial)
                {
                    if(!room.Visited || !room.Clear) throw new InvalidDataException("Invalid trial.");
                    room.Wave=2;
                }
                if (room.Sealed && ((room.Kind!=RoomKind.Secret && room.Kind!=RoomKind.Observatory && room.Kind!=RoomKind.Eclipse) || room.Visited))
                    throw new InvalidDataException("Invalid sealed room.");
                if(game.annexes) room.Broken=Number((1<<room.Containers.Count)-1);
                if(game.Night && room.Kind==RoomKind.Shop) room.Refreshed=r.ReadBoolean();
                int rocks=Number(32);
                room.Rocks.Clear();
                for(int i=0;i<rocks;i++) room.Rocks.Add(Position(room));
                int drops=Number(100);
                room.Drops.Clear();
                for(int i=0;i<drops;i++)
                {
                    var kind=(Loot)Number((int)(game.Night?Loot.Offer:Loot.Ward));
                    int id=Number(kind==Loot.Relic ? Catalog.Items.Length-1 :
                        kind==Loot.Charm ? Catalog.Charms.Length-1 : kind==Loot.Portal ? 1 : kind==Loot.Gate || kind==Loot.Chest ? 2 : kind==Loot.Offer?5:0);
                    if(kind==Loot.Gate && (room.Kind==RoomKind.Secret?id!=0:
                        room.Kind==RoomKind.Observatory?id!=2:room.Kind!=RoomKind.Vault || id==0))
                        throw new InvalidDataException("Invalid gateway.");
                    int price=Number(5);
                    if(kind==Loot.Offer && (room.Kind!=RoomKind.Bazaar || drops!=2 || id!=room.Seed%3*2+i || price!=0) ||
                       kind==Loot.Chest && (!room.Clear || price!=0 ||
                           (room.Kind==RoomKind.Eclipse?id!=2:room.Kind!=RoomKind.Battle || room.Elite!=id+1)))
                        throw new InvalidDataException("Invalid night reward.");
                    if(kind==Loot.Water && (room.Kind!=RoomKind.Spring || price!=0 || drops!=1) ||
                       kind==Loot.Ward && (room.Kind!=RoomKind.Forge || price!=3 || drops!=1))
                        throw new InvalidDataException("Invalid annex reward.");
                    room.Drops.Add(new Drop(kind,Position(room),price,id));
                }
            }
            if(game.stars)
            {
                var star=game.Rooms.Find(room=>room.Kind==RoomKind.Observatory);
                bool open=game.Rooms.Find(room=>room.Kind==RoomKind.Forge).Visited &&
                          game.Rooms.Find(room=>room.Kind==RoomKind.Spring).Visited;
                if((!open && !star.Sealed) || star.Clear!=star.Visited ||
                    (star.Clear && (star.Drops.FindAll(d=>d.Kind==Loot.Gate).Count!=1 ||
                        (star.Drops.Count!=1 && star.Drops.Count!=3))) ||
                    (!star.Clear && star.Drops.Count!=0))
                    throw new InvalidDataException("Invalid observatory.");
                star.Sealed=!open;
                if(star.Clear) star.Wave=2;
            }
            if(game.Night)
            {
                var eclipse=game.Rooms.Find(r=>r.Kind==RoomKind.Eclipse);
                if(eclipse.Clear!=eclipse.Visited || eclipse.Sealed==game.EclipseReady)
                    throw new InvalidDataException("Invalid moon gate.");
            }
            var vault=game.Rooms.Find(r=>r.Kind==RoomKind.Vault);
            if(vault!=null && (!vault.Visited || !vault.Clear ||
                !game.Rooms.Exists(r=>r.Kind==RoomKind.Secret && r.Visited) ||
                !vault.Drops.Exists(d=>d.Kind==Loot.Gate && d.Id==1) ||
                !vault.Drops.Exists(d=>d.Kind==Loot.Gate && d.Id==2)))
                throw new InvalidDataException("Invalid vault.");
            game.RevealGate();
            int last=13;
            while(stream.Position<stream.Length)
            {
                last=Number(game.Inventory.Length-1,last+1);
                game.Inventory[last]=Number(100,1);
            }
            // Retain missing HP when a designer changes base health or Wick strength.
            int max=game.Stats.Hp+game.HeartRank+game.Bonus(Relic.Wick);
            game.Hp=Math.Max(1,max-(game.MaxHp-game.Hp));
            game.MaxHp=max;
            if(!game.Here.Visited || !game.Here.Clear || game.Blocked(game.Player,7) ||
               stream.Position!=stream.Length)
                throw new InvalidDataException("Invalid checkpoint.");
            game.Events=Cue.None;
            game.MessageTime=0;
            game.portalDelay=.6f;
            game.State=Phase.Paused;
            return game;
        }
    }
}
