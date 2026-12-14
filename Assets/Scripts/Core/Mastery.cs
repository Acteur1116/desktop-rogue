using System.Collections.Generic;

namespace DesktopRogue
{
    internal sealed partial class Game
    {
        // One signature per Hero, in catalog order. Relics lend the same attack to any hero.
        internal static readonly (string name,Relic a,Relic b,string effect)[] Links={
            ("焚灯",Relic.Furnace,Relic.Ember,"直线光束，沿途造成 4 伤"),
            ("风剪",Relic.Feather,Relic.Sprint,"左右射出两枚反弹羽刃"),
            ("破甲",Relic.Heavy,Relic.Needle,"重炮贯穿四敌，各 4 伤"),
            ("星索",Relic.Snare,Relic.Copper,"从身边引出三跳电弧"),
            ("霜扇",Relic.Ice,Relic.Shatter,"扇形三发寒弹，命中减速"),
            ("回织",Relic.Echo,Relic.Back,"向八个方向射出光梭")
        };
        public int ArtRank { get; private set; }
        public int HeartRank { get; private set; }
        const int First=18, Second=65, Third=115;
        public int Rank => Kills>=Third?3:Kills>=Second?2:Kills>=First?1:0;
        public int NextRank => Rank==0?First:Rank==1?Second:Third;
        public int Points => Rank-ArtRank-HeartRank;
        public int StudyRow=-1;

        public bool Learn(bool heart)
        {
            if(Points<=0 || !Here.Clear || (State!=Phase.Playing && State!=Phase.Paused && State!=Phase.Atlas))
                return false;
            if(heart) { HeartRank++; MaxHp++; Hp++; }
            else ArtRank++;
            return true;
        }

        internal bool Linked(int i) => Count(Links[i].a)>0 && Count(Links[i].b)>0;

        internal int Interval(int i)
        {
            if(i!=(int)Character || ArtRank==0) return Linked(i)?9:0;
            return 10-2*ArtRank-(Linked(i)?1:0);
        }

        void Signatures()
        {
            if(Here.Clear) return;
            for(int i=0;i<Links.Length;i++)
            {
                int period=Interval(i)*(Here.Guardian?2:1);
                if(period==0 || volleys%period!=0) continue;
                Ripple(Player,Catalog.Heroes[i].Color);
                switch((Hero)i)
                {
                    case Hero.Lantern: Laser(Aim,4); break;
                    case Hero.Falcon:
                        for(int side=-1;side<=1;side+=2)
                        {
                            Shoot(Player,Aim.Turn(side*.23f),false,260,2,true);
                            Shots[Shots.Count-1].Bounces=2;
                        }
                        break;
                    case Hero.Bulwark:
                        Shoot(Player,Aim,false,292,4,true);
                        var shell=Shots[Shots.Count-1];
                        shell.Pierces=3;
                        if(shell.HitTargets==null) shell.HitTargets=new List<Enemy>(4);
                        break;
                    case Hero.Oracle: Chain(Player,null,1,3,200); break;
                    case Hero.Frost:
                        for(int j=-1;j<=1;j++)
                        {
                            Shoot(Player,Aim.Turn(j*.32f),false,212,2,true);
                            Shots[Shots.Count-1].Icy=true;
                        }
                        break;
                    case Hero.Weaver:
                        for(int j=0;j<8;j++) Shoot(Player,Aim.Turn(j*.785398f),false,220,1,true);
                        break;
                }
            }
        }
    }
}
