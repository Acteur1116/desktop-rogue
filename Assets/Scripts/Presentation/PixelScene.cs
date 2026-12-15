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
                GemAt(44,y,i<3?Mint:Gold);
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

        public void Draw(Game game,bool journal=false,int cursor=-1,int bagPage=0)
        {
            if (cached != game.Here) BuildArena(game);
            Follow(game);
            if(game.StudyRow>=0)
            {
                offsetX=offsetY=0;
                Box(0,0,Width,Height,Ink);
                for(int i=0;i<2;i++)
                {
                    int x=16+228*i;
                    Box(x,42,220,43,i==game.StudyRow?0x39425b:0x202b40);
                    Box(x,42,220,2,i==game.StudyRow?Gold:0x455168);
                    GemAt(x+15,56,i==0?game.Stats.Color:0xff978b);
                }
                for(int i=0;i<Game.Links.Length;i++)
                {
                    int y=121+i*26;
                    var link=Game.Links[i];
                    Box(16,y-12,448,24,game.Linked(i)?0x193c40:i%2==0?0x202b40:0x182337);
                    Box(16,y-12,3,24,Catalog.Heroes[i].Color);
                    Icon((int)link.a,false,93,y,2);
                    Icon((int)link.b,false,166,y,2);
                }
                return;
            }
            if(game.Book>=0 || game.State==Phase.Select) offsetX=offsetY=0;
            if(game.Book>=0)
            {
                Box(0,0,Width,Height,Ink,240);
                if(game.Book==Game.RecipePage)
                {
                    for(int i=0;i<Game.Recipes.Length;i++)
                    {
                        var r=Game.Recipes[i];
                        int y=59+i*37;
                        bool on=game.State!=Phase.Select && game.Ingredients(i)==3;
                        Box(17,y-16,446,33,on?0x193c40:i%2==0?0x202b40:0x182337);
                        Box(17,y-16,3,33,on?Mint:Gold);
                        for(int j=0;j<3;j++)
                        {
                            int id=(int)(j==0?r.first:j==1?r.second:r.third);
                            int x=93+j*55;
                            Icon(id,false,x,y-5,2);
                            if(game.State!=Phase.Select && game.Inventory[id]>0) Box(x-7,y+14,14,1,Mint);
                        }
                    }
                    return;
                }
                for(int i=0;i<Game.Rows;i++)
                {
                    var item=Game.Entry(game.Book,i,out bool charm);
                    if(item==null) break;
                    int y=53+i*22;
                    Box(17,y-10,446,20,i%2==0?0x202b40:0x192236);
                    Box(17,y-10,3,20,item.Tint);
                    Icon(item.Id,charm,76,y,2);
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
                        GemAt(61,y,tint);
                    }
                    Box(34,258,412,1,Gold,130);
                }
                else if(journal)
                {
                    Box(0,0,480,300,Ink,231);
                    for(int i=0;i<Progress.Gifts.Length;i++)
                    {
                        int y=81+22*i;
                        var tint=Catalog.Items[(int)Progress.Gifts[i]].Color;
                        Box(34,y-10,412,20,0x1d2538);
                        Box(34,y-10,3,20,tint);
                        Icon((int)Progress.Gifts[i],false,57,y,2);
                    }
                    Box(0,271,480,1,Gold,140);
                }
                else Selection(game);
                return;
            }
            Doors(game.Here);
            TerrainArt(game);
            if(game.Here.Clockwork) CircuitArt(game);
            Motes(game);
            Furniture(game.Here,game.Time);
            if(game.Here.Kind==RoomKind.Shop) ShopRug();
            NightDecor(game);
            if(game.Here.Kind==RoomKind.Boss && game.Location==Region.Grotto)
                for(int i=1;i<game.Seals.Count;i++) Thread(game.Seals[0],game.Seals[i],0xdfb2ff);
            foreach(var p in game.Seals)
            {
                int x=(int)p.X,y=(int)p.Y;
                int hue=game.SealDelay<.3f?Red:Gold;
                Oval(x,y,Game.SealRadius,Game.SealRadius,0x5b1836,158);
                Ring(x,y,Game.SealRadius,hue);
                int radius=1+(int)(13*game.SealDelay/Game.SealWarning);
                Ring(x,y,radius,hue);
                BeastMark(game,x,y,hue);
            }
            int lamp=game.Here.HalfW*2/3;
            for(int x=240-lamp;x<=240+lamp;x+=2*lamp)
                for(int y=game.Here.Top-16;y<=game.Here.Bottom-2;y+=2*game.Here.HalfH+14)
                {
                    var point=new V(x,y);
                    if(game.Here.Notch(point) || !game.Here.ClearOfDoors(point,34)) continue;
                    Glow(x,y,23+(int)(2*Math.Sin(x+y+game.Time*6)),Gold);
                    Stamp(Art.lamp,x,y,24,24);
                }
            for (int i = 0; i < 26; i++)
            {
                int x=game.Here.Left+8+(i*173)%(2*game.Here.HalfW-16);
                int y=game.Here.Bottom-8-(int)((game.Time*8+i*53)%(2*game.Here.HalfH-16));
                if(game.Here.Notch(new V(x,y))) continue;
                Box(x,y,1+i%2,1,Gold,120+(int)(100*Math.Sin(i+game.Time*2)));
            }
            foreach (var rock in game.Here.Rocks)
            {
                int x = (int)rock.X, y = (int)rock.Y;
                Boulder(x,y);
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
            foreach(var pulse in game.Ripples)
            {
                int x=(int)pulse.point.X, y=(int)pulse.point.Y;
                float t=(game.Time-pulse.start)*4;
                int r=6+(int)((pulse.color==0xff9643?42:18)*t);
                if(!Calm && t<.8f) Ring(x,y,r,pulse.color);
                for(int i=0;i<8;i++)
                {
                    var v=new V(r+3,0).Turn(i*.7854f+t*.45f);
                    Box(x+(int)v.X-1,y+(int)v.Y-1,2,2,pulse.color,(int)(230*(1-t)));
                }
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
                Icon((int)Relic.Sprite,false,x,y);
            }
            if(game.Count(Relic.Orbit)>0)
            {
                int x=(int)game.Orb.X,y=(int)game.Orb.Y;
                Glow(x,y,11,0xbd85ff);
                GemAt(x,y,0xe5bfff);
            }
            ContactArt(game);
            DrawPlayer(game);
            foreach (var s in game.Shots)
            {
                // The muzzle flash already covers the first few pixels of a friendly shot.
                if(!s.Hostile && (s.Pos-game.Player).Squared<9*9) continue;
                int x = (int)s.Pos.X, y = (int)s.Pos.Y;
                int color = s.Hostile ? Red : s.Icy ? 0x65eaff : s.Secondary ? 0xcba7ff : game.Stats.Color;
                var shot=At(s.Pos.X,s.Pos.Y);
                for(int k=2;k<=4;k++)
                    shot.D(-s.Speed.X*.014f*k,-s.Speed.Y*.014f*k,4.7f-k*.57f,4.7f-k*.57f,color,0,Line,165-30*k);
                Glow(x,y,9,color);
                Stamp(s.Hostile?Art.hostile:Art.friendly,s.Pos.X,s.Pos.Y,14,14,tint:s.Hostile?-1:color);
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
            EdgeHints(game);
            offsetX=offsetY=0;
            Hud(game);
            if (game.State != Phase.Playing) Box(0,0,480,300,Ink,224);
            if (game.State == Phase.Atlas) { Ledger(game,bagPage); Atlas(game); }
            else if(game.State==Phase.Won || game.State==Phase.Lost || game.State==Phase.Paused)
            {
                int hue=game.State==Phase.Lost?Red:game.State==Phase.Won?Gold:Mint;
                Outcome(game,hue);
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
            Box(0,0,480,300,Ink,207);
            for(int i=0;i<Catalog.Heroes.Length;i++)
            {
                int x=45+i*78;
                bool active=i==(int)game.Character;
                int c=Coat[i],edge=active?Gold:Mix(c,Line,76);
                var a=At(x,active?77:82);
                int height=active?137:132;
                a.Round(-37,2,74,height+2,15,Line,1.4f);
                a.Round(-36,0,72,height,14,edge,1.4f);
                a.Round(-34,2,68,height-4,13,Mix(c,Line,212),1.1f);
                a.Round(-32,4,64,69,13,Mix(c,Milk,active?163:105),1.2f);
                a.D(0,39,29,29,Paper,0,Line,100);
                a.D(0,65,24,4,Hair[i],0,Line,89);
                for(int s=-1;s<=1;s+=2)
                {
                    a.Star(s*24,19,4,Paper);
                    a.Star(s*27,47,2.7f,Paper);
                }
                At(x,172).M(-27,0).Q(0,2,27,0).S(edge,.6f);
                Portrait((Hero)i,x,active?119:124,2,new V());
                if(active) GemAt(x,76,Gold);
            }
            Box(0,272,Width,28,Ink);
            Box(0,271,Width,1,Catalog.Heroes[(int)game.Character].Color,144);
        }

        // Draw off-camera targets at the edge of the playfield, never on top of the HUD.
        void EdgeHints(Game game)
        {
            if(game.Here.PanX==0 && game.Here.PanY==0) return;
            void Point(V pos,int color)
            {
                int x=(int)pos.X+offsetX,y=(int)pos.Y+offsetY;
                if(x>=7 && x<473 && y>=39 && y<276) return;
                int u=Math.Max(9,Math.Min(471,x))-offsetX;
                int v=Math.Max(42,Math.Min(273,y))-offsetY;
                int dx=x<7?-1:x>=473?1:0,dy=dx!=0?0:y<39?-1:1;
                Oval(u,v,7,7,Ink,215);
                for(int i=-3;i<=3;i++)
                {
                    int k=2-Math.Abs(i);
                    Box(u+dx*k+dy*i-1,v+dy*k+dx*i-1,3,3,color);
                }
            }
            if(!game.Here.Clear)
            {
                foreach(var e in game.Here.Enemies) Point(e.Pos,Red);
                return;
            }
            for(int d=0;d<4;d++)
            {
                var room=game.Here.Exits[d];
                if(room!=null && !room.Sealed) Point(game.Here.Door(d),RoomColor(room));
            }
            foreach(var item in game.Here.Drops) Point(item.Pos,Gold);
        }

        static (int,int) MapSize(RoomShape shape) => shape switch {
            RoomShape.Nook=>(5,5), RoomShape.Gallery=>(9,5), RoomShape.Shaft=>(5,8),
            RoomShape.Hall=>(9,8), _=>(7,6)
        };

        void Atlas(Game game)
        {
            Box(17,54,204,173,0x151c29);
            for(int i=-4;i<=4;i++)
            for(int j=-4;j<=4;j++) Box(117+i*22,139+j*19,2,2,0x374356);
            foreach(var room in game.Rooms)
            {
                if(!room.Visited || room.Sealed) continue;
                int x=118+room.X*22,y=140+room.Y*19;
                for(int i=0;i<4;i++)
                {
                    var n=room.Exits[i];
                    if(n==null || n.Sealed) continue;
                    Box(Math.Min(x,118+n.X*22)-1,Math.Min(y,140+n.Y*19)-1,
                        n.X==room.X?3:23,n.Y==room.Y?3:20,0x7588a1);
                }
            }
            foreach(var room in game.Rooms)
            {
                if(!Visible(room)) continue;
                int x=118+room.X*22,y=140+room.Y*19;
                var (w,h)=MapSize(room.Shape);
                int color=game.Here==room?Gold:RoomColor(room);
                if(room.Cells>1)
                {
                    // Paint all connected cells in two passes to remove interior borders.
                    for(int pass=0;pass<2;pass++)
                    for(int j=0;j<room.Cells;j++)
                    {
                        var (u,v)=room.Cell(j);
                        bool left=room.Occupies(u-1,v),up=room.Occupies(u,v-1);
                        int l=118+u*22-(left?11:9-pass),t=140+v*19-(up?9:8-pass);
                        int right=118+u*22+(room.Occupies(u+1,v)?11:10-pass);
                        int bottom=140+v*19+(room.Occupies(u,v+1)?10:9-pass);
                        Box(l,t,right-l,bottom-t,pass==0?color:Ink);
                        if(pass==1 && room.Visited) Box(l,t,right-l,bottom-t,color,game.Here==room?108:70);
                    }
                    continue;
                }
                if(room.Clockwork)
                {
                    Box(x-9,y-3,19,7,color);
                    Box(x-3,y-8,7,17,color);
                    if(room.Shape==RoomShape.Tee) Box(x-9,y-8,19,7,color);
                    Box(x-8,y-2,17,5,Ink);
                    Box(x-2,y-7,5,15,Ink);
                    if(room.Shape==RoomShape.Tee) Box(x-8,y-7,17,7,Ink);
                    continue;
                }
                if(game.Here==room) Box(x-w-1,y-h-1,w*2+3,h*2+3,Gold);
                Box(x-w,y-h,w*2+1,h*2+1,color);
                Box(x-w+1,y-h+1,w*2-1,h*2-1,Ink);
                if(room.Visited) Box(x-w+1,y-h+1,w*2-1,h*2-1,color,70);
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
                if(slow)
                {
                    Oval(x,y+1,20,18,Ink,90);
                    for(int i=-2;i<=2;i++)
                    {
                        int u=x+(int)(4*Math.Sin(game.Time*3+i*2));
                        int v=y+i*6,half=12-Math.Abs(i)*3;
                        var wave=At(u,v);
                        wave.M(-half,0).Q(-half*.5f,-3,0,0).Q(half*.5f,3,half,0).S(color,1.2f);
                        wave.D(-half*.5f,-1.4f,1.6f,.52f,Milk);
                    }
                }
                else
                {
                    Ring(x,y,Room.PatchRadius,color);
                    if(flashing) Ring(x,y,10,color);
                    for(int i=0;i<8;i++)
                    {
                        var point=new V(18,0).Turn(i*.785398f);
                        Inlay(x+(int)point.X,y+(int)point.Y,1,color,180);
                    }
                    if(t==Terrain.Shadow)
                    {
                        Oval(x,y,11,6,Ink);
                        Oval(x,y,9,4,color);
                        Oval(x,y,3,5,Ink);
                        Box(x-2,y-2,2,2,0xfff6ed);
                    }
                    else if(t==Terrain.Light)
                    {
                        Inlay(x,y,9,Ink,210);
                        Inlay(x,y,7,color,255);
                        Box(x-1,y-9,2,19,0xfff6ed);
                        Box(x-5,y,11,1,0xfff6ed);
                    }
                    else
                    {
                        for(int i=-1;i<=1;i++)
                        {
                            int u=x+i*8,h=(active?13:7)-2*Math.Abs(i);
                            float tip=t==Terrain.Heat?(float)Math.Sin(game.Time*6+i)*2:0;
                            var spike=At(u,y+4);
                            spike.M(-3,0).Q(-3,-4,tip,-h).Q(3,-3,3,0).F(color,1.1f);
                            spike.M(-1,0).L(tip,-h+2).L(1,0).F(Milk,0);
                        }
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

        uint[] hudBase;
        int hudTint;
        void Hud(Game game)
        {
            int tint=Catalog.Charms[(int)game.Active].Color;
            int atRow=(Height-33)*Scale*RasterWidth;
            if(hudBase==null || hudTint!=tint)
            {
                hudBase??=new uint[33*Scale*RasterWidth];
                hudTint=tint;
                var bar=At(0,0);
                Box(0,0,480,33,Ink);
                bar.Round(3,2,119,28,9,0x35263e,.7f,0x654258);
                bar.Round(126,3,49,26,8,0x392941,1,tint);
                bar.Round(419,2,59,28,8,0x35263e,.7f,0x654258);
                bar.M(0,32).L(480,32).S(0xba8562,.85f);
                Array.Copy(Frame,atRow,hudBase,0,hudBase.Length);
            }
            else Array.Copy(hudBase,0,Frame,atRow,hudBase.Length);
            for(int i=0;i<Catalog.LastFloor;i++)
                At(0,0).Round(213+i*13,26,10,2,1,i<game.Floor?game.Area.Accent:0x58465c,0);
            if(game.MaxHp>10) HeartAt(16,11,Red);
            else for (int i = 0; i < game.MaxHp; i++)
                HeartAt(16+11*i,11,i < game.Hp ? Red : 0x434456);
            Coin(16,24);
            Bomb(54,24);
            int at = 0;
            for (int j = 0; j < game.Inventory.Length; j++)
                if (game.Inventory[j] > 0 && at<16)
                {
                    Icon(j,false,336+at%8*10,10+at/8*13);
                    at++;
                }
            for (int j=0; j<Game.MaxCharge; j++)
                At(138+j*10,23).Round(0,0,8,3,1.5f,j<game.Charge?tint:0x57455f,0);
            foreach (var room in game.Rooms)
            {
                if (!Visible(room)) continue;
                int x=449+room.X*6, y=16+room.Y*3;
                int width=room.Shape==RoomShape.Shaft?3:5;
                if(room.Visited && room.Exits[1]!=null && !room.Exits[1].Sealed) Box(x+2,y,2,1,0x8191ac);
                if(room.Visited && room.Exits[2]!=null && !room.Exits[2].Sealed) Box(x,y+1,1,2,0x8191ac);
                for(int j=0;j<room.Cells;j++)
                {
                    var (u,v)=room.Cell(j);
                    int px=449+u*6,py=16+v*3;
                    int hue=room==game.Here?Gold:RoomColor(room),a=room.Visited?255:122;
                    Box(px-width/2,py-1,width,2,hue,a);
                    if(room.Occupies(u+1,v)) Box(px+2,py-1,3,2,hue,a);
                    if(room.Occupies(u,v+1)) Box(px-width/2,py+1,width,1,hue,a);
                }
            }
            Box(447+game.Here.X*6,15+game.Here.Y*3,5,3,Gold);
            Box(448+game.Here.X*6,16+game.Here.Y*3,3,1,Ink);
            if (game.Intro)
            {
                for (int side = -1; side < 2; side+=2)
                {
                    Box(240+side*104-18,103,36,1,Gold,172);
                    GemAt(240+side*87,103,Gold);
                }
            }
            Box(0,282,480,18,Ink);
            if (game.Here.Guardian && !game.Here.Clear)
            {
                var boss = game.Here.Enemies[0];
                var gauge=At(154,288);
                gauge.Round(0,0,236,6,3,0x442337,.65f,0x96706e);
                float hp=236f*boss.Hp/boss.MaxHp;
                if(hp>0) gauge.Round(0,0,hp,6,Math.Min(3,hp/2),boss.Ascended?accent:Red,0);
                Box(271,286,2,10,Gold);
                for(int j=1;j<10;j++) Box(154+j*236/10,288,1,6,Ink,115);
            }
        }
    }
}
