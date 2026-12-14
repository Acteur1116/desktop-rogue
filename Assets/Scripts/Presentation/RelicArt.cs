using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        internal void Icon(int id,bool charm,int x,int y,int scale=1)
        {
            Stamp((charm?Art.charms:Art.relics)[id],x,y,10*scale,10*scale);
        }

        void Wear(Game g,int x,int y,int side)
        {
            var a=At(x,y,1,side<0);
            if(g.Count(Relic.Mail)+g.Count(Relic.Shell)>0)
                for(int s=-1;s<=1;s+=2)
                {
                    a.D(s*6,3,3.3f,2.8f,0x7699bc,1);
                    a.Star(s*6,2,2,Milk);
                }
            if(g.Count(Relic.Feather)+g.Count(Relic.Quill)>0)
                Leaf(a,6,-8,8,g.Count(Relic.Quill)>0?0x9390ef:0x85edc8);
            if(g.Count(Relic.Crown)+g.Count(Relic.Spine)>0)
            {
                int hue=g.Count(Relic.Crown)>0?Gold:0xe49391;
                a.M(-5,-14).L(-7,-21).L(-3,-18).L(0,-23).L(3,-18).L(7,-21).L(5,-14).Q(0,-15,-5,-14).F(hue);
                a.D(0,-17,1.4f,1.7f,0xc93e64,.7f);
            }
            if(g.Count(Relic.Halo)>0)
            {
                a.D(0,-25,10,3,Gold,1);
                a.D(0,-25,7,1.3f,0x6c4d7c);
                a.Star(-6,-26,2.7f,Paper);
            }
            int gem=g.EmberMist?0xff8142:g.IceMirror?0x7cebff:g.TwinArc?0xc29bff:
                g.Count(Relic.Ruby)>0?0xff5766:0;
            if(gem!=0) Inlay(x,y+2,3,gem,255);
        }

        void Motes(Game g)
        {
            int tint=g.Area.Accent;
            for(int i=0;i<18;i++)
            {
                int t=(int)(g.Time*13)+i*33;
                int x=g.Here.Left+12+(i*93+g.Here.Seed%43)%(2*g.Here.HalfW-24);
                int y=g.Here.Bottom-10-(t%(2*g.Here.HalfH-20));
                x+=(int)(5*Math.Sin(i+g.Time*1.7));
                if(!g.Here.Inside(new V(x,y),8)) continue;
                int a=Calm?75:90+(int)(53*Math.Sin(g.Time*2+i));
                Box(x,y,1,2,tint,a);
                if(i%3==0) Box(x-1,y+1,3,1,tint,a);
            }
            if(!Calm && g.Recoil>0)
            {
                V muzzle=g.Player+g.Facing*14;
                Glow((int)muzzle.X,(int)muzzle.Y,10+(int)(g.Recoil*14),g.Stats.Color);
            }
        }
    }
}
