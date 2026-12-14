using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        static readonly int[] Fur={0xff885b,0xde75eb,0xffbb45,0x62e9d6,0xf76162,0xd99c65,0x9079f3,0,0xff92c4,0xffcd6a};
        static readonly int[] Mantle={0x91c658,0xa888f4,0x4ccacb,0xf36942,0xe3d8b4,0xf583a0,0x818aff,0xffcc60,0xae72e0};

        static void Iris(Pen b,float y,int c)
        {
            b.D(0,y,6.7f,5.8f,Milk,1.1f);
            b.D(.2f,y,4.6f,5,c,.7f);
            b.D(.2f,y,2.4f,4,Line);
            b.D(-1.2f,y-2,1.35f,1.35f,Paper);
            b.D(1.8f,y+1,.65f,.65f,Paper);
        }

        void Creature(Enemy e,int x,int y,int frame,bool hit)
        {
            Monster k=e.Kind;
            int c=hit?Paper:Fur[(int)k],shade=Mix(c,0x541b46,134);
            float f=StepOffset[frame];
            var b=At(x,y);
            for(int s=-1;s<=1;s+=2)
            {
                var a=At(x,y,1,s<0);
                if(k==Monster.Moth || k==Monster.Dancer)
                {
                    a.M(2,-2).C(9,-14+f*2,17,-11+f*2,10,-1+f).Q(14,8+f,4,5).F(c,1.3f);
                    a.D(8,-4+f*1.4f,1.7f,2.2f,Milk);
                    a.M(5,2).Q(10,-1+f,11,-1+f).S(shade,.8f);
                    a.M(2,-4).Q(2,-10,5,-10+f).S(Line,1.1f);
                    a.D(5,-10+f,1.4f,1.4f,Gold,.6f);
                }
                else if(k==Monster.Beetle)
                {
                    for(int i=-1;i<2;i++) a.M(5,i*4).Q(10,i*5-3,10,i*5+1+f*s).S(Line,2);
                    a.M(3,-3).Q(3,-9,10,-10).Q(7,-8,8,-4).F(Milk,1);
                }
                else if(k==Monster.Totem || k==Monster.Spore)
                    a.D(4,7+f*s*.6f,2.8f,2.4f,shade,1.2f);
                else if(k==Monster.Eye || k==Monster.Shade)
                    a.M(5,-1).Q(10,-8+f,13,-7+f).Q(11,-2+f,13,1+f).Q(9,-1+f,8,4).L(4,3).F(shade);
            }
            if(k==Monster.Wisp || k==Monster.Shade)
            {
                b.M(-8,0).Q(-8,-4,-4,-8).L(-4,-4).Q(2,-7,1+f,-13)
                    .Q(8,-8,6,-4).L(8,-6).C(13,11,-9,11,-8,0).F(c,1.35f);
                b.M(-6,2).Q(-7,-2,-3,-4).Q(-6,1,-3,4).F(Milk,0);
            }
            else if(k==Monster.Totem || k==Monster.Chime)
            {
                if(k==Monster.Chime)
                {
                    b.D(0,-8,3,3,Gold,1.2f);
                    b.D(f,7,2.6f,2.6f,0xff6359,1);
                    b.M(-10,5).C(-6,1,-11,-7,0,-7).C(11,-7,6,1,10,5).Q(0,9,-10,5).F(c,1.4f);
                    b.M(-7,4).Q(0,6,7,4).S(shade,1.3f);
                }
                else
                {
                    b.Round(-8,-7,16,14,3,c,1.5f);
                    b.Round(-10,-9,20,5,2,shade,1.4f);
                    b.Star(0,-6,4,Gold);
                }
            }
            else
            {
                float w=k==Monster.Moth || k==Monster.Dancer?5.8f:8;
                b.D(0,0,w,7.7f,k==Monster.Spore?Milk:c,1.4f);
                b.D(-3,-4,1.75f,1,Paper);
            }
            if(k==Monster.Eye) { Iris(b,.2f,0xe53769); return; }
            if(k==Monster.Spore)
            {
                b.M(-10,-2).C(-10,-13,7+f,-16,10,-2).Q(10,2,4,0).Q(0,2,-4,0).Q(-10,2,-10,-2).F(c,1.3f);
                b.D(-4,-6,2.6f,2.1f,Milk);
                b.D(4,-4,1.5f,1.6f,Milk);
            }
            if(k==Monster.Beetle) b.D(0,2,7.3f,5.7f,shade,.8f);
            float ey=k==Monster.Spore?3:k==Monster.Chime?0:1;
            for(int s=-1;s<=1;s+=2)
            {
                CharmEye(b,s*2.8f,ey,shade,false);
                if(k!=Monster.Spore && k!=Monster.Moth)
                    b.M(s*1.25f,ey-1).L(s*4.7f,ey-3).S(Line,1.4f);
            }
            b.M(-1,ey+2).L(1,ey+2).L(.1f,ey+4).F(Paper,.65f);
        }

        void Awaken(Region area,int x,int y,float elapsed)
        {
            float radius=18+Math.Min(1,elapsed*1.4f)*11;
            for(int j=0;j<10;j++)
            {
                V p=new V(radius+j%2*4,0).Turn(j*.62832f+(Calm?0:elapsed*1.2f));
                At(x+p.X,y+p.Y).Star(0,0,j%2==0?4:2,j%2==0?Gold:Mantle[(int)area]);
            }
        }

        void Guardian(Game game,int x,int y,int frame,bool hit,bool phase)
        {
            bool patrol=game.Here.Kind==RoomKind.Sentinel,night=game.Here.Kind==RoomKind.Eclipse;
            int id=night?9:patrol?10+game.Floor-1:(int)game.Location;
            int c=hit?Paper:patrol?PatrolColors[game.Floor-1]:night?0xd86eae:Mantle[id];
            int shadow=Mix(c,0x3c1649,149),trim=phase?0xff655d:Gold;
            float f=StepOffset[frame],z=patrol?.87f:1;
            var b=At(x,y,z);
            if(id==5 || id==13)
                for(int i=0;i<9;i++)
                {
                    V d=new V(17,0).Turn(.69813f*i+f*.06f);
                    b.D(d.X,d.Y,8,8,i%2==0?c:shadow,1.7f);
                    b.D(d.X-2,d.Y-3,2.5f,1.4f,Milk);
                }
            for(int s=-1;s<=1;s+=2)
            {
                var a=At(x,y,z,s<0);
                switch(id)
                {
                    case 0: case 10:
                        a.M(6,-9).Q(15,-23,12,-29).Q(17,-27,16,-20).Q(22,-20,23,-25)
                            .Q(26,-15,18,-15).Q(21,-12,25,-13).Q(22,-7,14,-11).L(10,-4).F(0xad6550,1.8f);
                        a.M(4,-9).C(4,-18,8,-20,10,-20).Q(12,-14,4,-9).F(c);
                        a.D(14,-6,6,6,c,1.6f);
                        a.D(14,-6,3.5f,3.5f,shadow);
                        break;
                    case 1: case 9:
                        for(int j=0;j<4;j++)
                        {
                            float u=24-j*1.3f,v=j*9-16+s*f;
                            a.M(9,j*4-7).Q(u,v-6,u+2,v).L(u+5,v+10).L(u-1,v+2).L(11,j*4-3).F(shadow,1.5f);
                            a.D(u,v,2.5f,2.5f,c,1);
                        }
                        if(id==1) a.M(8,-5).L(16,-24+f).L(21,-16).L(14,1).F(c,1.5f);
                        break;
                    case 2: case 6: case 7: case 11:
                        for(int j=0;j<3;j++)
                            a.M(8,2+j*3).Q(14,3+j*4,31-j*3,-17+f+j*11)
                                .Q(28-j*3,7+f+j*6,11,9+j*2).F(id==7?Milk:j%2==0?c:shadow,1.6f);
                        break;
                    case 3: case 12: case 8:
                        a.M(7,-9).Q(24,-11,21,-26+f).Q(32,-12,14,-1).F(id==8?shadow:Gold,1.6f);
                        a.Round(12,-3+f,12,17,4,shadow,2);
                        a.Round(15,1+f,6,5,1,trim,.7f);
                        break;
                    case 4: case 14:
                        a.M(0,-16).L(16,-24).L(21,-5).L(25,16).Q(10,11,0,19).F(shadow,1.8f);
                        a.Star(19,-14+f,7,Gold);
                        break;
                }
                a.D(9,13+s*f,6,4.5f,shadow,1.7f);
            }
            b.D(0,0,17.7f,16.8f,shadow,2);
            b.D(-.4f,-2,16.6f,14.5f,c);
            b.M(-14,-7).Q(-10,-15,1,-15).Q(-10,-12,-14,-7).F(Milk,0);
            if(id==2 || id==6) Iris(At(x,y,1.87f),.4f,id==6?0xe64a92:0x20babc);
            else
            {
                b.D(0,2,14,10.6f,id==0||id==4||id==5?Milk:Line,1.35f);
                for(int s=-1;s<=1;s+=2)
                {
                    b.D(6*s,2,3.5f,4.2f,Line);
                    b.D(6*s,2,2.3f,3.5f,trim);
                    b.D(6*s-.7f,.8f,1.1f,1.1f,Paper);
                    b.M(s*2,-.8f).L(s*11,-4).S(Line,2.4f);
                    b.M(s*5,8).L(s*1.8f,8).L(s*3.2f,12).F(Paper,.9f);
                    if(id==1 || id==9) b.D(10*s,-8,2,2,trim,.9f);
                }
                b.M(-5,7).Q(0,9,5,7).S(Line,1.3f);
            }
            if(id==7 || id==4)
            {
                b.D(0,-21,12,4,Gold,1.3f);
                b.D(0,-21,8,1.5f,shadow);
            }
            if(id==8 || id==5 || id==9 || phase)
                b.M(-9,-12).L(-12,-22).L(-5,-18).L(0,-26).L(5,-18).L(12,-22).L(9,-12).Q(0,-15,-9,-12).F(Gold,1.7f);
            b.D(0,-13,5,5,shadow,1);
            b.Star(0,-13,4.2f,trim);
        }
    }
}
