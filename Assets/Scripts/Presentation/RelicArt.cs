using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        // The same pen paths are used at inventory, pickup and guide sizes.
        internal void Icon(int id,bool charm,int x,int y,int scale=1)
        {
            var b=At(x,y,scale*.5f);
            int c=(charm?Catalog.Charms:Catalog.Items)[id].Color;
            int shadow=Mix(c,Line,104),light=Mix(c,Paper,115);
            if(charm)
            {
                switch((Charm)id)
                {
                    case Charm.Bloom:
                        for(int j=0;j<6;j++)
                        {
                            V p=new V(5,0).Turn(j*1.0472f);
                            b.D(p.X,p.Y,3.2f,3.2f,c);
                        }
                        b.D(0,0,4,4,Gold,1);
                        break;
                    case Charm.Gale:
                        b.M(-7,-2).C(9,-1,4,-9,2,-5).S(c,2.2f);
                        b.M(-6,2).C(12,5,8,-6,6,-3).S(c,2.2f);
                        b.M(-2,5).Q(3,8,5,5).S(light,1.8f);
                        break;
                    case Charm.Aegis:
                        b.M(-7,-6).Q(0,-4,7,-6).Q(8,4,0,8).Q(-8,4,-7,-6).F(c);
                        b.Star(0,0,5,Paper);
                        break;
                    case Charm.Nova:
                        b.Star(0,0,9,c);
                        b.Star(4,-4,4,Milk);
                        b.Star(-4,4,3.6f,Gold);
                        break;
                    case Charm.Blizzard:
                        for(int j=0;j<6;j++)
                        {
                            V p=new V(7,0).Turn(j*1.0472f);
                            b.M(0,0).L(p.X,p.Y).S(c,2.2f);
                            b.D(p.X,p.Y,1.6f,1.6f,Paper);
                        }
                        b.D(0,0,3,3,light);
                        break;
                    case Charm.Wildfire:
                        b.M(-7,6).Q(-10,-1,-5,-5).L(-4,1).L(0,-8).L(3,0).L(6,-5).Q(10,1,6,6).Q(0,9,-7,6).F(c);
                        b.Star(0,2,5,Gold);
                        break;
                    case Charm.Miasma:
                        b.D(4,-5,3,3,light,1);
                        b.D(-4,-3,4,4,c,1);
                        b.D(1,2,6,6,c,1);
                        b.D(-1,1,2,2,Milk);
                        break;
                    case Charm.Barrier:
                        b.D(0,0,7,7,c,1);
                        b.D(0,0,4.7f,4.7f,shadow);
                        b.Star(-4,-4,4,Paper);
                        break;
                    case Charm.Volley:
                        for(int j=-1;j<=1;j++) b.M(j*4,6).L(j*7,-6+Math.Abs(j)*3).S(c,2.5f);
                        b.Star(0,-5,4,Milk);
                        break;
                    case Charm.Cross:
                        b.Round(-2,-8,4,16,1,c,0);
                        b.Round(-8,-2,16,4,1,c,0);
                        b.D(0,0,2,2,Milk);
                        break;
                    case Charm.Chain:
                        for(int j=-1;j<=1;j+=2)
                        {
                            b.D(j*3,-j*3,4.5f,4.5f,c,1);
                            b.D(j*3,-j*3,2.2f,2.2f,Line);
                        }
                        b.M(-3,3).L(3,-3).S(Paper,1.6f);
                        break;
                    case Charm.Forge:
                        b.M(-8,-5).L(8,-5).Q(7,0,2,1).L(5,6).L(-6,6).L(-3,1).Q(-8,0,-8,-5).F(c);
                        b.M(-6,-3).L(6,-3).S(Milk,1);
                        break;
                    case Charm.Trade:
                        b.M(0,7).L(0,-7).S(c,2.2f);
                        b.M(-6,-3).L(6,-3).S(c,2);
                        for(int s=-1;s<=1;s+=2) b.D(5*s,2,3.5f,2.6f,Gold);
                        break;
                    case Charm.Clock:
                        b.M(-6,-7).L(6,-7).C(5,0,-5,1,-6,7).L(6,7).C(5,1,-5,0,-6,-7).F(c);
                        b.M(-4,5).L(0,2).L(4,5).F(Milk,0);
                        break;
                    case Charm.Comet:
                        b.M(-5,-2).L(8,-8).L(3,4).F(c,0);
                        b.D(-2,2,5.4f,5.4f,Gold,1);
                        b.Star(-2,2,4,Paper);
                        break;
                }
                return;
            }
            switch((Relic)id)
            {
                case Relic.Ruby: case Relic.Shard: case Relic.Frost:
                    int w=id==(int)Relic.Ruby?8:5;
                    b.M(-w,-2).L(-4,-7).L(4,-7).L(w,-2).L(0,8).F(c);
                    b.M(0,7).L(0,-2).L(w,-2).F(shadow,0);
                    b.M(-w,-2).L(0,-6).L(2,-2).F(Milk,0);
                    if(id==(int)Relic.Frost) b.Star(-4,-3,5,Paper);
                    break;
                case Relic.Feather: case Relic.Quill:
                    Leaf(b,-5,4,12,c);
                    b.M(-7,7).L(3,-3).S(Milk,1.5f);
                    if(id==(int)Relic.Quill) b.D(4,5,3,2,Gold,1);
                    break;
                case Relic.Moons:
                    b.M(1,-7).C(-5,-3,0,5,7,2).C(0,14,-14,0,1,-7).F(c);
                    b.Star(4,-4,3,Milk);
                    break;
                case Relic.Wick: case Relic.Cinder: case Relic.Last:
                    if(id==(int)Relic.Last) { Lantern(At(x,y,scale*.8f),0,1); break; }
                    b.Round(-4,-1,8,8,1.5f,c);
                    b.M(0,-8).Q(6,-1,0,0).Q(-6,-1,0,-8).F(Gold,.6f);
                    if(id==(int)Relic.Cinder) b.Round(-7,4,14,3,1,shadow);
                    break;
                case Relic.Bell:
                    b.D(0,6,2,2,Gold);
                    b.M(-8,4).C(-4,1,-8,-7,0,-7).C(8,-7,4,1,8,4).Q(0,7,-8,4).F(c);
                    b.D(-2,-2,1,2,Milk);
                    break;
                case Relic.Magnet:
                    b.M(-5,-6).C(-7,10,7,10,5,-6).S(c,5);
                    for(int s=-1;s<=1;s+=2) b.Round(s*5-2.5f,-7,5,4,1,Milk,.6f);
                    break;
                case Relic.Needle: case Relic.Copper:
                    b.M(-7,7).L(4,-6).L(6,-4).F(light,.7f);
                    b.D(4,-4,id==(int)Relic.Needle?2:4,3,c,1);
                    b.D(4,-4,1,1,Line);
                    break;
                case Relic.Prism:
                    b.M(0,-8).L(8,6).L(-8,6).F(c);
                    b.M(0,-4).L(0,4).L(-5,4).F(Milk,0);
                    break;
                case Relic.Furnace: case Relic.Pack: case Relic.Purse: case Relic.Cache:
                    b.Round(-7,-4,14,11,3,c);
                    b.Round(-4,-7,8,4,2,shadow,.8f);
                    if(id==(int)Relic.Purse) b.Round(-8,-4,16,4,2,Gold,1);
                    if(id==(int)Relic.Furnace) b.Star(0,-5,4,Gold);
                    if(id==(int)Relic.Cache) b.D(-6,4,3,3,Gold,.6f);
                    b.D(0,2,3,3,shadow);
                    b.Star(0,2,3,Milk);
                    break;
                case Relic.Coin: case Relic.Alms:
                    if(id==(int)Relic.Alms) b.D(-3,-3,5,5,shadow,1);
                    b.D(1,1,6,6,c,1);
                    b.Star(1,1,4,Milk);
                    break;
                case Relic.Halo: case Relic.Orbit: case Relic.Still:
                    b.D(0,0,8,4,c,1);
                    b.D(0,0,5,2,Line);
                    if(id==(int)Relic.Orbit) b.D(-4,-3,3.5f,3.5f,Milk);
                    if(id==(int)Relic.Still) b.D(0,4,4,3,light);
                    break;
                case Relic.Mercy: case Relic.Heart:
                    b.M(0,7).C(-16,-4,-4,-10,0,-4).C(4,-10,16,-4,0,7).F(c);
                    b.D(-3,-3,1.5f,1,Milk);
                    if(id==(int)Relic.Mercy) b.Star(5,-5,4,Paper);
                    break;
                case Relic.Venom: case Relic.Battery:
                    b.Round(-4,-7,8,4,1,light);
                    if(id==(int)Relic.Venom) b.D(0,2,6,6,c,1);
                    else b.Round(-5,-4,10,11,2,c);
                    b.Star(0,1,4,Milk);
                    break;
                case Relic.Ember:
                    b.M(0,7).C(-12,5,0,-3,-2,-8).C(7,-5,10,6,0,7).F(c);
                    b.D(0,3,2,3,Gold);
                    break;
                case Relic.Ice: case Relic.Focus: case Relic.Shatter:
                    for(int j=0;j<(id==(int)Relic.Shatter?5:8);j++)
                    {
                        V d=new V(7,0).Turn(j*.7854f);
                        b.M(0,0).L(d.X,d.Y).S(c,2);
                    }
                    if(id==(int)Relic.Focus) b.D(0,0,6,6,shadow,1);
                    b.Star(0,0,5,Paper);
                    break;
                case Relic.Shock:
                    b.M(1,-8).L(-6,1).L(-1,1).L(-4,8).L(7,-3).L(2,-3).L(6,-8).F(c);
                    break;
                case Relic.Lens:
                    b.M(0,0).L(7,7).S(Gold,3);
                    b.D(-2,-2,5.7f,5.7f,c,1);
                    b.D(-4,-4,1.8f,1.8f,Milk);
                    break;
                case Relic.Sprite:
                    b.D(0,0,5,5,c,1);
                    b.M(-2,1).Q(-12,-8,-7,2).Q(-6,4,-2,1).F(light,.8f);
                    b.D(2,-1,1,1,Line);
                    b.M(4,-1).L(8,1).L(4,2).F(Gold,.5f);
                    break;
                case Relic.Curse: case Relic.Oath:
                    b.Round(-2,-8,4,16,1,c,.7f);
                    b.Round(-7,id==(int)Relic.Oath?-5:2,14,3,1,light,.7f);
                    break;
                case Relic.Hunter: case Relic.Heavy:
                    b.D(0,0,7,id==(int)Relic.Hunter?6:5,c,1);
                    if(id==(int)Relic.Hunter)
                        for(int s=-1;s<2;s+=2) b.D(s*3,-1,2,2,Line);
                    else b.M(-4,-3).Q(0,-6,4,-3).S(Milk,1.4f);
                    break;
                case Relic.Echo:
                    for(int j=0;j<3;j++) b.M(j*5-7,-6).Q(j*5,-1,j*5-7,6).S(c,1.8f);
                    break;
                case Relic.Back: case Relic.Long: case Relic.Snare:
                    b.M(-6,-6).L(6,6).S(c,3);
                    if(id==(int)Relic.Back) b.M(-6,1).L(-6,-6).L(1,-6).S(Milk,2.5f);
                    if(id==(int)Relic.Long) b.M(1,6).L(6,6).L(6,1).S(light,2.5f);
                    if(id==(int)Relic.Snare) b.M(6,-6).L(-6,6).S(light,3);
                    break;
                case Relic.Fang: case Relic.Tide:
                    b.M(-7,-6).Q(0,-8,7,-4).Q(5,5,-5,7).Q(0,0,-7,-6).F(c);
                    if(id==(int)Relic.Tide) b.D(-5,2,3,3,Milk);
                    break;
                case Relic.Shell: case Relic.Mail:
                    b.M(-8,-4).L(-4,-7).Q(0,-3,4,-7).L(8,-4).L(5,6).L(0,8).L(-5,6).F(c);
                    if(id==(int)Relic.Shell) b.D(0,-5,3,3,Gold);
                    b.Star(0,1,4,Milk);
                    break;
                case Relic.Spine: case Relic.Crown:
                    b.M(-6,5).L(-8,-5).L(-3,0).L(0,-7).L(3,0).L(8,-5).L(6,5).F(c);
                    if(id==(int)Relic.Crown) b.Round(-7,3,14,4,2,Gold,.8f);
                    b.D(0,1,1.5f,1.5f,Milk);
                    break;
                case Relic.Veil:
                    b.M(-7,-6).Q(0,-8,7,-6).L(8,6).Q(0,1,-8,6).F(c);
                    b.M(-4,2).L(-3,-4).S(Milk,1.2f);
                    break;
                case Relic.Sprint:
                    b.M(-5,-7).L(3,-7).L(2,0).Q(9,0,7,6).L(-6,6).F(c);
                    b.M(-5,-5).L(2,-5).S(Milk,2);
                    break;
            }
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
