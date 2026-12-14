using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        static readonly int[] Mantle={0x91c658,0xa888f4,0x4ccacb,0xf36942,0xe3d8b4,0xf583a0,0x818aff,0xffcc60,0xae72e0};

        void Creature(Enemy e,int x,int y,int frame,bool hit)
        {
            int id=(int)e.Kind;
            if(id>(int)Monster.Keeper) id--;
            Stamp(Art.enemies[id],x,y,32,32,frame,hit?1:0,4,2);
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

        void Thread(V start,V end,int color)
        {
            V d=end-start;
            int n=(int)(d.Length/5);
            for(int i=1;i<n;i++)
            {
                var v=start+d*((float)i/n);
                At(v.X,v.Y).D(0,0,.7f,.7f,color,0,Line,155);
            }
        }

        void BeastMark(Game game,int x,int y,int hue)
        {
            var a=At(x,y);
            if(game.Here.Kind==RoomKind.Eclipse || game.Location==Region.Grotto)
            {
                for(int j=0;j<6;j++)
                {
                    V v=new V(12,0).Turn(j*1.047198f);
                    V w=v.Turn(1.047198f);
                    a.M(0,0).L(v.X,v.Y).S(hue,.56f);
                    a.M(v.X*.7f,v.Y*.7f).Q((v.X+w.X)*.23f,(v.Y+w.Y)*.23f,w.X*.7f,w.Y*.7f).S(hue,.65f);
                }
            }
            else if(game.Location==Region.Cellar && game.Here.Kind==RoomKind.Boss)
            {
                a.D(0,2,4.5f,3.6f,hue);
                for(int j=-1;j<=1;j++) a.D(j*4.6f,-5+Math.Abs(j)*2,1.7f,2.2f,hue);
            }
            else Inlay(x,y,3,Paper,194);
        }

        void Guardian(Game game,int x,int y,int frame,bool hit,bool phase)
        {
            bool patrol=game.Here.Kind==RoomKind.Sentinel,night=game.Here.Kind==RoomKind.Eclipse;
            int id=night?9:patrol?10+game.Floor-1:(int)game.Location;
            Stamp(Art.bosses[id],x,y,68,68,frame,(phase?1:0)+(hit?2:0),4,4,
                id==0 && game.Player.X<x);
        }
    }
}
