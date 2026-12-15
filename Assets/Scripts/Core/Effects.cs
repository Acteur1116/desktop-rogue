using System;
using System.Collections.Generic;
using System.Linq;

namespace DesktopRogue
{
    internal struct Beam
    {
        public V From,To;
        public float Until;
        public int Color;
    }

    internal sealed partial class Game
    {
        public int Book=-1;
        public const int Rows=10;
        public static int BookPages => 1+RecipePage;
        public static int RecipePage => (Catalog.Items.Length+Rows-1)/Rows+(Catalog.Charms.Length+Rows-1)/Rows;
        public static ItemInfo Entry(int page,int line,out bool charm)
        {
            if(page==RecipePage) { charm=false; return null; }
            int pages=(Catalog.Items.Length+Rows-1)/Rows;
            charm=page>=pages;
            var entries=charm?Catalog.Charms:Catalog.Items;
            int index=(charm?page-pages:page)*Rows+line;
            return index<entries.Length?entries[index]:null;
        }
        public readonly List<Beam> Beams=new List<Beam>();
        readonly List<Enemy> chained=new List<Enemy>(6);
        int volleys, impacts;
        public bool EmberMist => Count(Relic.Venom)>0 && Count(Relic.Ember)>0;
        public bool IceMirror => Count(Relic.Frost)>0 && Count(Relic.Shard)>0;
        public bool TwinArc => Count(Relic.Shock)>0 && Count(Relic.Copper)>0;
        internal static readonly (string name,Relic first,Relic second,Relic third,string effect)[] Recipes={
            ("花火",Relic.Venom,Relic.Ember,Relic.Cinder,"毒焰爆发时追加六向火花"),
            ("螺旋",Relic.Frost,Relic.Shard,Relic.Moons,"每两轮追加双螺旋冰弹"),
            ("星雷",Relic.Shock,Relic.Copper,Relic.Lens,"每四轮激光追加四跳电弧"),
            ("星群",Relic.Sprite,Relic.Orbit,Relic.Echo,"星雀射击时，卫星追加双弹"),
            ("折光",Relic.Needle,Relic.Prism,Relic.Quill,"每三轮追加两枚反弹光弹"),
            ("荆盾",Relic.Halo,Relic.Mail,Relic.Spine,"最后一层护盾破裂时清除敌弹")
        };
        internal int Ingredients(int i)
        {
            var r=Recipes[i];
            return Math.Min(1,Count(r.first))+Math.Min(1,Count(r.second))+Math.Min(1,Count(r.third));
        }
        public bool Helix => IceMirror && Count(Relic.Moons)>0;
        public bool NovaArc => TwinArc && Count(Relic.Lens)>0;
        public bool WildBloom => EmberMist && Count(Relic.Cinder)>0;
        public string Resonance => (WildBloom?"花火  ":EmberMist?"毒焰  ":"")+(Helix?"螺旋  ":IceMirror?"冰镜  ":"")+(NovaArc?"星雷":TwinArc?"双弧":"")+
            (Ingredients(3)==3?" 星群":"")+(Ingredients(4)==3?" 折光":"")+(Ingredients(5)==3?" 荆盾":"");
        public readonly List<(V point,int color,float start)> Ripples=new List<(V,int,float)>(24);

        void Ripple(V p,int color)
        {
            if(Ripples.Count<24) Ripples.Add((p,color,Time));
        }
        float idle, orbitTimer, companionTimer;
        public bool Ready => Count(Relic.Focus)>0 && idle>=1;
        public V Orb => Player+new V(31,0).Turn(Time*3.6f);
        public V Bird => Player+new V(-14,-14+3*(float)Math.Sin(Time*6));

        // Stat queries do not mutate inventory or depend on pickup order.
        int ConditionalDamage()
        {
            int d=Bonus(Relic.Heavy);
            if(Hp==MaxHp) d+=Bonus(Relic.Oath);
            if(Hp*2<=MaxHp) d+=Bonus(Relic.Curse);
            if(Hp==1) d+=Bonus(Relic.Last);
            if(!Walking) d+=Bonus(Relic.Still);
            if(Count(Relic.Crown)>0) d+=RelicCount/5*Bonus(Relic.Crown);
            return d;
        }

        void ResetCombat()
        {
            Seals.Clear();
            Beams.Clear();
            Ripples.Clear();
            chained.Clear();
            idle=orbitTimer=companionTimer=0;
            volleys=impacts=0;
        }

        void Trace(V start,V end,int color)
        {
            Beams.Add(new Beam { From=start,To=end,Until=Time+.14f,Color=color });
        }

        Enemy Nearest(V point,float radius,Enemy skip=null,bool chain=false)
        {
            Enemy target=null;
            foreach(var e in Here.Enemies)
            {
                if(e==skip || e.Hp<=0 || (chain && chained.Contains(e))) continue;
                float distance=(point-e.Pos).Length;
                if(distance>radius) continue;
                radius=distance;
                target=e;
            }
            return target;
        }

        void Laser(V dir,int damage,bool ignite=false)
        {
            V end=Player;
            for(int i=1;i<=250;i++)
            {
                V p=Player+dir*(2*i);
                if(!Here.Inside(p,0) || Blocked(p,2)) break;
                end=p;
            }
            Trace(Player,end,ignite?0xff9452:0xffda63);
            foreach(var e in Here.Enemies)
            {
                V diff=e.Pos-Player;
                float projection=diff.X*dir.X+diff.Y*dir.Y;
                if(projection<0 || projection>(end-Player).Length || (diff-dir*projection).Length>e.Radius+2) continue;
                Hit(e,damage);
                if(ignite) e.Burn=Math.Max(e.Burn,3);
            }
        }

        void Chain(V from,Enemy skip,int damage,int hops,float radius)
        {
            chained.Clear();
            if(skip!=null) chained.Add(skip);
            for(int i=0;i<hops;i++)
            {
                var next=Nearest(from,radius,null,true);
                if(next==null) break;
                chained.Add(next);
                Trace(from,next.Pos,0x8deaff);
                Hit(next,damage);
                from=next.Pos;
            }
            chained.Clear();
        }

        void OnVolley()
        {
            volleys++;
            Signatures();
            int damage=Damage+(Ready?Bonus(Relic.Focus):0);
            idle=0;
            // A focused third volley against a keeper. Weaver already has a three-shot burst.
            bool burst=!singleCell && Here.Guardian && volleys%3==0 && Character!=Hero.Weaver;
            int focus=annexes && (Character==Hero.Oracle || Character==Hero.Bulwark)?4:2;
            Shoot(Player,Aim,false,damage:damage+(burst?focus:0));
            if(burst) Ripple(Player,0xffdd82);
            int sides=Bonus(Relic.Moons)+(Character==Hero.Falcon?1:0);
            if(volleys%3==0) sides+=Bonus(Relic.Echo)+(Character==Hero.Weaver?2:0);
            for(int j=0;j<sides;j++)
                Shoot(Player,Aim.Turn((j%2==0?1:-1)*.18f*(1+j/2)),false,damage:damage);
            int back=Bonus(Relic.Back);
            for(int i=0;i<back;i++)
                Shoot(Player,Aim.Turn(3.14159f+(i-(back-1)*.5f)*.23f),false,damage:damage);
            if(volleys%3==0 && Ingredients(4)==3)
                for(int i=-1;i<=1;i+=2)
                {
                    Shoot(Player,Aim.Turn(i*.66f),false,196,Math.Max(1,damage/2),true);
                    Shots[Shots.Count-1].Bounces=2;
                }
            if(Helix && volleys%2==0)
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Shoot(Player,Aim.Turn(sign*.42f),false,205,Math.Max(1,damage/2),true);
                    var twin=Shots[Shots.Count-1];
                    twin.Icy=true;
                    twin.Curve=sign;
                }
            if(volleys%4==0 && Count(Relic.Lens)>0)
            {
                Laser(Aim,Bonus(Relic.Lens));
                if(NovaArc) Chain(Player,null,Bonus(Relic.Shock),4,180);
            }
        }

        // Only direct shots trigger secondary attacks. A fragment cannot split or chain.
        void OnImpact(Shot shot,Enemy e)
        {
            int extra=e.Poison>0?Bonus(Relic.Fang):0;
            if(e.Frozen>0 || e.Chill>0) extra+=Bonus(Relic.Shatter);
            bool flare=!shot.Secondary && EmberMist && e.Poison>0 && e.Burn>0 && Time>=e.FlareReady;
            Hit(e,shot.Damage+extra);
            if(!shot.Secondary)
            {
                Impact(shot.Pos,shot.Speed.Unit,shot.Icy?0x9bf5ff:Stats.Color,false);
                if(e.Kind!=Monster.Keeper && e.Kind!=Monster.Totem && e.Dash<=0)
                    e.Push=shot.Speed.Unit*Math.Min(90,42+shot.Damage*5);
            }
            if(shot.Secondary)
            {
                if(shot.Icy)
                {
                    e.Chill=Math.Max(e.Chill,.8f);
                    Ripple(e.Pos,0x65eaff);
                }
                return;
            }
            if(flare)
            {
                e.FlareReady=Time+.75f;
                Ripple(e.Pos,0xff9643);
                if(WildBloom)
                    for(int k=0;k<6;k++) Shoot(e.Pos,new V(1,0).Turn(k*1.0472f),false,166,2,true);
                foreach(var other in Here.Enemies)
                    if((other.Pos-e.Pos).Squared<=48*48) Hit(other,3);
            }
            e.Chill=Math.Max(e.Chill,Power(Relic.Frost)+(Character==Hero.Frost?.7f:0));
            e.Poison=Math.Max(e.Poison,Power(Relic.Venom));
            e.Burn=Math.Max(e.Burn,Power(Relic.Ember));
            if(++impacts%4==0) e.Frozen=Math.Max(e.Frozen,Power(Relic.Ice));
            int arc=Bonus(Relic.Shock)+(Count(Relic.Copper)>0?1:0);
            if(arc>0)
            {
                int before=Beams.Count;
                Chain(e.Pos,e,arc,TwinArc?2:1,100+Bonus(Relic.Copper));
                if(Beams.Count-before==2) Ripple(Beams[before].To,0xcbadff);
            }
            int n=Math.Min(8,Bonus(Relic.Shard));
            for(int j=0;j<n;j++)
            {
                V d=shot.Speed.Unit.Turn((j%2==0?1:-1)*(.46f+j/2*.24f));
                Shoot(e.Pos+d*(e.Radius+4),d,false,175,Math.Max(1,shot.Damage/2),true);
                Shots[Shots.Count-1].Icy=IceMirror;
            }
        }

        void TickEffects()
        {
            for(int i=Ripples.Count-1;i>=0;i--) if(Time-Ripples[i].start>=.25f) Ripples.RemoveAt(i);
            for(int i=Beams.Count-1;i>=0;i--) if(Beams[i].Until<=Time) Beams.RemoveAt(i);
            if(Here.Clear) return;
            companionTimer-=Step;
            orbitTimer-=Step;
            if(Count(Relic.Sprite)>0 && companionTimer<=0)
            {
                var e=Nearest(Bird,480);
                if(e!=null) Shoot(Constrain(Bird,4),(e.Pos-Bird).Unit,false,210,Bonus(Relic.Sprite),true);
                if(e!=null && Ingredients(3)==3)
                {
                    V origin=Constrain(Orb,4);
                    V direction=(e.Pos-origin).Unit;
                    for(int i=-1;i<=1;i+=2) Shoot(origin,direction.Turn(i*.18f),false,198,2,true);
                }
                companionTimer=.65f;
            }
            if(Count(Relic.Orbit)>0 && orbitTimer<=0)
            {
                foreach(var e in Here.Enemies)
                    if((e.Pos-Orb).Length<=e.Radius+6) Hit(e,Bonus(Relic.Orbit));
                orbitTimer=.24f;
            }
            foreach(var e in Here.Enemies)
            {
                if(e.Poison>0)
                {
                    e.Poison-=Step;
                    e.PoisonTick+=Step;
                    if(e.PoisonTick>=.49999f) { e.PoisonTick-=.5f; Hit(e,1); }
                }
                if(e.Burn>0)
                {
                    e.Burn-=Step;
                    e.BurnTick+=Step;
                    if(e.BurnTick>=.49999f) { e.BurnTick-=.5f; Hit(e,2); }
                }
            }
        }

        void OnKill(Enemy dead)
        {
            if(Kills%10==0) Hp=Math.Min(MaxHp,Hp+Bonus(Relic.Heart));
            if(dead.Burn<=0 || Count(Relic.Cinder)==0) return;
            Burst(dead.Pos,0xff874d,12);
            foreach(var e in Here.Enemies)
                if(e.Hp>0 && (e.Pos-dead.Pos).Length<=65) Hit(e,Bonus(Relic.Cinder));
        }

        bool ExtraCharm(int power)
        {
            if(Active==Charm.Barrier)
            {
                int limit=Math.Min(99,power);
                if(Shield>=limit) { Notify("护盾充足，保留充能"); return false; }
                Shield=limit;
                return true;
            }
            if(Active==Charm.Forge) { Bombs=Math.Min(999,Bombs+power); return true; }
            if(Active==Charm.Trade)
            {
                if(Coins<3 || Hp>=MaxHp) { Notify("需 3 金且生命未满"); return false; }
                Coins-=3;
                Hp=Math.Min(MaxHp,Hp+power);
                return true;
            }
            if(Here.Clear) { Notify("房间内没有敌人"); return false; }
            switch(Active)
            {
                case Charm.Blizzard:
                    foreach(var e in Here.Enemies) e.Frozen=Math.Max(e.Frozen,power);
                    break;
                case Charm.Wildfire:
                    foreach(var e in Here.Enemies) e.Burn=Math.Max(e.Burn,power);
                    break;
                case Charm.Miasma:
                    foreach(var e in Here.Enemies) e.Poison=Math.Max(e.Poison,power);
                    break;
                case Charm.Clock:
                    ClearShots(true);
                    foreach(var e in Here.Enemies) e.Chill=Math.Max(e.Chill,power);
                    break;
                case Charm.Volley:
                    for(int i=0;i<16;i++) Shoot(Player,Aim.Turn(i*.392699f),false,240,power,true);
                    break;
                case Charm.Cross:
                    foreach(var d in Room.Directions) Laser(d,power);
                    break;
                case Charm.Comet: Laser(Aim,power,true); break;
                case Charm.Chain: Chain(Player,null,power,5,480); break;
                default: return false;
            }
            return true;
        }
    }
}
