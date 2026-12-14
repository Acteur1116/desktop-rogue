using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        Room cached;
        int accent, moss, stone, tile;

        void Block(int x,int y,int w,int h,int color)
        {
            if(w<2 || h<2) return;
            var a=At(x,y);
            float corner=Math.Min(4,Math.Min(w,h)*.33f);
            a.Round(0,0,w,h,corner,Mix(color,Line,85),1.45f);
            a.Round(.9f,.7f,w-1.8f,h*.76f,corner*.78f,color,0);
            if(w>=7) a.M(2,2.6f).Q(3,.9f,w*.65f,1.7f).S(Mix(color,Milk,71),.8f);
        }

        void BuildArena(Game game)
        {
            cached=game.Here;
            var rng=new Random(cached.Seed);
            tile=Mix(game.Area.Tile,0xf7c6a6,34);
            stone=Mix(game.Area.Stone,0xeeb4a6,54);
            moss=Mix(game.Area.Moss,game.Area.Accent,66);
            accent=game.Area.Accent;
            CacheTerrain(cached);
            int l=cached.Left,t=cached.Top,r=cached.Right,b=cached.Bottom;
            int w=r-l,h=b-t,lamp=cached.HalfW*2/3;
            var region=game.Location;
            Box(-offsetX,-offsetY,pitch/Scale,rows/Scale,0x191322);
            Box(l,t,w,h,Mix(tile,Line,90));
            // Stagger the joints and tint each slab independently, once per room.
            for(int y=t;y<b;y+=23)
            for(int x=l;x<r;)
            {
                int dx=Math.Min(r-x,rng.Next(28,54)),dy=Math.Min(23,b-y);
                if(r-x-dx<16) dx=r-x;
                var a=At(x,y);
                int c=Mix(tile,Milk,rng.Next(0,11));
                a.M(1,4).Q(1,.6f,7,.8f).L(dx-5,1).Q(dx,0,dx-.3f,5)
                    .L(dx-.8f,dy-4).Q(dx,dy,dx-6,dy-.3f).L(4,dy-1)
                    .Q(0,dy,1,dy-6).F(c,0);
                a.M(2,6).Q(2,1,7,1.6f).L(dx*.7f,1.4f).S(Mix(c,Milk,23),.75f);
                if(rng.Next(7)==0 && dy>12)
                {
                    float u=rng.Next(6,dx-5),sign=rng.Next(2)==0?-1:1;
                    a.M(u,dy).L(u+sign*2,dy-5).L(u-sign*2,dy-7).L(u+sign,dy-11).S(Mix(c,Line,82),.8f);
                }
                for(int j=0;j<4;j++)
                    a.D(rng.Next(4,dx-3),rng.Next(1,Math.Max(2,dy-1)),rng.Next(1,4),.7f,j==0?Milk:Line,0,Line,j==0?13:38);
                x+=dx;
            }
            for(int i=0;i<28;i++)
            {
                int opacity=160-5*i;
                Box(l+i,t+i,w-2*i,1,Ink,opacity);
                Box(l+i,b-i-1,w-2*i,1,Ink,opacity);
                Box(l+i,t+i,1,h-2*i,Ink,opacity);
                Box(r-i-1,t+i,1,h-2*i,Ink,opacity);
            }
            for(int j=0;j<2;j++)
            for(int x=l-20-j*16;x<r+18;x+=36)
            {
                Block(x,t-34+j*17,36,17,Mix(stone,Ink,rng.Next(20,90)));
                Block(x,b+j*16,36,16,Mix(stone,Ink,rng.Next(16,96)));
            }
            foreach(int x in new[]{l-27,r})
                for(int y=t-28;y<b+19;y+=25)
                    Block(x,y,27,25,Mix(stone,Ink,rng.Next(12,63)));
            for(int x=l-21;x<r+10;x+=32) Block(x,t-38,32,8,stone);
            foreach(int x in new[]{l-13,240-lamp,240+lamp,r+13})
            {
                Block(x-9,t-30,18,29,stone);
                Block(x-13,t-36,26,9,stone);
                Block(x-12,t-7,24,9,stone);
                At(x,t).M(-4,-24).L(-4,-11).S(Mix(stone,Line,98),2.4f);
            }
            for(int x=l+14;x<r-6;x+=rng.Next(33,58))
            {
                if(Math.Abs(Math.Abs(x-240)-lamp)<19 || !cached.ClearOfDoors(new V(x,t),31)) continue;
                Sprig(x,t-33,region,rng,true);
            }
            foreach(int x in new[]{l-11,r+11})
                for(int y=t+16;y<b;y+=rng.Next(36,56))
                    if(cached.ClearOfDoors(new V(x,y),34)) Sprig(x,y,region,rng,false);
            for(int x=l+6;x<r;x+=rng.Next(39,84))
                if(Math.Abs(Math.Abs(x-240)-lamp)>20 && cached.ClearOfDoors(new V(x,b),32)) Sprig(x,b+14,region,rng,false);
            foreach(int x in new[]{240-lamp,240+lamp})
            foreach(int y in new[]{t-16,b-2})
            {
                if(!cached.ClearOfDoors(new V(x,y),34)) continue;
                Glow(x,y,54,0xff8b35);
                Glow(x,y,25,0xffce72);
                At(x,y).M(0,-14).L(0,-6).S(Line,1.7f);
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
            At(x,y).M(0,-size).L(size,0).L(0,size).L(-size,0).F(hue,0,Line,alpha);
        }

        static void Leaf(Pen a,float x,float y,float k,int c)
        {
            a.M(x,y).Q(x-1,y-7,x+k,y-9).Q(x+k*.86f,y-1,x,y).F(c,.9f);
            a.M(x,y).L(x+k*.57f,y-5).S(Mix(c,Milk,86),.67f);
        }

        void Sprig(int x,int y,Region area,Random rng,bool hanging)
        {
            var a=At(x,y,.85f+.07f*rng.Next(5),rng.Next(2)==0,hanging?2:0);
            int c=Mix(moss,Milk,28);
            a.D(0,1,15,4,Ink,0,Line,128);
            if(area==Region.Grotto || area==Region.Foundry || area==Region.Rift)
            {
                for(int i=-1;i<=1;i++)
                {
                    float u=i*6,h=rng.Next(11,21);
                    a.M(u-4,0).L(u-5,-h+7).L(u,-h).L(u+4,-h+7).L(u+3,0).F(Mix(accent,Line,78));
                    a.M(u,-h+1).L(u,-2).L(u-4,-h+7).F(accent,0);
                    a.M(u,-h+2).L(u+3,-h+7).L(u-3,-h+7).F(Milk,0);
                }
                return;
            }
            if(area==Region.Crypt || area==Region.Spire)
            {
                a.M(-10,0).L(-9,-16).Q(0,-26,9,-16).L(10,0).F(Mix(stone,Line,65));
                a.Star(0,-10,7,area==Region.Spire?Gold:accent);
                a.D(0,-10,1.5f,1.5f,Paper);
                return;
            }
            int count=hanging?rng.Next(3,6):2;
            a.M(0,1).Q(5,-count*3,-1,-count*5).S(Line,2);
            for(int j=0;j<count;j++)
            {
                int u=j%2==0?1:-1;
                Leaf(a,1,-j*4,u*rng.Next(8,15),j%2==0?c:moss);
                Leaf(a,0,-j*4,-u*rng.Next(6,12),j%2==1?c:moss);
            }
            if(area==Region.Garden || area==Region.Canal)
            {
                for(int j=0;j<5;j++)
                {
                    V p=new V(4,0).Turn(j*1.25664f);
                    a.D(p.X,p.Y-11,3.4f,3.4f,area==Region.Garden?0xff92af:0x79cde5,.8f);
                }
                a.D(0,-11,3,3,Gold,.8f);
            }
            else if(!hanging && rng.Next(5)<2)
            {
                a.M(-6,0).Q(-4,-3,-5,-9).L(-1,-9).L(0,0).F(Milk);
                a.M(-11,-7).C(-12,-17,3,-20,5,-8).Q(3,-5,-11,-7).F(0xdd6055);
                a.D(-6,-12,2.1f,1.7f,Milk);
                a.D(0,-10,1.4f,1.1f,Milk);
            }
        }

        void Boulder(int x,int y)
        {
            var a=At(x,y,1,((x+y)&1)==0);
            a.D(0,7,15,5,Line,0,Line,146);
            a.M(-10,6).Q(-13,1,-9,-6).L(-4,-11).Q(5,-14,9,-6)
                .Q(13,3,9,8).Q(-6,11,-10,6).F(Mix(stone,Line,54),1.7f);
            a.M(-10,3).Q(-10,-10,0,-11).Q(9,-9,7,1).Q(4,6,-10,3).F(stone,0);
            a.M(-8,-3).Q(-6,-10,1,-10).L(5,-6).L(-2,-7).F(Mix(stone,Milk,96),0);
            a.M(3,-9).L(1,-5).L(4,-2).L(2,1).S(Line,.85f);
            a.D(8,6,4.6f,3.5f,stone,1.2f);
            a.D(7,5,1.3f,.75f,Milk);
            a.D(-7,1,1.35f,.9f,Mix(stone,Line,72));
        }

        void Doors(Room room)
        {
            for(int i=0;i<4;i++)
            {
                var target=room.Exits[i];
                if(target==null) continue;
                V p=room.Door(i);
                var a=At(p.X,p.Y,1,false,i);
                int hue=RoomColor(target);
                if(target.Sealed && target.Kind==RoomKind.Secret)
                {
                    a.M(-4,-21).L(2,-14).L(-3,-9).L(4,0).S(Line,3);
                    a.M(-4,-21).L(2,-14).L(-3,-9).L(4,0).S(hue,1);
                    continue;
                }
                a.M(-23,0).L(-23,-10).C(-23,-37,23,-37,23,-10).L(23,0).F(stone,2);
                a.M(-19,-10).C(-17,-32,17,-32,19,-10).S(Milk,1.2f);
                a.M(-15,0).L(-15,-9).C(-15,-26,15,-26,15,-9).L(15,0).F(0x1c122b,1.7f);
                for(int s=-1;s<=1;s+=2)
                {
                    a.Round(s*19-5,-14,10,15,3,stone,1.5f);
                    a.Round(s*19-6,-5,12,6,2,Mix(stone,Milk,50));
                    a.Star(19*s,-10,3,hue);
                }
                if(target.Sealed)
                {
                    a.Star(-6,-9,5,target.Kind==RoomKind.Eclipse?hue:0x68ceff);
                    a.Star(6,-9,5,target.Kind==RoomKind.Eclipse?hue:0xff9654);
                }
                else if(!room.Clear || (target.Kind==RoomKind.Trial && !target.Visited))
                {
                    for(int j=-2;j<=2;j++) a.Round(j*5-1,-16+Math.Abs(j)*2,2.5f,16-Math.Abs(j)*2,1,stone,1);
                    a.M(-3,-9).C(-4,-17,4,-17,3,-9).S(Milk,1.4f);
                    a.Round(-5,-10,10,9,2,room.Clear?hue:Red);
                    a.D(0,-6,1.7f,2,Line);
                }
                else
                {
                    a.D(0,0,16,3,hue,0,Line,92);
                    a.M(-14,0).Q(0,1,14,0).S(hue,1.6f);
                    a.M(-6,-6).L(0,-13).L(6,-6).L(0,-8).F(hue,0);
                }
                var badge=At(p.X+(i==1?24:i==3?-24:0),p.Y+(i==0?-24:i==2?24:0));
                badge.D(0,0,7,7,Line,1,hue);
                switch(target.Kind)
                {
                    case RoomKind.Forge: badge.M(-5,-3).L(5,-3).L(2,0).L(5,3).L(-4,3).L(-2,0).F(hue,0); break;
                    case RoomKind.Shop: case RoomKind.Bazaar: badge.D(0,0,4,4,hue); badge.M(0,-2).L(0,2).S(Line,1.6f); break;
                    case RoomKind.Boss: case RoomKind.Sentinel: case RoomKind.Eclipse:
                        badge.M(-5,-3).L(-2,0).L(0,-4).L(2,0).L(5,-3).L(4,3).L(-4,3).F(hue,0); break;
                    case RoomKind.Trial: badge.D(2,-2,2.5f,2.5f,hue); badge.M(1,-1).L(-3,3).L(-4,2).S(hue,1.6f); break;
                    case RoomKind.Spring: badge.M(0,-5).C(10,7,-10,7,0,-5).F(hue,0); break;
                    default: badge.Star(0,0,5,hue); break;
                }
            }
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
