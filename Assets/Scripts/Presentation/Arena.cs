using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        Room cached;
        int accent, moss, stone, tile;

        void Block(int x, int y, int w, int h, int color)
        {
            Box(x, y, w, h, Ink);
            Box(x+1, y+1, w-2, h-3, color);
            Box(x+2, y+1, w-4, 1, 0xd4f3ff, 44);
            Box(x+1, y+h-4, w-2, 2, Ink, 92);
            Box(x+w-3, y+2, 2, h-5, Ink, 62);
            Box(x+2, y+2, 2, 1, 0xffffff, 28);
        }

        static int MutedStone(int color)
        {
            int r=color>>16,g=color>>8 & 255,b=color & 255;
            int grey=(r+2*g+b)/4;
            return ((6*r+grey)/7<<16) | ((6*g+grey)/7<<8) | (6*b+grey)/7;
        }

        void BuildArena(Game game)
        {
            cached=game.Here;
            var rng=new Random(cached.Seed);
            tile=MutedStone(game.Area.Tile);
            stone=MutedStone(game.Area.Stone);
            moss=game.Area.Moss;
            accent=game.Area.Accent;
            CacheTerrain(cached);
            int l=cached.Left,t=cached.Top,r=cached.Right,b=cached.Bottom;
            int w=r-l,h=b-t,lamp=cached.HalfW*2/3;
            var region=game.Location;
            Box(-offsetX,-offsetY,pitch,rows,0x090b18);
            // A second, unlit ring keeps small rooms framed against the void.
            for(int y=-offsetY;y<rows-offsetY;y+=13)
            for(int x=-offsetX-(y&1)*12;x<pitch-offsetX;x+=24)
                Box(x,y,22,12,stone,rng.Next(14,40));

            Paving(rng,l,t,r,b);
            if(cached.Kind!=RoomKind.Battle) Compass(240,168);
            for(int i=0;i<30;i++)
            {
                int a=149-5*i;
                Box(l+i,t+i,w-i*2,1,Ink,a);
                Box(l+i,b-1-i,w-i*2,1,Ink,a*2/3);
                Box(l+i,t+i,1,h-i*2,Ink,a);
                Box(r-i-1,t+i,1,h-i*2,Ink,a);
            }
            Box(l-26,t-35,w+52,35,Ink);
            for(int j=0;j<3;j++)
            for(int x=l-24-(j&1)*12;x<r+24;x+=24)
            {
                int start=Math.Max(l-25,x),end=Math.Min(r+26,x+24);
                Block(start,t-31+j*10,end-start,11,stone);
                Box(start,t-30+j*10,end-start-1,9,Ink,rng.Next(15,90));
            }
            for(int x=l-24;x<r+16;x+=25)
            {
                int span=Math.Min(25,r+26-x);
                Block(x,t-36,span,9,stone);
                Block(x,b,span,15,stone);
            }
            Box(l,t-3,w,2,Ink);
            Box(l,b,w,2,0x99abc5,115);
            for(int y=t-30;y<b;y+=18)
            {
                Block(l-26,y,26,19,stone);
                Block(r,y,26,19,stone);
            }
            foreach(int x in new[]{l-26,r})
            {
                Box(x+6,t-23,13,h+23,Ink,180);
                Box(x+8,t-23,1,h+23,accent,90);
                Box(x+16,t-23,1,h+23,accent,90);
                for(int y=t-10;y<b;y+=18)
                {
                    Inlay(x+12,y,4,stone,255);
                    Inlay(x+12,y,2,accent,125);
                }
                for(int y=t+16;y<b;y+=68)
                {
                    if(Math.Abs(y-168)<32) continue;
                    Block(x-1,y,28,15,stone);
                    Block(x+3,y-3,20,8,stone);
                }
            }
            foreach(int x in new[]{l-13,240-lamp,240+lamp,r+13})
            {
                Block(x-9,t-29,18,27,stone);
                Block(x-12,t-34,24,8,stone);
                Block(x-12,t-8,24,9,stone);
                Box(x-5,t-25,2,16,Ink,134);
                Box(x+3,t-25,2,16,Ink,134);
                Box(x-9,t-6,18,1,Gold,104);
            }

            for(int x=l-18;x<r+16;x+=rng.Next(2,9))
            {
                if(Math.Abs(x-240)<29 || Math.Abs(Math.Abs(x-240)-lamp)<13) continue;
                int length=rng.Next(2,10);
                for(int j=0;j<length;j++)
                {
                    int y=t-36+j*3;
                    int d=(j&1)==0?-2:1;
                    Box(x,y,2,4,Ink);
                    Box(x+d,y+1,3,3,moss);
                    Box(x+d,y,2,1,accent,162);
                }
            }
            for(int i=0;i<w/2;i++)
            {
                int x=rng.Next(l+2,r-3),y=(i&1)==0?rng.Next(t+1,t+12):rng.Next(b-10,b);
                if(Math.Abs(x-240)<28) continue;
                Box(x,y,4,2,Ink,120);
                Box(x,y-2,2,3,moss);
                Box(x+2,y-3,1,3,accent,133);
                if(i%7==0) Box(x+1,y-5,2,2,Gold,122);
            }
            foreach(int x in new[]{l+18,r-18})
            for(int y=t+18;y<=b-13;y+=rng.Next(32,56))
            {
                if(Math.Abs(y-cached.Door(1).Y)<28) continue;
                Garden(x+rng.Next(-4,4),y,region,rng);
            }
            Facade(region,l,t,r,b,lamp);
            foreach(int x in new[]{240-lamp,240+lamp})
            foreach(int y in new[]{t-16,b-2})
            {
                if(!cached.ClearOfDoors(new V(x,y),34)) continue;
                Glow(x,y,64,0xff7e25);
                Glow(x,y,31,0xffb835);
                Box(x-3,y,6,9,Ink);
                Box(x-7,y+1,14,5,Ink);
                Box(x-6,y+2,12,3,0x9d4f2a);
                Box(x-5,y+2,10,1,Gold);
                Box(x-1,y+5,2,3,Gold);
            }
            if(cached.Shape==RoomShape.Elbow) InnerWall(cached.ExtX,cached.ExtY);
            if(cached.Clockwork)
            {
                InnerWall(-1,1);
                InnerWall(1,1);
                if(cached.Shape==RoomShape.Cross)
                {
                    InnerWall(-1,-1);
                    InnerWall(1,-1);
                }
            }
        }

        // All reliefs are baked into the wall strip. The door pass covers them at exits.
        void Facade(Region region,int l,int t,int r,int b,int lamp)
        {
            int y=t-17;
            for(int sign=-1;sign<=1;sign+=2)
            {
                int wall=sign<0?l-13:r+13;
                for(int v=t+23;v<b-13;v+=51)
                {
                    if(Math.Abs(v-cached.Door(1).Y)<29) continue;
                    if(region==Region.Canal || region==Region.Foundry)
                    {
                        Box(wall-7,v-19,15,39,Ink);
                        Box(wall-5,v-18,11,37,region==Region.Canal?0x15517a:0x86362c);
                        for(int i=0;i<4;i++)
                            Box(wall-4,v-16+9*i,9,2,accent,180);
                        Block(wall-10,v-3,21,7,stone);
                        Inlay(wall,v,2,Gold,240);
                    }
                    else
                    {
                        Oval(wall,v,10,12,Ink,225);
                        Inlay(wall,v,8,moss,230);
                        Inlay(wall,v,6,Ink,220);
                        Rune(region,wall,v);
                    }
                }
                for(int u=57;u<cached.HalfW-14;u+=49)
                {
                    if(Math.Abs(u-lamp)<22) continue;
                    int x=240+sign*u;
                    if(Math.Abs(x-cached.Door(0).X)<27) continue;
                    if(region==Region.Cellar)
                    {
                        Pennant(x,t);
                        for(int d=-1;d<=1;d+=2)
                        {
                            int k=x+d*14;
                            Box(k-2,y-13,5,29,0x35242d);
                            Box(k-1,y-12,2,26,0xa06c43);
                            Box(k-3,y+8,7,3,Ink);
                            Box(k-1,y+9,2,1,Gold);
                        }
                        continue;
                    }
                    if(region==Region.Grotto || region==Region.Spire)
                    {
                        for(int i=-1;i<=1;i++)
                        {
                            int center=x+i*10,top=y-14+Math.Abs(i)*5;
                            for(int j=0;j<=y+12-top;j++)
                            {
                                int width=Math.Min(4,j);
                                Box(center-width-1,top+j,width*2+3,1,Ink);
                                Box(center-width,top+j,width*2+1,1,moss);
                                Box(center-width,top+j,width+1,1,accent,184);
                                if(j%7==6) Box(center-width,top+j,width*2+1,1,stone);
                            }
                            Box(center,top+5,1,14,0xffedcb,158);
                            if(region==Region.Spire) Box(center-3,top+9,7,2,Gold);
                        }
                        Block(x-17,y+11,35,5,stone);
                        Glow(x,y,24,accent);
                    }
                    else if(region==Region.Canal || region==Region.Foundry)
                    {
                        Oval(x,y-1,18,15,Ink);
                        Oval(x,y-1,15,13,stone);
                        Oval(x,y-1,13,11,Ink);
                        Box(x-12,y,25,14,Ink);
                        for(int k=-10;k<=10;k+=4)
                        {
                            int h=region==Region.Canal?9:13+(k+11)%7;
                            Box(x+k,y+13-h,3,h,moss);
                            Box(x+k,y+14-h,2,h-1,accent);
                            Box(x+k,y+13-h,2,2,0xffefd7,155);
                        }
                        for(int k=-9;k<=9;k+=6) Box(x+k,y-8,2,21,Ink,210);
                        Block(x-15,y+12,31,4,stone);
                        Glow(x,y+5,20,accent);
                    }
                    else if(region==Region.Crypt)
                    {
                        Block(x-15,y-15,31,31,stone);
                        Block(x-12,y-12,25,24,Ink);
                        Oval(x,y-2,8,8,0xd0b892);
                        Box(x-5,y,11,8,0xa78a71);
                        for(int d=-1;d<=1;d+=2) Oval(x+d*4,y-2,3,3,Ink);
                        for(int k=-3;k<=3;k+=3) Box(x+k,y+5,1,4,Ink);
                        Inlay(x,y-6,2,accent,250);
                    }
                    else
                    {
                        Oval(x,y,17,16,Ink);
                        for(int j=0;j<12;j++)
                        {
                            V p=new V(12,0).Turn(j*.523599f);
                            Inlay(x+(int)p.X,y+(int)p.Y,4,j%2==0?stone:moss,255);
                        }
                        if(region==Region.Garden)
                        {
                            for(int j=0;j<6;j++)
                            {
                                V p=new V(6,0).Turn(j*1.0472f);
                                Oval(x+(int)p.X,y+(int)p.Y,4,4,accent);
                            }
                            Inlay(x,y,4,Gold,245);
                        }
                        else if(region==Region.Rift)
                        {
                            Glow(x,y,19,accent);
                            Oval(x,y,8,8,accent);
                            Oval(x+3,y-2,7,7,Ink);
                            Inlay(x+5,y+1,2,Gold,255);
                        }
                        else
                        {
                            Oval(x,y,10,6,accent);
                            Oval(x,y,4,6,Ink);
                            Box(x-2,y-4,2,3,0xffe4e8);
                        }
                    }
                }
            }
            if(region==Region.Canal || region==Region.Foundry)
                for(int x=l;x<r-5;x+=7)
                {
                    Box(x,b+4,6,5,moss);
                    Box(x,b+5,6,2,accent,199);
                }
        }

        void Rune(Region region,int x,int y)
        {
            if(region==Region.Crypt || region==Region.Spire)
            {
                Box(x-1,y-6,3,13,Gold);
                Box(x-4,y-3,9,2,Gold);
            }
            else if(region==Region.Abyss || region==Region.Rift)
            {
                Oval(x,y,6,4,accent);
                Oval(x,y,2,4,Ink);
            }
            else
            {
                Inlay(x,y,4,accent,240);
                Inlay(x,y,2,Gold,240);
            }
        }

        void InnerWall(int sx,int sy)
        {
            int x=240+sx*cached.CornerX,y=168+sy*cached.CornerY;
            int w=cached.HalfW-cached.CornerX,h=cached.HalfH-cached.CornerY;
            // Draw from the concave corner into the missing quadrant in any orientation.
            int X(int u,int width) => x+sx*u-(sx<0?width:0);
            int Y(int v,int height) => y+sy*v-(sy<0?height:0);
            Box(X(0,w+33),Y(0,h+36),w+33,h+36,0x090d1a);
            for(int u=0;u<w+25;u+=23)
            for(int v=0;v<h+28;v+=14)
            {
                int px=X(u,23),py=Y(v,14);
                if(u<23 || v<28) Block(px,py,23,14,stone);
                else Box(px,py,22,13,stone,20+(u+v)%17);
            }
            Box(X(0,w),Y(4,2),w,2,Ink,200);
            Box(X(4,2),Y(0,h),2,h,Ink,200);
            for(int u=19;u<w;u+=46) Inlay(x+u*sx,y+15*sy,3,accent,165);
            for(int v=44;v<h;v+=28) Inlay(x+12*sx,y+sy*v,3,accent,165);
            int cx=x+sx*11,cy=y+sy*13;
            Block(cx-14,cy-15,28,30,stone);
            Block(cx-10,cy-11,20,22,Ink);
            Glow(cx,cy,30,accent);
            Inlay(cx,cy,7,Gold,210);
            Inlay(cx,cy,5,Ink,255);
            Inlay(cx,cy,3,accent,255);
        }

        void Inlay(int x,int y,int size,int hue,int alpha)
        {
            for(int j=-size;j<=size;j++)
            {
                int k=size-Math.Abs(j);
                Box(x-k,y+j,2*k+1,1,hue,alpha);
            }
        }

        void Pennant(int x,int t)
        {
            Box(x-9,t-28,18,24,Ink);
            for(int i=-7;i<=7;i++)
            {
                int h=26-Math.Abs(i);
                Box(x+i,t-27,1,h,moss);
                Box(x+i,t-27,1,h,Ink,Math.Abs(i)==6?0:90+(i+8)%4*20);
                Box(x+i,t-27+h,1,1,Gold,185);
                if(Math.Abs(i)==6) Box(x+i,t-26,1,h-2,Gold,145);
            }
            Inlay(x,t-16,5,accent,210);
            Inlay(x,t-16,3,Ink,240);
            Box(x,t-20,1,10,Gold);
            Box(x-10,t-29,21,2,0xb57644);
            Box(x-8,t-29,17,1,Gold);
            Box(x,t-2,1,3,Gold);
        }

        void Paving(Random rng,int l,int t,int r,int b)
        {
            Box(l,t,r-l,b-t,tile);
            for(int y=t;y<b;y+=18)
            for(int x=l;x<r;)
            {
                int w=Math.Min(r-x,21+7*rng.Next(4)),h=Math.Min(b-y,18);
                Box(x,y,w,h,Ink,rng.Next(8,47));
                Box(x,y,w,1,Ink,99);
                Box(x,y,1,h,Ink,84);
                Box(x+1,y+1,w-2,1,0xa6d9ff,22);
                Box(x+1,y+2,1,h-3,0xb1fff8,12);
                Box(x+2,y+h-2,w-3,2,Ink,33);
                Box(x+1,y+1,2,2,Ink,110);
                if(w>15 && h>12)
                {
                    for(int i=0;i<6;i++)
                    {
                        int dx=x+rng.Next(3,w-6),dy=y+rng.Next(3,h-3);
                        Box(dx,dy,rng.Next(1,5),1,Ink,52);
                        Box(dx,dy+1,2,1,0xbde4ff,16);
                    }
                    if(rng.Next(4)==0)
                    {
                        int u=x+w/2;
                        for(int i=0;i<7;i++)
                        {
                            u+=rng.Next(-1,2);
                            Box(u,y+i,2,1,Ink,98);
                            Box(u+2,y+i+1,1,1,0xc6e6ff,30);
                        }
                    }
                }
                x+=w;
            }
            // Sunken border with intermittent brass studs.
            foreach(int inset in new[]{12,16})
            {
                int w=r-l-inset*2,h=b-t-inset*2;
                Box(l+inset,t+inset,w,1,accent,64);
                Box(l+inset,b-inset,w,1,accent,64);
                Box(l+inset,t+inset,1,h,accent,64);
                Box(r-inset,t+inset,1,h,accent,64);
            }
            for(int x=l+30;x<r-19;x+=24)
            {
                Inlay(x,t+14,2,Gold,93);
                Inlay(x,b-14,2,Gold,93);
            }
        }

        void Compass(int x,int y)
        {
            Glow(x,y,75,moss);
            for(int i=0;i<720;i++)
            {
                double a=i*Math.PI/360;
                double u=Math.Cos(a),v=Math.Sin(a);
                void Mark(int rad,int color,int opacity) =>
                    Box(x+(int)(u*rad),y+(int)(v*rad*.76),1,1,color,opacity);
                Mark(59,accent,90);
                Mark(55,Gold,102);
                Mark(42,accent,80);
                if(i%15==0)
                    for(int j=45;j<51;j++) Mark(j,Gold,120);
                int d=Math.Abs(i%90-45);
                Mark(21+d*18/45,accent,102);
            }
            for(int i=0;i<8;i++)
            {
                double a=i*Math.PI/4;
                int u=x+(int)(Math.Cos(a)*56),v=y+(int)(Math.Sin(a)*43);
                Inlay(u,v,5,Ink,210);
                Inlay(u,v,4,Gold,160);
                Inlay(u,v,2,moss,255);
            }
        }

        void Garden(int x,int y,Region region,Random rng)
        {
            Oval(x,y,14,5,Ink,168);
            for(int i=0;i<9;i++)
            {
                int u=x+rng.Next(-12,12),h=rng.Next(3,10);
                for(int k=0;k<h;k++)
                {
                    int px=u+(u-x)*k/17;
                    Box(px,y-k,3,2,moss);
                    Box(px,y-k,1,1,accent,158);
                }
            }
            if(rng.Next(3)==0)
            {
                for(int j=0;j<5;j++)
                {
                    int u=x+rng.Next(-9,10),v=y-rng.Next(5,13);
                    Box(u-1,v,3,1,accent);
                    Box(u,v-1,1,3,Gold);
                }
                return;
            }
            if(region==Region.Cellar || region==Region.Garden)
            {
                int clusters=rng.Next(1,3);
                for(int i=0;i<clusters;i++)
                {
                    int u=x-5+i*10,v=y-8+4*i,s=6-2*i;
                    Box(u-2,v,4,y-v,0xb98c72);
                    Box(u-1,v,2,y-v,0xffe3b0);
                    Oval(u,v-1,s+1,s-1,Ink);
                    Oval(u,v-2,s,s-2,0xbb394d);
                    Box(u-s+1,v-3,2*s-2,2,0xf67e51);
                    Box(u-2,v-s+1,3,2,0xffe2ad);
                    Box(u+2,v-2,1,1,0xffffd5);
                }
            }
            else if(region==Region.Crypt || region==Region.Foundry || region==Region.Spire)
            {
                Glow(x,y-9,26,0xff9239);
                for(int i=-1;i<=1;i++)
                {
                    int u=x+i*6,v=y-(i==0?13:7);
                    Box(u-2,v,5,y-v,0xac6450);
                    Box(u-2,v,3,y-v,0xffc984);
                    Box(u-2,v,5,2,0xffedbf);
                    Oval(u,v-4,2,4,0xff9138);
                    Box(u-1,v-5,2,4,0xffffcd);
                }
            }
            else
            {
                Glow(x,y-9,29,accent);
                for(int i=-1;i<=1;i++)
                {
                    int u=x+i*6,v=y-(i==0?17:11);
                    for(int j=0;j<y-v;j++)
                    {
                        int d=u+i*(y-v-j)/4,half=Math.Min(3,j);
                        Box(d-half,v+j,2*half+1,1,moss);
                        Box(d-half,v+j,half,1,accent);
                        Box(d-half,v+j,1,1,0xf0ffff,j<6?222:93);
                    }
                }
            }
        }

        void Boulder(int x,int y)
        {
            Oval(x+3,y+7,15,6,Ink,110);
            Oval(x,y+5,12,5,0x080d1e,209);
            int cut=(int)((uint)(x*73+y*157+cached.Seed)%5);
            for(int j=0;j<18;j++)
            {
                int l=x-10+Math.Max(0,4+cut-j)+Math.Max(0,j-14);
                int r=x+9-Math.Max(0,7-j)/2-Math.Max(0,j-12)/2;
                int v=y+j-11;
                Box(l-1,v,r-l+2,1,0x0b1120);
                if(j==0 || j==17) continue;
                Box(l,v,r-l,1,stone);
                int ridge=x+2+cut-Math.Abs(j-6)/2;
                Box(ridge,v,r-ridge,1,Ink,126);
                Box(l,v,ridge-l,1,0xd6f1f7,j<5?84:20);
                if(j>11) Box(l,v,r-l,1,Ink,18*(j-11));
                if(j<10) Box(l,v,1,1,0xd5eee3,134);
            }
            Box(x-4,y-10,8,1,0xdffbff,155);
            if(cut!=1)
            {
                Box(x-5,y-8,5+cut,2,moss);
                Box(x-4,y-9,3,1,accent,190);
                Box(x-4,y-7,1,cut,moss);
            }
            for(int k=0;k<8;k++)
            {
                int u=x+1-k/3-(k==3?1:0);
                Box(u,y-5+k,1,1,Ink,184);
                Box(u+1,y-5+k,1,1,0xdfedff,77);
            }
            int side=cut%2==0?1:-1;
            Block(x+side*8-4,y+2,9,7,stone);
            Box(x-2-side*8,y+8,4,2,stone);
        }

        void Doors(Room room)
        {
            for (int i = 0; i < 4; i++)
            {
                Room target = room.Exits[i];
                if (target == null) continue;
                int hue = RoomColor(target);
                V p = room.Door(i);
                originX = (int)p.X;
                originY = (int)p.Y;
                rotation = i;
                if(target.Sealed && (target.Kind==RoomKind.Observatory || target.Kind==RoomKind.Eclipse))
                {
                    Block(-16,-20,32,20,stone);
                    Box(-12,-17,24,15,Ink);
                    for(int s=-1;s<=1;s+=2)
                    {
                        int c=target.Kind==RoomKind.Eclipse?0xda8dff:s<0?0x68ceff:0xff9654;
                        Box(6*s-1,-14,3,9,c);
                        Box(6*s-4,-11,9,3,c);
                        Box(6*s,-10,1,1,0xffffff);
                    }
                    originX=originY=rotation=0;
                    continue;
                }
                if (target.Sealed)
                {
                    for (int j=0; j<8; j++)
                    {
                        int drift = (j*5)%7-3;
                        Box(drift,-21+j*3,4,4,Ink);
                        Box(drift+1,-21+j*3,2,3,0xb797ed);
                    }
                    originX = originY = rotation = 0;
                    continue;
                }
                Block(-24,-22,8,23,stone);
                Block(16,-22,8,23,stone);
                Block(-24,-29,48,10,stone);
                for(int side=-1;side<=1;side+=2)
                {
                    int x=side*20;
                    Box(x-3,-18,6,16,Ink,95);
                    Box(x-2,-18,1,16,hue,116);
                    Box(x-4,-19,8,2,Gold,154);
                    Box(x-4,-4,8,1,Gold,136);
                    Inlay(x,-24,3,Ink,255);
                    Inlay(x,-24,1,hue,199);
                }
                Box(-16,-20,32,21,Ink);
                if (room.Clear)
                {
                    for (int j = 0; j < 8; j++) Box(-16,j-7,32,1,hue,30+j*11);
                    Box(-16,0,32,2,hue);
                    Box(-6,-10,12,2,hue);
                    Box(-4,-12,8,2,hue);
                    Box(-2,-14,4,2,hue);
                    Box(-2,-8,4,4,hue);
                    if(target.Kind==RoomKind.Trial && !target.Visited)
                    {
                        Box(-6,-17,12,11,Ink);
                        Box(-4,-16,8,7,hue);
                        Box(-2,-14,4,5,Ink);
                        Box(-6,-11,12,7,hue);
                        Box(-1,-9,2,4,Ink);
                    }
                }
                else
                {
                    for (int x = -14; x < 16; x += 6) Block(x,-19,5,20,stone);
                    Box(-16,-10,32,3,Ink);
                    Box(-4,-13,8,8,Red);
                    Box(-1,-11,2,5,Ink);
                }
                // Keep the five-row glyph upright even on side and bottom doors.
                int dx=i==1?24:i==3?-24:0,dy=i==0?-24:i==2?10:0;
                rotation=0;
                DoorMark(dx,dy,target.Kind,hue);
                originX=originY=0;
            }
        }

        static readonly int[] Tear={4,4,14,31,14},Anvil={31,14,4,14,31},
            Diamond={4,10,17,10,4},Purse={14,4,14,31,14},
            Key={6,5,6,8,24},Crown={21,31,14,14,31};

        void DoorMark(int x,int y,RoomKind kind,int hue)
        {
            var rows=kind switch {
                RoomKind.Bazaar=>Purse,RoomKind.Eclipse=>Crown,RoomKind.Observatory=>Diamond, RoomKind.Spring=>Tear, RoomKind.Forge=>Anvil,
                RoomKind.Shrine=>Diamond, RoomKind.Shop=>Purse, RoomKind.Trial=>Key,
                RoomKind.Sentinel=>Crown, RoomKind.Boss=>Crown, _=>null
            };
            Box(x-5,y-4,10,8,Ink);
            if(rows==null) { Box(x-3,y-2,6,4,hue);return; }
            for(int j=0;j<5;j++)
            for(int i=0;i<5;i++)
                if((rows[j] & 16>>i)!=0) Box(x+i-2,y+j-2,1,1,hue);
        }

        static int RoomColor(Room r)
        {
            switch (r.Kind)
            {
                case RoomKind.Spring: return 0x74c3ff;
                case RoomKind.Forge: return 0xff9454;
                case RoomKind.Eclipse: return 0xe95dcb;
                case RoomKind.Bazaar: return 0x79f3b7;
                case RoomKind.Observatory: return 0x9aabff;
                case RoomKind.Vault: return Gold;
                case RoomKind.Trial: return 0x42e8ff;
                case RoomKind.Secret: return 0xcf99ff;
                case RoomKind.Sentinel: return 0xffb05b;
                case RoomKind.Boss: return Red;
                case RoomKind.Shop: return Mint;
                case RoomKind.Shrine: return Gold;
                case RoomKind.Start: return 0xadccff;
                default: return 0xdddce2;
            }
        }
    }
}
