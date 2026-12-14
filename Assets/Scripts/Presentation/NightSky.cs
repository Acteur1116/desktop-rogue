using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        // Static skyline is drawn once. The lamp and drifting sparks live on separate layers.
        public void NightSky()
        {
            pixels=Frame;
            var rng=new Random(71);
            for(int y=0;y<300;y++)
            {
                int k=Math.Max(0,60-Math.Abs(184-y)/3);
                Box(0,y,480,1,0x0d1021+k*0x010102);
            }
            for(int i=0;i<320;i++)
            {
                int x=rng.Next(480),y=rng.Next(180);
                Box(x,y,1,1,0xffead2,rng.Next(30,180));
                if(i%16==0){Box(x-1,y,3,1,Gold,95);Box(x,y-1,1,3,Gold,95);}
            }
            Glow(246,84,78,0xb5a3ff);
            for(int k=0;k<72;k++)
            {
                V v=new V(48,0).Turn(k*.08726646f);
                int x=246+(int)v.X,y=84+(int)v.Y;
                if(k%9==0) Inlay(x,y,3,Gold,186);
                else Box(x,y,2,1,Gold,124);
            }
            Oval(246,84,36,36,0xffdca7);
            Oval(246,84,34,34,0xffedcb);
            for(int i=0;i<32;i++)
                Oval(rng.Next(480),rng.Next(90,196),rng.Next(10,65),rng.Next(1,5),0xd2b4f4,32);
            for(int layer=0;layer<3;layer++)
            for(int x=-10;x<500;x+=2)
            {
                int y=148+layer*19+(int)(13*Math.Sin(.046*x+layer)+8*Math.Cos(.08*x))+rng.Next(3);
                Box(x,y,2,150,0x363557-layer*0x08080c);
            }
            void Spire(int x,int y,int r,int height,int col)
            {
                Box(x-r,y,r*2,height,col);
                Box(x+1,y,r-2,height,Ink,88);
                for(int i=0;i<=r+4;i++) Box(x-i,y-3*(r+4-i),2*i+1,3,col);
                Box(x,y-3*r-22,1,21,col);
                for(int j=0;j<height-8;j+=15)
                {
                    Box(x-r-2,y+j,r*2+4,2,0x181933);
                    for(int u=-r+2;u<r;u+=4) Box(x+u,y+j+5,2,6,j==0?Gold:0xae8ebc,185);
                }
            }
            Spire(242,100,10,105,0x333153);
            Spire(223,132,6,85,0x24243e);
            Spire(258,125,7,92,0x24243e);
            Glow(242,48,16,Gold);
            Box(241,44,3,9,Gold);
            Box(238,47,9,2,0xfffcee);
            for(int row=0;row<4;row++)
            {
                int col=0x2b2943-row*0x08080b;
                for(int x=-15;x<510;)
                {
                    int w=rng.Next(17,31),y=184+row*22+rng.Next(-10,13);
                    Box(x,y,w-1,68,col);
                    Box(x+3,y-12,3,13,col);
                    for(int j=0;j<=w/2+2;j++)
                    {
                        Box(x+w/2-j,y-w/2+j,2*j+1,1,col);
                        Box(x+w/2-j,y-w/2+j,1,1,0xac85ba,105);
                    }
                    for(int u=4;u<w-3;u+=6)
                    for(int k=3;k<22;k+=9)
                    {
                        if(rng.Next(3)==0)continue;
                        Box(x+u,y+k,3,4,0xffad58,rng.Next(42,192));
                        Box(x+u,y+k+1,1,2,Gold,140);
                    }
                    x+=w;
                }
                if(row<3) for(int j=0;j<9;j++)
                    Oval(rng.Next(480),200+row*22+rng.Next(12),rng.Next(25,62),4,0xc8afea,24);
            }
            for(int y=282;y<300;y++) Box(0,y,480,1,Ink,90+(y-282)*9);
            for(int x=0;x<201;x++)
            {
                int a=Math.Min(135,(201-x)*2);
                Box(x,0,1,300,Ink,a);
                Box(479-x,0,1,300,Ink,a);
            }
            for(int s=0;s<2;s++)
            {
                int x=s==0?6:473;
                Box(x,5,1,290,Gold,110);
                for(int j=0;j<7;j++)
                {
                    int y=14+j*45;
                    Inlay(x,y,4,Ink,255);
                    Inlay(x,y,3,Gold,212);
                }
                for(int j=0;j<5;j++)
                {
                    int u=240+(s==0?-1:1)*(21+j*19);
                    int h=17+((j*7)%4)*7;
                    Box(u,0,1,h,0x8a6b69,165);
                    Inlay(u,h,4,Gold,176);
                    Inlay(u,h,2,Mint,214);
                }
            }
            Glow(242,225,46,0xff913a);
        }
    }
}
