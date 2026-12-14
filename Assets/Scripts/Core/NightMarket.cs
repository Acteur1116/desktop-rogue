using System;

namespace DesktopRogue
{
    internal sealed partial class Game
    {
        public static readonly V RestockPoint=new V(158,207);
        public static readonly string[] Offers={
            "补给  ·  生命 +2","储备  ·  震爆 +2","钱袋  ·  金币 +4","星砂  ·  护盾 +1",
            "充能  ·  法器充满","契约  ·  付 1 生命换遗物"
        };
        public bool EclipseReady => Night && Rooms.Exists(r=>r.Kind==RoomKind.Trial && r.Clear)
            && Rooms.Exists(r=>r.Kind==RoomKind.Observatory && r.Clear);

        void Restock()
        {
            if(Coins<2) { Notify("换货需要两枚金币"); return; }
            if(!Here.Drops.Exists(d=>d.Kind==Loot.Charm || d.Kind==Loot.Relic))
            { Notify("法器与遗物已售完"); return; }
            var rng=new Random(Here.Seed^0x46ac);
            foreach(var d in Here.Drops)
            {
                if(d.Kind==Loot.Charm) d.Id=Catalog.Draw(rng,null,d.Id);
                if(d.Kind==Loot.Relic) d.Id=Catalog.Draw(rng,Catalog.ShopPool,d.Id);
            }
            Coins-=2;
            Here.Refreshed=true;
            Events|=Cue.Sale;
            Notify("换货完成  ·  金币 -2");
        }

        void TakeOffer(Drop d)
        {
            if(d.Id==0 && Hp>=MaxHp || d.Id==3 && Shield>=99 || d.Id==4 && Charge==MaxCharge)
            { Notify("已满  ·  可稍后再选"); return; }
            if(d.Id==5 && Hp<=1) { Notify("契约需至少两点生命"); return; }
            Here.Drops.Clear();
            switch(d.Id)
            {
                case 0: Hp=Math.Min(MaxHp,Hp+2); break;
                case 1: Bombs+=2; break;
                case 2: Coins+=4; break;
                case 3: Shield++; break;
                case 4: Charge=MaxCharge; break;
                case 5:
                    Hp--;
                    Here.Drops.Add(new Drop(Loot.Relic,Room.Center,0,
                        Catalog.Draw(new Random(Here.Seed),Catalog.SecretPool)));
                    break;
            }
            Burst(d.Pos,0x7fffea,16);
            Events|=Cue.Supply;
            Notify(Offers[d.Id]);
        }

        void OpenChest(Drop d)
        {
            Coins+=2;
            string reward;
            if(d.Id==0) { Bombs++; reward="震爆 +1"; }
            else if(d.Id==1) { Shield=Math.Min(99,Shield+1); reward="护盾 +1"; }
            else
            {
                Here.Drops.Add(new Drop(Loot.Relic,d.Pos,0,
                    Catalog.Draw(new Random(Here.Seed^0x315),Catalog.ShopPool)));
                reward="发现遗物";
            }
            Burst(d.Pos,0xffcd65,20);
            Notify("宝箱  ·  金币 +2  ·  "+reward);
        }

        void Mutate(Enemy e,V dir,ref float speed)
        {
            if(e.Mutation==1)
            {
                speed*=1.32f;
                e.Cooldown-=Step*.22f;
                return;
            }
            e.PulseTimer-=Step;
            if(e.PulseTimer>0) return;
            e.PulseTimer=2.65f;
            if(e.Mutation==2)
                for(int i=0;i<6;i++) Shoot(e.Pos,new V(1,0).Turn(i*1.0472f+RoomTime),true,66);
            else
                for(int side=-1;side<=1;side+=2) Shoot(e.Pos,dir.Turn(.18f*side),true,96);
        }

        void EclipseCast(Enemy e,V dir,int pattern)
        {
            e.Cooldown=e.Ascended?1.28f:1.6f;
            if(pattern%3==2) { Inscribe(e); return; }
            if(pattern%3==0)
            {
                int count=e.Ascended?14:10;
                for(int i=0;i<count;i++)
                    Shoot(e.Pos,dir.Turn(i*6.283185f/count+pattern*.26f),true,i%2==0?66:98);
                return;
            }
            for(int side=-1;side<=1;side+=2)
            {
                V source=Here.Clamp(e.Pos+new V(56*side,0),8);
                Trace(e.Pos,source,0xbe92ff);
                int width=e.Ascended?2:1;
                for(int i=-width;i<=width;i++)
                    Shoot(source,(Player-source).Unit.Turn(.26f*i),true,87);
            }
        }
    }
}
