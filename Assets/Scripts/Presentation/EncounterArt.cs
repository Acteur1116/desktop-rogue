using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        void CircuitArt(Game g)
        {
            bool off=g.PlateDown || g.Here.Clear;
            int px=(int)g.Here.Plate.X,py=(int)g.Here.Plate.Y;
            for(int j=0;j<2;j++)
            {
                V node=g.Node(j);
                int x=(int)node.X,y=(int)node.Y;
                int u=g.Here.Shape==RoomShape.Cross?x:px;
                int v=g.Here.Shape==RoomShape.Cross?py:y;
                void Wire(int ax,int ay,int bx,int by)
                {
                    int w=Math.Abs(ax-bx),h=Math.Abs(ay-by);
                    Box(Math.Min(ax,bx)-1,Math.Min(ay,by)-1,w+3,h+3,Ink,148);
                    Box(Math.Min(ax,bx),Math.Min(ay,by),w+1,h+1,off?0x58616d:0x65acb1,163);
                }
                // Route both wires along the arms so they never cross a cut corner.
                if(g.Here.Shape==RoomShape.Cross) { u=px; v=y; }
                Wire(x,y,u,v);
                Wire(u,v,px,py);
                bool hot=!off && g.ChargeTime>=2.15f && g.ChargeTime<3.18f;
                int c=off?0x526575:hot?0xff704c:Gold;
                Inlay(x,y,13,Ink,230);
                Inlay(x,y,11,c,210);
                Inlay(x,y,9,0x302434,255);
                for(int i=-1;i<=1;i++) Box(x+4*i-1,y-5,2,11,c);
                if(hot)
                {
                    Ring(x,y,30,c);
                    if(g.ChargeTime<3) Ring(x,y,1+(int)((3-g.ChargeTime)*32),Gold);
                    else Oval(x,y,30,30,c,Calm?55:138);
                }
            }
            int tint=off?0x6aa48e:0x6deeff;
            Oval(px,py+2,16,12,Ink);
            Oval(px,py,15,11,tint);
            Oval(px,py,13,9,0x162d43);
            if(!off) Glow(px,py,19,tint);
            Inlay(px,py,6,tint,255);
            Inlay(px,py,3,Ink,255);
        }

        static readonly int[] PatrolColors={0x78de88,0x67cfee,0xff8352,0xea7fbc,0xc595ff};
        void SentinelArt(int floor,int x,int y,int frame,bool hit,bool enraged)
        {
            int c=hit?0xfffdec:PatrolColors[floor-1],beat=StepOffset[frame];
            int crest=enraged?Red:Gold;
            Glow(x,y,28,c);
            for(int side=-1;side<=1;side+=2)
            {
                int u=x+side*12;
                if(floor==1)
                {
                    for(int i=0;i<13;i++)
                    {
                        int a=u+side*(i/2),b=y-7-i;
                        Box(a-2,b-1,5,4,Ink);
                        Box(a-1,b,3,2,0xc78a5e);
                        if(i==5 || i==10) Inlay(a+side*3,b-2,4,c,255);
                    }
                }
                if(floor==2)
                {
                    for(int i=3;i>0;i--)
                    {
                        int b=y+beat+i*3;
                        Oval(u,b,5+i*2,6,Ink);
                        Oval(u,b,4+i*2,4,c);
                        Box(u-4,b-2,6,1,0xd2ffff);
                    }
                }
                if(floor==3)
                {
                    Block(u-6,y-7+beat,12,19,0x895657);
                    Box(u-4,y-3+beat,8,6,c);
                    Box(u-1,y-17+beat,3,9,Gold);
                    Inlay(u,y-18+beat,3,c,255);
                }
                if(floor==4)
                {
                    for(int k=0;k<2;k++)
                    {
                        int a=u+side*(5+beat),b=y+(k==0?-7:7);
                        Oval(a,b,10,10,Ink);
                        Oval(a,b,8,8,c);
                        Inlay(a,b,6,0x6c2753,230);
                        Inlay(a,b,3,crest,255);
                    }
                }
                if(floor==5)
                {
                    for(int i=0;i<5;i++)
                    {
                        V ray=new V(21,0).Turn(i*.6283f+frame*.14f)*side;
                        Inlay(x+(int)ray.X,y+(int)ray.Y,4,Ink,255);
                        Inlay(x+(int)ray.X,y+(int)ray.Y,3,i%2==0?c:crest,255);
                    }
                }
            }
            int w=floor==3?14:12;
            Oval(x,y,w+2,15,Ink);
            Oval(x,y-1,w,13,c);
            Oval(x,y+2,w-2,10,0x241d39);
            for(int side=-1;side<=1;side+=2)
            {
                int u=x+side*5;
                Box(u-2,y-1,4,6,crest);
                Box(u-1,y,2,2,0xffffff);
                Box(u-2,y+9,4,4,c);
            }
            Inlay(x,y-10,6,Ink,255);
            Inlay(x,y-10,4,crest,255);
            Box(x-1,y-12,2,3,0xffffff);
        }
    }
}
