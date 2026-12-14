using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        static readonly int[] Coat={0xffdc96,0x5adab4,0xf07a4c,0x9571d0,0x9fdbf1,0xe77fa8};
        static readonly int[] Hair={0x934537,0x1f5158,0x7f3d35,0x4a356c,0x5078be,0x8b4169};
        static readonly int[] StepOffset={-2,0,2,1};
        internal static float StepPreviewTime(Hero hero,int frame) =>
            (frame+.1f)/Art.timings.walk[(int)hero];

        void Portrait(Hero hero,int x,int y,int z,V aim)
        {
            Stamp(Art.portraits[(int)hero],x,y-1.5f*z,45*z,45*z,mirror:aim.X<0);
        }

        void HeroFrame(Game g,int x,int y,int frame)
        {
            V dir=g.Look.Squared>0?g.Look:g.Aim;
            int direction=Math.Abs(dir.X)<.38f?(dir.Y<0?4:0):dir.Y>.38f?1:dir.Y<-.38f?3:2;
            int pose=g.Flinch>.1f?4:(g.Walking?1:0)+(g.Recoil>0?2:0);
            Stamp(Art.heroes[(int)g.Character],x,y-5,44,44,pose*4+frame%4,direction,20,5,dir.X<0);
        }
    }
}
