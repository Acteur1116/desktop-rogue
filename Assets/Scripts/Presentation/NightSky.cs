using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        // A transparent cutout for the loading screen and the travelling lights.
        internal static uint[] Emblem(bool star)
        {
            var v=new PixelScene();
            v.pitch=120; v.rows=156;
            v.pixels=new uint[v.pitch*v.rows];
            if(star) v.At(60,78).Star(0,0,58,Paper);
            else Lantern(v.At(60,88,14),0,0);
            return v.pixels;
        }

        public void NightSky()
        {
            var rng=new Random(71);
            for(int y=0;y<rows;y++)
            {
                float t=(float)y/rows;
                int tint=t<.6f?Mix(0x1d1939,0x99639a,(int)(t*425)):Mix(0x99639a,0xf89478,(int)((t-.6f)*637));
                SpanRow(y,0,pitch,Pack(tint),255);
            }
            for(int i=0;i<190;i++)
            {
                int x=rng.Next(480),y=rng.Next(170);
                var a=At(x,y);
                if(i%7==0) a.Star(0,0,rng.Next(2,5),Milk);
                else a.D(0,0,.64f,.64f,Paper,0,Line,rng.Next(74,201));
            }
            Glow(243,76,79,0xffcb89);
            var moon=At(246,73);
            moon.M(12,-34).C(-49,-46,-56,46,1,37).Q(27,35,35,5)
                .C(6,24,-23,-15,12,-34).F(0xffcf83,1.45f);
            moon.M(7,-33).C(-46,-37,-47,36,1,34).Q(21,32,30,14)
                .C(2,26,-24,-15,7,-33).F(0xffefbc,0);
            moon.Star(19,-11,10,Gold);
            moon.Star(4,-3,4,Milk);
            moon.D(-26,0,3,5,0xf4ce94);
            moon.D(-22,8,2,2,0xf4ce94);
            for(int i=0;i<18;i++)
            {
                var a=At(rng.Next(480),rng.Next(108,181),rng.Next(6,15)*.1f);
                a.M(-61,0).Q(-55,-8,-32,-7).Q(-15,-29,2,-13).Q(20,-18,24,-6)
                    .Q(41,-7,47,-1).Q(20,5,-61,0).F(0xffbdaf,0,Line,64);
            }
            for(int layer=0;layer<2;layer++)
            for(int x=-13;x<520;x+=rng.Next(24,47))
            {
                int y=120+layer*42+rng.Next(35),c=layer==0?0x624779:0x47355f;
                var a=At(x,y);
                a.Round(-15,0,30,115,2,c,0);
                a.M(-22,4).Q(-7,-12,5,-36).Q(6,-8,22,4).Q(0,0,-22,4).F(c,0);
                a.D(5,-36,2,2,c);
                for(int j=0;j<6;j++)
                    if(rng.Next(3)!=0) a.Round(j%2*12-8,9+14*(j/2),4,8,2,layer==1?0xfba568:0xc78190,0);
            }
            var p=At(0,0);
            p.M(0,140).Q(115,181,203,210).Q(255,223,480,144).L(480,300).L(0,300).F(0x2c2244,2);
            p.M(0,215).Q(154,226,190,221).Q(240,200,320,226).L(480,196).L(480,300).L(0,300).F(0x1e1933,2);
            p.D(240,229,59,11,0x644050);
            p.D(240,224,43,6,0x382538);
            Glow(258,209,70,0xff944a);
            Traveller(Hero.Lantern,236,201,3.13f,new V(.25f,.12f),0,null);
            for(int s=-1;s<=1;s+=2)
            {
                var a=At(240+s*70,269,1.6f,s>0);
                a.M(-1,9).Q(2,-19,14,-33).Q(7,-5,12,3).F(0x376069);
                for(int j=0;j<6;j++)
                    Leaf(a,j*4-11,j*2-6,(j%2==0?1:-1)*(10+j),j%2==0?0x3f8081:0x275261);
                a.M(3,2).Q(8,-7,5,-16).L(11,-16).L(13,2).F(Milk);
                a.M(-4,-13).C(-4,-29,17,-30,20,-15).Q(15,-11,-4,-13).F(0xcc5257);
                a.D(3,-19,2,2,Milk);
                a.D(11,-21,3,2,Milk);
                a.D(15,-16,1.5f,1.2f,Milk);
                for(int i=0;i<15;i++)
                {
                    var twig=At(240+s*(44+i*15),-1,2.3f,i%2==0,2);
                    Leaf(twig,0,0,13,0x221930);
                    Leaf(twig,0,-rng.Next(4,13),-7,0x30233e);
                }
            }
        }
    }
}
