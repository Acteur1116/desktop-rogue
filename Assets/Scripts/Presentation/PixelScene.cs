using System;
using System.Linq;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        public bool Calm;
        public void Help()
        {
            Box(0,0,Width,Height,Ink,250);
            Box(25,43,430,1,Gold,160);
            for(int i=0;i<7;i++)
            {
                int y=65+i*29;
                Box(25,y-12,430,24,i%2==0?0x202b40:0x192336);
                Box(25,y-12,3,24,i<3?Mint:Gold);
                Sprite(Gem,44,y,i<3?Mint:Gold,0x75533c,0);
            }
            Box(25,259,430,1,Gold,160);
        }

        public void Options(int row)
        {
            Box(0,0,Width,Height,Ink,248);
            for(int i=0;i<15;i++)
            {
                int x=25+i/8*220,y=62+i%8*24;
                Box(x,y-10,210,20,i==row?0x36465f:0x192338);
                Box(x,y-10,3,20,i==row?Gold:0x476078);
            }
        }

        public void Draw(Game game,bool journal=false,int cursor=-1)
        {
            if (cached != game.Here) BuildArena(game);
            pixels = Frame;
            Array.Copy(arena, Frame, Frame.Length);
            if(game.Book>=0)
            {
                Box(0,0,Width,Height,Ink,240);
                for(int i=0;i<Game.Rows;i++)
                {
                    var item=Game.Entry(game.Book,i,out _);
                    if(item==null) break;
                    int y=53+i*22;
                    Box(17,y-10,446,20,i%2==0?0x202b40:0x192236);
                    Box(17,y-10,3,20,item.Tint);
                    Sprite(Gem,76,y,item.Color,0x593850,0);
                }
                Box(17,267,446,1,Gold,150);
                return;
            }
            if (game.State == Phase.Select)
            {
                if(cursor>=0)
                {
                    Box(0,0,Width,Height,Ink,240);
                    for(int i=0;i<SaveStore.SlotCount;i++)
                    {
                        int y=82+i*65;
                        int tint=i==cursor?Gold:0x648098;
                        Box(34,y-28,412,56,tint,i==cursor?255:100);
                        Box(36,y-26,408,52,i==cursor?0x25334b:0x192236);
                        Box(36,y-26,4,52,tint);
                        Glow(61,y,19,tint);
                        Sprite(Gem,61,y,tint,0x73566b,0);
                    }
                    Box(34,258,412,1,Gold,130);
                }
                else if(journal)
                {
                    Box(0,0,480,300,Ink,231);
                    for(int i=0;i<Progress.Gifts.Length;i++)
                    {
                        int y=84+32*i;
                        var tint=Catalog.Items[(int)Progress.Gifts[i]].Color;
                        Box(34,y-14,412,28,0x1d2538);
                        Box(34,y-14,3,28,tint);
                        Sprite(Gem,57,y,tint,0x6b4766,0);
                    }
                    Box(0,271,480,1,Gold,140);
                }
                else Selection(game);
                return;
            }
            Doors(game.Here);
            TerrainArt(game);
            for(int x=100;x<=380;x+=280)
                for(int y=53;y<=265;y+=212)
                {
                    int bob = (int)(2*Math.Sin(x+y+game.Time*10));
                    LampLight(x,y,22,Gold);
                    Oval(x,y-3,5,6,0xf2692f);
                    Box(x-2,y-11+bob,4,9,0xffbe44);
                    Box(x-3,y-5,6,6,Gold);
                    Box(x-1,y-6+bob,2,7,0xffffd9);
                }
            for (int i = 0; i < 26; i++)
            {
                int x = 42+(i*173)%390, y = 258-(int)((game.Time*8+i*53)%177);
                Box(x,y,1+i%2,1,Gold,120+(int)(100*Math.Sin(i+game.Time*2)));
            }
            foreach (var rock in game.Here.Rocks)
            {
                int x = (int)rock.X, y = (int)rock.Y;
                Oval(x,y+6,13,5,Ink,180);
                Block(x-9,y-9,17,16,stone);
                Block(x-4,y-12,11,9,stone);
                Block(x+2,y-3,9,12,stone);
                Box(x-6,y-9,6,3,moss);
                Box(x-5,y-9,2,2,accent);
            }
            foreach (var drop in game.Here.Drops) DrawDrop(drop,game.Time);
            foreach (var enemy in game.Here.Enemies)
            {
                DrawEnemy(enemy,game);
                int x=(int)enemy.Pos.X,y=(int)enemy.Pos.Y;
                if(enemy.Poison>0) Oval(x-5,y-enemy.Radius-5,2,2,0x95ff71);
                if(enemy.Burn>0) Oval(x+5,y-enemy.Radius-5,2,3,0xff8e35);
                if(enemy.Frozen>0 || enemy.Chill>0)
                    Ring(x,y,enemy.Radius+2,enemy.Frozen>0?0xdbffff:0x58a5fd);
            }
            foreach(var beam in game.Beams)
            {
                var d=beam.To-beam.From;
                int n=(int)d.Length;
                var unit=d.Unit;
                for(int i=0;i<=n;i++)
                {
                    var v=beam.From+unit*i;
                    Box((int)v.X-2,(int)v.Y-2,5,5,beam.Color,60);
                    Box((int)v.X,(int)v.Y,1,1,0xfffce2);
                }
            }
            if(game.Count(Relic.Sprite)>0)
            {
                int x=(int)game.Bird.X, y=(int)game.Bird.Y;
                Oval(x,y,4,4,0x62c7ff);
                Box(x-6,y-3,3,3,0xadeaff);
                Box(x+2,y-1,2,2,Ink);
                Box(x+4,y,2,2,Gold);
            }
            if(game.Count(Relic.Orbit)>0)
            {
                int x=(int)game.Orb.X,y=(int)game.Orb.Y;
                Glow(x,y,11,0xbd85ff);
                Sprite(Gem,x,y,0xe5bfff,0x6b4766,0);
            }
            DrawPlayer(game);
            foreach (var s in game.Shots)
            {
                int x = (int)s.Pos.X, y = (int)s.Pos.Y;
                int color = s.Hostile ? Red : s.Secondary ? 0xcba7ff : game.Stats.Color;
                for(int k=2;k<=4;k++)
                    Box(x-(int)(s.Speed.X*.014*k)-1,y-(int)(s.Speed.Y*.014*k)-1,3,3,color,160-30*k);
                Oval(x-(int)(s.Speed.X*.02),y-(int)(s.Speed.Y*.02),3,3,color,120);
                Oval(x,y,5,5,Ink);
                Oval(x,y,4,4,color);
                if(s.Hostile) Box(x-2,y-2,3,3,0xffffff);
                else { Box(x-2,y,5,1,0xffffff); Box(x,y-2,1,5,0xffffff); }
            }
            if (game.Blast > 0)
            {
                int r = (int)(84*(1-game.Blast/.27f));
                Ring((int)game.BlastOrigin.X, (int)game.BlastOrigin.Y, r, Gold);
                if(r>8) Ring((int)game.BlastOrigin.X,(int)game.BlastOrigin.Y,r-7,0xf57c54);
                for(int k=0;k<16;k++)
                {
                    V p=game.BlastOrigin+new V(r,0).Turn(k*.3927f);
                    Box((int)p.X-1,(int)p.Y-1,3,3,0xffefc7);
                }
            }
            foreach (var p in game.Sparks) Box((int)p.Pos.X,(int)p.Pos.Y,2,2,p.Color);
            Hud(game);
            if (game.State != Phase.Playing) Box(0,0,480,300,Ink,224);
            if (game.State == Phase.Atlas) Atlas(game);
            else if(game.State==Phase.Won || game.State==Phase.Lost || game.State==Phase.Paused)
            {
                int hue=game.State==Phase.Lost?Red:game.State==Phase.Won?Gold:Mint;
                Glow(240,73,38,hue);
                for(int i=0;i<16;i++)
                {
                    V point=new V(i%2==0?24:29,0).Turn(i*.3927f);
                    Box(239+(int)point.X,72+(int)point.Y,3,3,hue,160);
                }
                Portrait(game.Character,240,73,1,game.Aim);
                Box(82,197,316,1,hue,100);
            }
        }

        static bool Visible(Room r)
        {
            if(r.Sealed) return false;
            if(r.Visited) return true;
            foreach(var n in r.Exits) if(n!=null && n.Visited) return true;
            return false;
        }

        void Selection(Game game)
        {
            Box(0,0,480,300,Ink,185);
            for (int x=18;x<463;x+=4)
                Box(x,68,2,1,Gold,115);
            for (int i=0; i<Catalog.Heroes.Length; i++)
            {
                int x=45+i*78;
                var hero = Catalog.Heroes[i];
                bool active = i == (int)game.Character;
                Box(x-37,82,74,132,Ink);
                Box(x-36,83,72,130,hero.Color,active ? 250 : 70);
                Box(x-35,85,70,126,0x171d2c);
                Box(x-35,85,70,126,hero.Color,active ? 37 : 5);
                for(int j=0;j<16;j++)
                {
                    V spoke=new V(29+j%2*4,0).Turn(j*.3927f);
                    Box(x+(int)spoke.X-1,122+(int)spoke.Y,3,2,hero.Color,active?195:70);
                }
                Box(x-31,172,62,1,hero.Color,active?170:60);
                Glow(x,124,33,hero.Color);
                Oval(x,145,22,4,Ink,175);
                Portrait((Hero)i,x,123,2,new V());
                if (active) Sprite(Gem,x,82,Gold,0x91552d,0);
            }
            Box(0,272,Width,28,Ink);
            Box(0,271,Width,1,Catalog.Heroes[(int)game.Character].Color,144);
        }

        void Atlas(Game game)
        {
            Box(19,55,199,169,0x151c29);
            for(int x=0;x<5;x++)
            for(int y=0;y<5;y++) Box(117+(x-2)*37,139+(y-2)*31,3,3,0x374356);
            foreach(var room in game.Rooms)
            {
                if(!Visible(room)) continue;
                int x=118+room.X*37,y=140+room.Y*31;
                for(int i=0;i<4;i++)
                {
                    var next=room.Exits[i];
                    if(next == null || next.Sealed || !room.Visited) continue;
                    var dir=Room.Directions[i];
                    Box(x+(int)dir.X*18-5,y+(int)dir.Y*15-6,11,12,0x536380);
                }
                int color=RoomColor(room);
                if(game.Here==room) Box(x-16,y-12,32,24,Gold);
                Box(x-14,y-10,28,20,color);
                Box(x-12,y-8,24,16,Ink);
                if(room.Visited) Box(x-12,y-8,24,16,color,70);
            }
            Box(228,55,1,169,Gold,96);
        }

        void TerrainArt(Game game)
        {
            var t = game.Area.Ground;
            foreach (V p in game.Here.Patches)
            {
                int x=(int)p.X,y=(int)p.Y;
                bool slow=Room.Slows(t), flashing=!slow && game.Pulse>=1.8f && !game.Here.Clear;
                bool active=flashing && game.Pulse>=2.4f;
                int color=active ? Red : flashing ? Gold : accent;
                Oval(x,y,22,22,color,game.Here.Clear ? 14 : active ? 180 : 56);
                if (game.Here.Clear) continue;
                if (slow)
                {
                    for (int i=-1; i<=1; i++)
                        Box(x-9+(int)(4*Math.Sin(game.Time*4+i)),y+i*8,16,2,color,155);
                }
                else
                {
                    Ring(x,y,Room.PatchRadius,color);
                    if (flashing) Ring(x,y,10,color);
                    for (int i=-1; i<=1; i++)
                    {
                        int h=active ? 12 : 5;
                        Box(x+i*8-2,y+4-h,5,h,color);
                        Box(x+i*8-1,y+1-h,3,4,0xffdfae);
                    }
                }
            }
            if(game.Here.Kind==RoomKind.Battle || game.Here.Kind==RoomKind.Trial)
            {
                foreach(var rock in game.Here.Rocks)
                {
                    int x=(int)rock.X,y=(int)rock.Y;
                    if (t==Terrain.Crystal)
                    {
                        for(int j=0;j<10;j++) Box(x-4+j/2,y-11-j,9-j,1,accent);
                        Box(x-1,y-18,2,8,0xffffff,185);
                    }
                    if (t==Terrain.Seal)
                        Block(x-10,y-17,20,24,stone);
                }
            }
        }

        void Hud(Game game)
        {
            Box(0,0,480,33,Ink);
            Box(0,32,480,1,game.Area.Accent,144);
            Box(126,4,49,25,0x1d2638);
            Box(126,4,2,25,Catalog.Charms[(int)game.Active].Color);
            for(int i=0;i<Catalog.LastFloor;i++)
                Box(213+i*13,26,10,2,i<game.Floor?game.Area.Accent:0x38405b);
            Box(419,0,1,32,game.Area.Accent,90);
            if(game.MaxHp>10) Sprite(Heart,16,11,Red,0x95243e,0);
            else for (int i = 0; i < game.MaxHp; i++)
                Sprite(Heart,16+11*i,11,i < game.Hp ? Red : 0x434456,0x95243e,0);
            Coin(16,24);
            Bomb(54,24);
            int at = 0;
            for (int j = 0; j < game.Inventory.Length; j++)
                if (game.Inventory[j] > 0 && at<16)
                {
                    Sprite(Gem,336+at%8*10,10+at/8*13,Catalog.Items[j].Color,0x6b4766,0);
                    at++;
                }
            for (int j=0; j<Game.MaxCharge; j++)
                Box(138+j*10,23,8,3,j<game.Charge ? Catalog.Charms[(int)game.Active].Color : 0x474554);
            foreach (var room in game.Rooms)
            {
                if (!Visible(room)) continue;
                int x = 448+room.X*10, y = 16+room.Y*6;
                for (int i = 0; i < 4; i++)
                {
                    if (room.Exits[i] == null || room.Exits[i].Sealed || !room.Visited) continue;
                    Box(x+(int)Room.Directions[i].X*5-1,y+(int)Room.Directions[i].Y*3-1,3,2,0x626480);
                }
                Box(x-4,y-2,8,5,room == game.Here ? 0xffffff : RoomColor(room),room.Visited ? 255 : 146);
                if (!room.Visited) Box(x-3,y-1,6,3,Ink);
                if (room == game.Here) Box(x-2,y-1,4,3,0x28636b);
            }
            if (game.Intro)
            {
                for (int side = -1; side < 2; side+=2)
                {
                    Box(240+side*104-18,103,36,1,Gold,172);
                    Sprite(Gem,240+side*87,103,Gold,0xd37730,0);
                }
            }
            Box(0,282,480,18,Ink);
            if (game.Here.Kind == RoomKind.Boss && !game.Here.Clear)
            {
                var boss = game.Here.Enemies[0];
                Box(154,288,236,6,0x442337);
                Box(154,288,236*boss.Hp/boss.MaxHp,6,boss.Ascended?accent:Red);
                Box(271,286,2,10,Gold);
                for(int j=1;j<10;j++) Box(154+j*236/10,288,1,6,Ink,115);
            }
        }
    }
}
