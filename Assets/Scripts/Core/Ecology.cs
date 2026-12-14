using System;

namespace DesktopRogue
{
    internal sealed partial class Game
    {
        public static readonly string[] Sentinels={"矿灯鼹鼠","潮壳蟹","炭角甲虫","荆刺蜂","暮星枭"};
        public static readonly string[] Visitors={"飞蛾迁徙","甲虫伏击","钟鸣集会"};
        public bool PlateDown { get; private set; }
        int lastDischarge;
        public const float Period=3.6f;
        public float ChargeTime => RoomTime%Period;

        public V Node(int index)
        {
            int side=index==0?-1:1;
            return Room.Center+(Here.Shape==RoomShape.Cross?new V(100*side,0):new V(0,62*side));
        }

        void Circuit()
        {
            if((Player-Here.Plate).Squared<=14*14)
            {
                PlateDown=true;
                Events|=Cue.Supply;
                Ripple(Here.Plate,0x74efff);
                foreach(var e in Here.Enemies) e.Frozen=Math.Max(.85f,e.Frozen);
                Notify("电阵已关闭  ·  敌人短暂冻结");
                return;
            }
            int cycle=(int)(RoomTime/Period);
            if(ChargeTime<2.15f || lastDischarge==cycle) return;
            if(ChargeTime<3)
            {
                if(ChargeTime-Step<2.15f) Events|=Cue.Warning;
                return;
            }
            lastDischarge=cycle;
            for(int j=0;j<2;j++)
            {
                var point=Node(j);
                Ripple(point,0xff9643);
                foreach(var e in Here.Enemies)
                    if((e.Pos-point).Squared<=30*30) Hit(e,5);
                if((Player-point).Squared<=30*30) Hurt();
            }
        }

        void Patrol(Enemy e,V dir)
        {
            bool fast=e.Hp*2<=e.MaxHp;
            if(fast && !e.Ascended)
            {
                e.Ascended=true;
                e.AwakenedAt=Time;
                ClearShots(true);
                e.Cooldown=.9f;
                Events|=Cue.Warning;
                Ripple(e.Pos,Area.Accent);
            }
            e.Pos+=dir.Turn(.65f*(float)Math.Sin(RoomTime*2))*(Step*(fast?38:26));
            if(e.Cooldown>0) return;
            int n=e.Pattern++;
            e.Cooldown=fast?1.18f:1.65f;
            switch(Floor)
            {
                case 1:
                    Fan(e.Pos,dir,fast?3:2,.31f,78);
                    break;
                case 2:
                    for(int side=-1;side<=1;side+=2)
                        Fan(e.Pos,dir.Turn(side*.48f),1,.17f,side>0?108:66);
                    break;
                case 3:
                    for(int k=0;k<8;k++)
                        Shoot(e.Pos,new V(1,0).Turn(.7854f*k+n*.36f),true,90);
                    break;
                case 4:
                    for(int k=0;k<3;k++)
                        Fan(e.Pos,dir.Turn(k*2.0944f+n*.21f),1,.15f,84);
                    break;
                case 5:
                    if(n%2==0)
                    {
                        Seals.Clear();
                        SealDelay=SealWarning;
                        var p=Here.Clamp(Player,SealRadius);
                        Seals.Add(p);
                        foreach(var d in Room.Directions)
                        {
                            V q=p+d.Turn(n*.26f)*44;
                            if(Here.Inside(q,SealRadius)) Seals.Add(q);
                        }
                        Events|=Cue.Warning;
                    }
                    else Fan(e.Pos,dir,4,.23f,96);
                    break;
            }
        }
    }
}
