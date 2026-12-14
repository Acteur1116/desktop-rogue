using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        static readonly string[] WeaverMask={
            "    g         g    ",
            "   gg    w    gg   ",
            "   ag   gwg   ga   ",
            "   aag ggwgg gaa   ",
            "   baagbbbbbgaab   ",
            "    bacccacccab    ",
            "   #baccaaaccab#   ",
            "  #bcaaawwwaaacb#  ",
            "  #caawwgggwwaac#  ",
            "  #cabdddwdddbac#  ",
            "  #abddgwwwgddba#  ",
            "   #bdgggwgggdb#   ",
            "   #bdgddwddgdb#   ",
            "    #abddgddba#    ",
            "     #abbbbba#     ",
            "      g#aaa#g      ",
            "      g #g# g      ",
            "         g         "
        };

        void EclipseSprite(int x,int y,int frame,bool hit,bool phase)
        {
            int hue=phase?0xf25b85:0xb983ff;
            int wing=StepOffset[frame];
            Glow(x,y,41,hue);
            for(int side=-1;side<=1;side+=2)
            {
                for(int k=0;k<3;k++)
                {
                    int u=x+side*(25+k*4),v=y-11+k*11+wing*(k+1);
                    for(int i=0;i<16;i++)
                    {
                        int h=i<7?i-4:2-(i-7)*(i-7)/6;
                        Box(u-side*i,v+h,3,7,Ink);
                        Box(u-side*i,v+h+1,2,3,i<5?Gold:hue);
                        Box(u-side*i,v+h+4,2,2,0x63367e);
                    }
                    Inlay(u,v-5,4,Gold,255);
                    Inlay(u,v-5,2,0x522065,255);
                }
                int tx=x+side*11;
                for(int j=0;j<12;j++)
                    Box(tx+(int)(2*Math.Sin(j*.45+frame)),y+9+j,2,2,0xc691ff);
            }
            Sprite(WeaverMask,x,y,hue,0x613369,0xe1c1ff,2,hit);
        }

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
            Box(x-11,y-8,22,16,Ink);
            Box(x-9,y-10,18,3,Ink);
            Box(x-10,y-6,20,12,0x713a32);
            Box(x-9,y-8,18,5,0xc5693b);
            Box(x-8,y-8,16,1,0xffca76);
            Box(x-10,y-2,20,2,Ink);
            for(int i=-7;i<=7;i+=14)
            {
                Box(x+i-1,y-8,3,14,0x85472c);
                Box(x+i-1,y-8,2,13,Gold);
                Box(x+i-1,y+2,2,1,Ink);
            }
            Inlay(x,y-1,5,Ink,255);
            Inlay(x,y-1,4,Gold,255);
            Inlay(x,y-1,3,jewel,255);
            Box(x-1,y-3,1,2,0xfffadd);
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
                    Box(x+s*32-4,py-6,9,13,Ink);
                    Box(x+s*32-3,py-4,7,9,0xf15f53);
                    Box(x+s*32-1,py-4,3,9,Gold);
                }
                for(int j=0;j<14;j++)
                {
                    int w=30+j;
                    Box(x-w-2,117+j,w*2+4,4,Ink);
                    for(int i=-4;i<=4;i++)
                    {
                        int u=x+i*w/4;
                        int c=i%2!=0?0xe8b77e:sign<0?0x9b4862:0x2c8c87;
                        Box(u-w/8,117+j,w/4+1,1,c);
                        if(j==13) Oval(u,131,6,5,c);
                    }
                }
                Box(x-48,129,96,2,Gold);
                Block(x-28,175,56,8,0x995336);
                Box(x-26,176,52,2,Gold);
            }
        }
    }
}
