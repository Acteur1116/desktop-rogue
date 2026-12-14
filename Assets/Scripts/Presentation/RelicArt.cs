using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        // Each byte is a row, top to bottom. Keep the authored silhouette independent of tint.
        static readonly ulong[] RelicArt={
            0x3c7effff7e3c1800UL, // Ruby
            0x070f1e3b76386080UL, // Feather
            0x2442c3c3c3663c00UL, // Moons
            0x081c3e1c08183c3cUL, // Wick
            0x183c7e7e7eff0018UL, // Bell
            0x66666666667e3c00UL, // Magnet
            0x03070d1b3468c080UL, // Needle
            0x183c244266e7ff00UL, // Prism
            0x183c667e3c181800UL, // Frost
            0x18995a7effdb7e3cUL, // Furnace
            0x195a3c5a3c181808UL, // Coin
            0x3c66c3c3c3663c18UL, // Halo
            0x03071f3f7e3c60c0UL, // Quill
            0x0063371e1818183cUL, // Mercy
            0x326c38581c361c38UL, // Venom
            0x103414567e7e3c18UL, // Ember
            0x185a3cffff3c5a18UL, // Ice
            0x0e1c387e0e1c3870UL, // Shock
            0x3c76eddbb76e3c08UL, // Shard
            0x185a3c667e3c5a18UL, // Lens
            0x185abd7e7ebd5a18UL, // Focus
            0x000c1f7efc7c2814UL, // Sprite
            0x06094a3c3c529060UL, // Orbit
            0x04081c183c3c3c7eUL, // Curse
            0x1818ff7e1818183cUL, // Oath
            0x3c7edbffff7e3c66UL, // Hunter
            0x003c7ef7ffff7e00UL, // Heavy
            0x1225499191492512UL, // Echo
            0xc0e0f8fc7e3c0603UL, // Back
            0x03073558a050281cUL, // Snare
            0x080c0e2f6fef7e3cUL, // Long
            0x7e7f3f1e1c183020UL, // Fang
            0x081c5a7e3c187e7eUL, // Cinder
            0x10345a7bdfb67effUL, // Shatter
            0x060709122448e060UL, // Copper
            0x0007336edce7ff00UL, // Tide
            0x2466ffdbff7e7e3cUL, // Shell
            0x0066ffff7e3c1800UL, // Heart
            0x183c667e667e7e3cUL, // Battery
            0x183c7edbdbff7e00UL, // Alms
            0x003c187edbff7e3cUL, // Pack
            0x3c7e81ffdbff817eUL, // Purse
            0x663c183c7e7e7e3cUL, // Cache
            0x66e7ff7e5a7e7e66UL, // Mail
            0x08aafe7e7eff7e00UL, // Spine
            0x3c7efeffddaa5500UL, // Veil
            0x003c1c1c1e3f7f00UL, // Sprint
            0x00003c42815a7e3cUL, // Still
            0x183c427e5a7e423cUL, // Last
            0x184299ff7e667e3cUL, // Crown
        };
        static readonly ulong[] CharmArt={
            0x3c18183c427e7e3cUL, // Bloom
            0x03060d183660d080UL, // Gale
            0x3c7ec3c37e3c1818UL, // Aegis
            0x183cdbe77edb3c18UL, // Nova
            0x185a7e5a7eff3c18UL, // Blizzard
            0x10587e3c7e181818UL, // Wildfire
            0x3c18183c66db7e3cUL, // Miasma
            0x183c7effff7e3c18UL, // Barrier
            0x8142241818244281UL, // Volley
            0x18183cff3c18183cUL, // Cross
            0x003c7e42667e423cUL, // Chain
            0x0018ff7e3c187e00UL, // Forge
            0x183cff5a5aa5187eUL, // Trade
            0x7e423c18183c427eUL, // Clock
            0x0107250f7efefc78UL, // Comet
        };

        internal static ulong IconMask(int id,bool charm) => (charm?CharmArt:RelicArt)[id];

        internal void Icon(int id,bool charm,int x,int y,int scale=1)
        {
            ulong shape=IconMask(id,charm);
            int color=(charm?Catalog.Charms:Catalog.Items)[id].Color;
            int dark=(int)Blend((uint)0x222038,(uint)color,130)&0xffffff;
            int light=(int)Blend((uint)color,0xfff5ce,142)&0xffffff;
            for(int pass=0;pass<2;pass++)
            for(int j=0;j<8;j++)
            for(int i=0;i<8;i++)
            {
                ulong bit=1UL<<(63-j*8-i);
                if((shape&bit)==0) continue;
                int u=x+(i-4)*scale,v=y+(j-4)*scale;
                if(pass==0) { Box(u-1,v-1,scale+2,scale+2,Ink); continue; }
                bool top=j==0 || (shape&(bit<<8))==0;
                bool left=i==0 || (shape&(bit<<1))==0;
                bool baseEdge=j==7 || (shape&(bit>>8))==0;
                int paint=top && left?0xfff9e1:top || left?light:baseEdge || i+j>10?dark:color;
                if(charm && j==2 && !top) paint=Gold;
                Box(u,v,scale,scale,paint);
            }
        }

        void Wear(Game g,int x,int y,int side)
        {
            if(g.Count(Relic.Mail)+g.Count(Relic.Shell)>0)
                for(int s=-1;s<=1;s+=2)
                {
                    int u=x+6*s;
                    Box(u-3,y,7,5,Ink);
                    Box(u-2,y+1,5,3,0x587793);
                    Box(u-2,y+1,4,1,0xd1e4e8);
                    Box(u-1,y+3,2,1,Gold);
                }
            if(g.Count(Relic.Feather)+g.Count(Relic.Quill)>0)
            {
                int hue=g.Count(Relic.Quill)>0?0x9390ef:0x85edc8;
                for(int i=0;i<7;i++)
                {
                    int u=x+side*(6+i/2);
                    Box(u-2,y-8-i,5,3,Ink);
                    Box(u-1,y-8-i,3,2,hue);
                    Box(u,y-8-i,1,1,0xfffee3);
                }
            }
            if(g.Count(Relic.Crown)+g.Count(Relic.Spine)>0)
            {
                int hue=g.Count(Relic.Crown)>0?Gold:0xe49391;
                for(int k=-1;k<=1;k++)
                {
                    Box(x+k*4-2,y-16,5,6,Ink);
                    Box(x+k*4-1,y-15,3,4,hue);
                }
                Box(x-5,y-12,11,2,hue);
                Box(x-1,y-13,3,3,0xa33c73);
                Box(x,y-13,1,1,0xffebdb);
            }
            if(g.Count(Relic.Halo)>0)
            {
                Oval(x,y-19,10,3,0xffd77f,205);
                Oval(x,y-19,8,2,0x553966);
                Box(x-6,y-22,4,1,0xfffada);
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
