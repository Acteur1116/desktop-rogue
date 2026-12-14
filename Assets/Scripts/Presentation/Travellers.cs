using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        static readonly int[] Coat={0xffdc96,0x5adab4,0xf07a4c,0x9571d0,0x9fdbf1,0xe77fa8};
        static readonly int[] Hair={0x934537,0x1f5158,0x7f3d35,0x4a356c,0x5078be,0x8b4169};
        static readonly int[] Cadence={9,13,7,8,10,11};
        static readonly int[] StepOffset={-2,0,2,1};
        internal static float StepPreviewTime(Hero hero,int frame) => (frame+.1f)/Cadence[(int)hero];

        static void CharmEye(Pen b,float x,float y,int hue,bool closed)
        {
            if(closed) { b.M(x-1.5f,y+.4f).Q(x,y-1.7f,x+1.5f,y+.3f).S(Line,.85f); return; }
            b.D(x,y,1.52f,2.12f,Line);
            b.D(x+.12f,y+.9f,1,.8f,hue);
            b.D(x-.42f,y-.75f,.56f,.62f,Paper);
            b.D(x+.54f,y+.35f,.25f,.25f,Milk);
        }

        static void Lantern(Pen b,float x,float y)
        {
            b.M(x-1.6f,y-3).C(x-2,y-7,x+2,y-7,x+1.6f,y-3).S(Line,.9f);
            b.Round(x-3.4f,y-3.8f,6.8f,8,2,0xaf543c,1.05f);
            b.Round(x-2.5f,y-2.4f,5,5.3f,1.2f,0xff9e33,.5f);
            b.M(x,y-2).Q(x+3,y+2,x,y+2.6f).Q(x-2.9f,y+2,x,y-2).F(0xfff8a9,0);
            b.M(x-3.5f,y-2.5f).Q(x,y-3.4f,x+3.5f,y-2.5f).S(0xffcd65,.85f);
            b.D(x,y+3.5f,1.7f,.5f,Gold);
        }

        void Portrait(Hero hero,int x,int y,int z,V aim) =>
            Traveller(hero,x,y+4*z,z*1.2f,aim,0,null);

        void HeroFrame(Game g,int x,int y,int frame)
        {
            V dir=g.Look.Squared>0?g.Look:g.Aim;
            Traveller(g.Character,x,y,1.23f,dir,frame,g);
        }

        void Traveller(Hero hero,float x,float y,float z,V aim,int frame,Game g)
        {
            int i=(int)hero;
            float sway=StepOffset[frame%4]*.5f;
            bool walk=g!=null && g.Walking,back=aim.Y<-.45f;
            float step=walk?sway:0,rise=walk?-Math.Abs(step)*1.2f:sway*.46f;
            bool hurt=g!=null && g.Flinch>.1f;
            if(hurt) rise+=1.1f;
            int coat=Coat[i],hair=Hair[i],rim=Mix(coat,Paper,100),shadow=Mix(hair,Line,66);
            int scarf=i==0?0x34bfae:i==1?0xffc456:i==2?0x61d2c2:i==3?0xff8e69:i==4?0x5061ad:0xffd264;
            float turn=Math.Abs(aim.X),reach=g==null?0:g.Recoil;
            var b=At(x,y+rise*z,z,aim.X<0);
            b.M(-3,1).C(-8,2,-10,5+step,-13,2+sway).Q(-13,7+step,-10,6)
                .Q(-11,7,-11,8).Q(-6,7,-3,3).F(scarf,1);
            b.M(-10,4+sway).L(-9,6+sway).S(Milk,.65f);
            for(int s=-1;s<=1;s+=2)
            {
                float u=s*2.7f+step*1.3f,v=6.2f-step*s;
                b.D(u,v,2.05f,2.25f,shadow,1);
                b.M(u-1,v+.7f).Q(u,v+1.3f,u+1,v+.7f).S(0xbc8276,.55f);
            }
            b.M(-4,0).Q(-6,3,-5,5).Q(0,7,5.4f,5).L(4,0).F(hair,1.2f);
            b.M(-3,1).L(-3.8f,4.4f).Q(-1,6,2.6f,5).L(2,1).F(coat,0);
            b.M(-5,0).Q(0,3.8f,5,0).Q(6,4,1,4).Q(-5,4,-5,0).F(scarf,.85f);
            b.D(.3f,3.2f,1.2f,1.2f,Gold,.58f);
            b.D(0,2.8f,.38f,.38f,Paper);
            b.D(-5.6f,3.2f+step,1.7f,1.8f,coat,.9f);
            // Each hood has a distinct top line, even in a back view.
            if(i==5 || i==1)
                for(int s=-1;s<=1;s+=2)
                {
                    var a=At(x,y+rise*z,z,s<0);
                    if(i==5)
                    {
                        a.D(8,-12,4.4f,4.6f,hair,1.15f);
                        a.M(5.6f,-14).Q(10,-18,11.3f,-11).Q(9,-13.8f,6,-12).F(coat,0);
                        a.M(7,-8).Q(11,-4,11,3+sway).S(Line,2.2f);
                        a.M(7,-8).Q(11,-4,11,3+sway).S(coat,1.25f);
                        a.D(11,3+sway,1.35f,1.35f,Gold,.7f);
                    }
                    else
                    {
                        a.M(4,-8).Q(10,-10,13,-14).Q(14,-9,10,-7)
                            .L(12,-7).Q(10,-3,6,-4).F(Milk,1.1f);
                        a.M(6,-6).L(11,-10).S(0x4da989,.9f);
                    }
                }
            if(i==0)
                for(int s=-1;s<=1;s+=2)
                {
                    var a=At(x,y+rise*z,z,s<0);
                    a.M(2.6f,-11).Q(6,-16.5f+sway,8.8f,-17+sway).Q(10,-13,9,-6).F(0xffe3a9,1.3f);
                    a.M(5,-11).L(8,-14.4f+sway).L(8.2f,-9).F(0xe88667,0);
                }
            int hood=i==0?0xffe4ad:i==5?0xb84e79:coat;
            b.M(-9,-5).C(-10,-11,-5.5f,-13.8f,0,-13.8f).C(7,-14,10,-9,9.5f,-4)
                .Q(9.4f,1.4f,5.7f,1.9f).Q(.3f,3.7f,-6,1.8f).Q(-9.1f,1,-9,-5).F(hood,1.3f);
            b.M(-8.2f,-6).Q(-7.6f,-12,0,-12.8f).Q(-6,-11,-7,-4).F(Mix(hood,Paper,135),0);
            b.M(7,-10).Q(12,-1,4,1.5f).Q(7,-1,7,-10).F(shadow,0,Line,116);
            if(!back)
            {
                float u=1.45f*turn,v=aim.Y*.8f;
                var f=At(x+(aim.X<0?-u:u)*z,y+(rise+v)*z,z,aim.X<0);
                f.D(0,-4,7.45f,5.85f,shadow,.55f);
                f.D(.1f,-3.3f,6.96f,4.94f,i==2?0xe6996a:0xffd4ac,.65f);
                f.M(-6.6f,-4).Q(-7,-9,0,-9).Q(6.4f,-9,6.8f,-5)
                    .Q(4,-5,2.8f,-7.2f).Q(2,-5.8f,-1.7f,-5.2f).L(-1,-7).Q(-4,-4.6f,-6.6f,-4).F(hair,.66f);
                f.M(-4.6f,-7).Q(-3.2f,-7.8f,-2.1f,-7.7f).S(rim,.5f);
                for(int s=-1;s<=1;s+=2)
                {
                    f.D(4.85f*s,-1.8f,1.48f,.78f,0xf38d81);
                    CharmEye(f,3.24f*s+.32f*turn,-3.55f,Mix(scarf,Line,88),hurt);
                }
                if(hurt) f.D(.2f,-1.1f,.8f,1,Line);
                else f.M(-.7f,-1.3f).Q(0,-.2f,.95f,-1.33f).S(Line,.56f);
            }
            else
            {
                b.M(0,-13).Q(-4,-6,0,1).S(shadow,.7f);
                b.M(-6,.3f).Q(0,1.9f,6,.2f).S(rim,.84f);
                b.D(0,-5,2.6f,2.6f,hair,.7f);
                b.Star(0,-5,2,Milk);
                if(turn>.3f) CharmEye(b,7.9f,-4,scarf,hurt);
            }
            switch(hero)
            {
                case Hero.Lantern:
                    b.M(-2,-11).Q(0,-13,2,-11).L(0,-9).F(0xeb7753,.7f);
                    break;
                case Hero.Falcon:
                    b.M(-7,-10).Q(-10,-15,-7,-18).Q(-6,-15,-3,-15).Q(-2,-18,2,-18)
                        .Q(1,-13,6,-12).L(0,-9).F(coat,1);
                    b.M(-1,-10).Q(-5,-13,-5,-15).S(Milk,.8f);
                    b.M(-2,-10).L(2,-10).L(.1f,-7.9f).F(Gold,.66f);
                    break;
                case Hero.Bulwark:
                    for(int s=-1;s<=1;s+=2)
                    {
                        var a=At(x,y+rise*z,z,s<0);
                        a.M(6,-10).Q(12,-11,12,-16).Q(15,-9,9,-6).F(0xffdfa2,1);
                        a.D(8.8f,-4,2.05f,3.9f,0x87403a,1);
                        a.D(9,-4,1.1f,1.1f,Gold);
                    }
                    b.M(-9,-8).Q(-1,-10,9,-8).L(9,-10).Q(0,-13,-9,-10).F(hair,.82f);
                    b.Round(-1.4f,-14,3,6.8f,1,0xffb259,.8f);
                    break;
                case Hero.Oracle:
                    b.M(-10,-9).Q(-7,-11,-5,-16).Q(-3,-21,1,-18)
                        .Q(5,-14,6,-15).L(4,-13).L(9,-9).F(0x744aab,1.1f);
                    b.M(-7,-11).L(-5,-14).Q(2,-12,5,-13).L(7,-10).F(0xe7775b,.6f);
                    b.M(-13,-7).C(-13,-12,5,-13,12,-8).Q(10,-6,5,-8)
                        .Q(-1,-10,-8,-7).Q(-11,-6,-13,-7).F(coat,1.1f);
                    b.Star(-3,-12,2.7f,Gold);
                    break;
                case Hero.Frost:
                    for(int s=-1;s<=1;s+=2)
                    {
                        b.M(2*s,-11).L(8*s,-16).L(9*s,-12).L(6*s,-9).F(0x70cdf3,.85f);
                        b.M(4*s,-11).L(8*s,-15).S(Paper,.7f);
                    }
                    b.M(0,-18).L(3,-13).L(0,-9).L(-3,-13).F(0x50b6e8,.9f);
                    b.M(0,-16).L(0,-11).L(-2,-13).F(Paper,0);
                    break;
                case Hero.Weaver:
                    b.M(-9,-8).Q(-2,-16,9,-8).Q(2,-12,-9,-8).F(0xffb3bc,.6f);
                    b.D(-6,-10,2,2,Gold,.6f);
                    b.Star(-6,-10,1.6f,Paper);
                    break;
            }
            float hx=8+turn+reach*2,hy=2+aim.Y*4-step;
            b.M(3,3).Q(6,6,hx,hy).S(Line,3.9f);
            b.M(3,3).Q(6,6,hx,hy).S(coat,2.3f);
            if(i==0) Lantern(b,hx+1,hy+1);
            else if(i==2)
            {
                b.M(hx-4,hy-3).Q(hx,hy-5,hx+4,hy-3).Q(hx+5,hy+3,hx,hy+6)
                    .Q(hx-5,hy+4,hx-4,hy-3).F(hair,1.15f);
                b.Star(hx,hy+1,3.4f,Gold);
            }
            else
            {
                b.M(hx-.7f,hy+3).L(hx+1,hy-3).S(Line,1.7f);
                b.D(hx+1,hy-3,2.7f,2.8f,coat,.9f);
                b.Star(hx+.6f,hy-3.5f,2,Milk);
            }
        }
    }
}
