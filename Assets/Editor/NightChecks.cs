using System;
using System.Linq;

namespace DesktopRogue
{
    internal static class NightChecks
    {
        static void Check(bool ok,string test)
        {
            if(!ok) throw new InvalidOperationException("Night market: "+test);
        }

        static Room Visit(Game g,RoomKind kind)
        {
            g.Here=g.Rooms.Single(r=>r.Kind==kind);
            g.Here.Visited=true;
            g.Player=new V(240,229);
            return g.Here;
        }

        static void Clear(Game g)
        {
            for(int k=0;k<6 && !g.Here.Clear;k++)
            {
                foreach(var e in g.Here.Enemies) e.Hp=0;
                g.Tick(default,default,false);
            }
            Check(g.Here.Clear,"wave progression");
        }

        public static void Run()
        {
            var p=new Progress();
            var g=p.Begin(95,Hero.Lantern);
            var right=new V(1,0);
            var shop=Visit(g,RoomKind.Shop);
            var stock=shop.Drops.Select(d=>d.Id).ToArray();
            g.Coins=1;
            g.Player=Game.RestockPoint;
            g.Tick(right,default,false);
            Check(!shop.Refreshed && g.Coins==1,"insufficient funds");
            g.Coins=5;
            g.Tick(right,default,false);
            Check(shop.Refreshed && g.Coins==3 && shop.Drops[1].Id!=stock[1] &&
                shop.Drops[3].Id!=stock[3] && (g.Events&Cue.Sale)!=0,"change stock");
            g=Game.Restore(g.Snapshot());
            g.Pause();
            g.Tick(right,default,false);
            Check(g.Here.Refreshed && g.Coins==3,"duplicate refresh");

            foreach(int variant in new[]{1,2,3})
            {
                g.Here=g.Rooms.Single(r=>r.Elite==variant);
                g.Here.Visited=true;
                g.Player=Room.Center;
                g.Invincible=10;
                var e=g.Here.Enemies.Single(m=>m.Mutation==variant);
                e.PulseTimer=0;
                g.Tick(default,default,false);
                Check(variant==1 || g.Shots.Count(s=>s.Hostile)>0,"mutant attack");
                Clear(g);
                Check(p.Observe(g,out _) && p.Unlocked(5),"elite badge");
                var chest=g.Here.Drops.Single(d=>d.Kind==Loot.Chest);
                int coins=g.Coins;
                g.Player=chest.Pos;
                g.Tick(default,default,false);
                Check(g.Coins==coins+2 && g.Here.Drops.All(d=>d.Kind!=Loot.Chest),"open chest");
                g=Game.Restore(g.Snapshot());
                g.Pause();
                Check(g.Here.Drops.All(d=>d.Kind!=Loot.Chest),"chest respawn");
            }

            var market=Visit(g,RoomKind.Bazaar);
            g.Hp=3;
            g.Charge=0;
            g.Player=market.Drops[0].Pos;
            g.Tick(default,default,false);
            Check(p.Observe(g,out _) && p.Unlocked(6) && market.Drops.Count==0,"offer consumed");
            g=Game.Restore(g.Snapshot());
            g.Pause();
            Check(g.Here.Drops.Count==0,"event restore");
            var lair=g.Rooms.Single(r=>r.Kind==RoomKind.Eclipse);
            int d=Array.IndexOf(g.Here.Exits,lair);
            g.Player=g.Here.Door(d)-Room.Directions[d]*7;
            g.Tick(Room.Directions[d],default,true);
            Check(lair.Sealed && g.Here.Kind==RoomKind.Bazaar,"moon seal");
            Visit(g,RoomKind.Trial);
            Clear(g);
            Check(lair.Sealed,"trial alone");
            Visit(g,RoomKind.Spring);
            Visit(g,RoomKind.Forge);
            Visit(g,RoomKind.Observatory).Sealed=false;
            Clear(g);
            Check(!lair.Sealed && g.EclipseReady,"unlock moon");
            g=Game.Restore(g.Snapshot());
            g.Pause();
            market=Visit(g,RoomKind.Bazaar);
            g.Player=market.Door(d)-Room.Directions[d]*7;
            g.Tick(Room.Directions[d],default,false);
            Check(g.Here.Kind==RoomKind.Eclipse && Synth.Track(g)==2,"hidden guardian");
            var boss=g.Here.Enemies.Single();
            boss.Hp=boss.MaxHp/2;
            g.Invincible=12;
            for(int i=0;i<245;i++) g.Tick(default,default,false);
            Check(boss.Ascended && boss.Pattern>=3 && g.Seals.Count>0,"eclipse phase");
            Clear(g);
            Check(g.State==Phase.Playing && g.Floor==1 && p.Observe(g,out _) &&
                p.Unlocked(7) && p.Keepers==0,"separate guardian reward");
            Check(Game.Restore(g.Snapshot()).Here.Drops.Count==2,"moon treasure");

            g=new Game(325);
            foreach(var item in new[]{Relic.Moons,Relic.Shard,Relic.Frost}) g.Inventory[(int)item]=1;
            g.Tick(default,right,false);
            for(int t=0;t<17;t++) g.Tick(default,right,false);
            Check(g.Helix && g.Shots.Count(s=>s.Curve!=0 && s.Icy && s.Secondary)==2,"spiral");
            g=new Game(744);
            foreach(var item in new[]{Relic.Venom,Relic.Ember,Relic.Cinder}) g.Inventory[(int)item]=1;
            var target=new Enemy(Monster.Totem,new V(255,168),1,5){Hp=100,Burn=1,Poison=1};
            g.Here.Enemies.Add(target);
            g.Tick(default,right,false);
            g.Tick(default,default,false);
            Check(g.WildBloom && g.Shots.Count(s=>s.Secondary)==6,"wild bloom");
            g=new Game(149);
            foreach(var item in new[]{Relic.Copper,Relic.Shock,Relic.Lens}) g.Inventory[(int)item]=1;
            for(int i=0;i<4;i++) g.Here.Enemies.Add(new Enemy(Monster.Totem,
                new V(190+35*i,110),1,10){Hp=100});
            for(int t=0;t<48;t++) g.Tick(default,right,false);
            Check(g.NovaArc && g.Beams.Count==5,"nova chain");
        }
    }
}
