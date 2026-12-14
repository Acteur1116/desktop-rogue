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
    }
}
