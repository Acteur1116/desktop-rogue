using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        void EliteMark(Enemy e,int x,int y)
        {
            int hue=e.Mutation==1?Mint:e.Mutation==2?0xffa450:0xe19aff;
            for(int s=-1;s<=1;s+=2)
                for(int j=0;j<4;j++)
                {
                    int u=x+s*(8+j),v=y-5-j;
                    Box(u-2,v-1,5,5,Ink);
                    Box(u-1,v,3,3,hue);
                }
            if(e.Mutation>1 && e.PulseTimer<.45f) Ring(x,y,12+(int)(e.PulseTimer*12),hue);
            Inlay(x,y-19,4,Ink,255);
            Inlay(x,y-19,3,hue,255);
        }

        void Coffer(int x,int y,int kind)
        {
            int jewel=kind==0?0xf17054:kind==1?0x84d6ff:0xc984ff;
            Glow(x,y,19,jewel);
            var a=At(x,y);
            a.Round(-11,-9,22,16,4,0x944328,1.7f);
            a.Round(-11,-10,22,9,4,0xe6894d,1.5f);
            for(int s=-1;s<=1;s+=2)
            {
                a.Round(s*7-1.6f,-9,3.2f,15,1.6f,Gold,.85f);
                a.D(7*s,3,.7f,.7f,Line);
            }
            a.M(-10,-2).L(10,-2).S(Line,1.6f);
            a.D(0,-1,4.6f,4.6f,Gold,1);
            a.D(0,-1,3.2f,3.2f,jewel,.85f);
            a.D(-1,-2,1,1,Paper);
        }

        void NightDecor(Game g)
        {
            if(!g.Night) return;
            var room=g.Here;
            if(room.Kind==RoomKind.Shop && !room.Refreshed)
            {
                int x=(int)Game.RestockPoint.X,y=(int)Game.RestockPoint.Y;
                Ring(x,y,12,Mint);
                for(int i=0;i<2;i++)
                {
                    int s=i==0?-1:1;
                    Box(x-6,y+s*3,12,2,Gold);
                    for(int j=1;j<5;j++) Box(x+s*(6-j),y+s*(3-j),2,2,Gold);
                }
            }
            if(room.Kind==RoomKind.Eclipse)
            {
                Oval(240,168,127,72,0x20102d,193);
                Oval(240,168,70,70,0xc479d8,122);
                Oval(257,159,62,62,0x150f29,242);
                for(int k=0;k<16;k++)
                {
                    V p=new V(83,0).Turn(k*.392699f+g.Time*.13f);
                    Inlay(240+(int)(p.X*1.5f),168+(int)(p.Y*.82f),k%4==0?4:2,0xffce8c,180);
                }
            }
            if(room.Kind!=RoomKind.Bazaar) return;
            for(int sign=-1;sign<=1;sign+=2)
            {
                int x=240+sign*76;
                Oval(x,179,52,13,Ink,124);
                for(int s=-1;s<=1;s+=2)
                {
                    Block(x+s*40-3,137,6,44,0x7a443b);
                    int py=146+(int)(2*Math.Sin(g.Time*3+s));
                    Glow(x+s*32,py,18,0xff6948);
                    Lantern(At(x+s*32,py,1.45f),0,0);
                }
                var a=At(x,130);
                for(int j=-4;j<=4;j++)
                {
                    int c=j%2!=0?0xffdea0:sign<0?0xc34a6a:0x36a09c;
                    float u=j*10;
                    a.M(j*7-3.5f,-15).L(j*7+3.5f,-15).L(u+5,0).C(u+5,9,u-5,9,u-5,0).F(c,1.1f);
                }
                a.M(-44,0).Q(0,2,44,0).S(Gold,.85f);
                Block(x-28,175,56,8,0x995336);
                Box(x-26,176,52,2,Gold);
            }
        }
    }
}
