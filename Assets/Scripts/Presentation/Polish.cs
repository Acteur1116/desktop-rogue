using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        void ContactArt(Game g)
        {
            foreach(var mark in g.Impacts)
            {
                int x=(int)mark.pos.X,y=(int)mark.pos.Y;
                if(!mark.killed)
                {
                    float t=(g.Time-mark.start)/.12f;
                    for(int i=-2;i<=2;i++)
                    {
                        var v=mark.axis.Turn(i*.66f);
                        int d=(int)((5+12*t)*(i%2==0?1:.7f));
                        for(int j=d-3;j<=d;j++)
                            Box(x+(int)(v.X*j),y+(int)(v.Y*j),2,1,mark.tint,Calm?100:215);
                    }
                    continue;
                }
                int frame=Math.Min(5,(int)((g.Time-mark.start)*18));
                int radius=7-frame;
                Oval(x,y+6,radius+2,2,Ink,110);
                Inlay(x,y-frame,radius,0x502149,195);
                Inlay(x,y-frame,Math.Max(1,radius-2),mark.tint,180);
                for(int j=0;j<9;j++)
                {
                    V v=new V(5+frame*(j%3+2),0).Turn(j*.69813f);
                    int u=x+(int)v.X,w=y+(int)v.Y-3*frame+frame*frame/2;
                    int size=frame<3?3:2;
                    Box(u-1,w-1,size+2,size+2,Ink,160);
                    Box(u,w,size,size,j%3==0?Gold:mark.tint,235-frame*26);
                }
            }
        }

        void Bezel(int x,int y,int w,int h,int tint)
        {
            Box(x-2,y-2,w+4,h+6,0x070915,230);
            Box(x,y,w,h,tint,160);
            Box(x+1,y+1,w-2,h-2,0x141b2d);
            Box(x+4,y+4,w-8,h-8,tint,16);
            Box(x+8,y+5,w-16,1,tint,66);
            for(int dx=0;dx<=1;dx++)
            for(int dy=0;dy<=1;dy++)
            {
                int u=x+dx*(w-1),v=y+dy*(h-1);
                Box(u-dx*13,v,14,1,Gold);
                Box(u,v-dy*13,1,14,Gold);
                Inlay(u,v,4,Ink,255);
                Inlay(u,v,3,tint,255);
                Box(u-1,v-1,2,2,0xffefbe);
            }
        }

        void Ledger(Game g,int page)
        {
            Bezel(10,12,218,254,0x78b4c1);
            Bezel(236,12,234,254,Gold);
            Box(243,42,220,19,0x302637);
            Icon((int)g.Active,true,253,52);
            int skip=page*Game.BagRows,line=0;
            for(int id=0;id<g.Inventory.Length && line<Game.BagRows;id++)
            {
                if(g.Inventory[id]==0 || skip-->0) continue;
                var item=Catalog.Items[id];
                int y=71+10*line++;
                Box(243,y-5,220,10,line%2==1?0x20283a:0x161c2e);
                Box(244,y-4,2,8,item.Tint);
                Icon(id,false,253,y);
            }
            Box(245,235,215,1,Gold,70);
        }

        void Outcome(Game g,int hue)
        {
            Bezel(28,32,424,228,hue);
            Box(48,143,384,35,hue,14);
            Box(48,227,384,1,hue,84);
            for(int i=0;i<5;i++)
            {
                int x=172+i*34;
                int c=i<g.Floor?hue:0x414559;
                if(i!=4) Box(x,45,34,1,c,128);
                Inlay(x,45,4,Ink,255);
                Inlay(x,45,3,c,255);
            }
            for(int side=-1;side<=1;side+=2)
            {
                for(int j=0;j<18;j++)
                {
                    int x=240+side*(40+j*6);
                    int y=76+(int)(Math.Sin(j*.42f)*4);
                    Box(x,y,4,1,hue,154);
                    if(j%6==0) Inlay(x,y,3,hue,200);
                }
            }
        }

        void ShopRug()
        {
            Box(62,137,356,58,Ink,128);
            Box(65,139,350,52,0x662e47,210);
            for(int i=0;i<2;i++)
            {
                int y=143+i*43;
                Box(66,y,348,1,Gold,161);
                for(int j=0;j<43;j++)
                {
                    Box(69+j*8,y-2,2,5,Gold,144);
                    Box(68+j*8,y,4,1,Gold,158);
                }
            }
            for(int j=0;j<3;j++)
            {
                int x=90+j*150;
                Inlay(x,166,18,Gold,58);
                Inlay(x,166,16,Ink,120);
            }
            for(int i=0;i<17;i++)
            {
                Box(58,140+i*3,7,1,Gold,143);
                Box(415,140+i*3,7,1,Gold,143);
            }
        }
    }
}
