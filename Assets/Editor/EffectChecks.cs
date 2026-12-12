using System;
using System.Linq;
using System.Collections.Generic;

namespace DesktopRogue
{
    internal static class EffectChecks
    {
        static V Right => new V(1,0);
        static void Check(bool ok,string label)
        {
            if(!ok) throw new InvalidOperationException("Effect check: "+label);
        }

        static Enemy Target(Game g,int x)
        {
            var e=new Enemy(Monster.Totem,new V(x,168),1,100){Hp=500,MaxHp=500};
            g.Here.Enemies.Add(e);
            return e;
        }

        static void Give(Game g,params Relic[] list)
        {
            foreach(var relic in list) g.Inventory[(int)relic]++;
        }

        public static void Run()
        {
            Check(Catalog.Items.Length==50 && Catalog.Charms.Length==15,"content count");
            var rng=new Random(553);
            int common=0;
            var pair=new[]{Relic.Ruby,Relic.Crown};
            for(int i=0;i<5000;i++)
            {
                int id=Catalog.Draw(rng,pair);
                if(id==0) common++;
                Check(Catalog.Draw(rng,pair,id)!=id,"duplicate draw");
            }
            Check(common>4000 && common<4500,"quality distribution");
            var g=new Game(45);
            var view=new PixelScene();
            var listed=new HashSet<ItemInfo>();
            for(int page=0;page<Game.BookPages;page++)
            {
                g.Book=page;
                view.Draw(g);
                for(int j=0;j<Game.Rows;j++)
                {
                    var entry=Game.Entry(page,j,out _);
                    if(entry!=null) Check(listed.Add(entry),"duplicate entry");
                }
            }
            Check(listed.Count==65,"guide coverage");
            foreach(Charm charm in Enum.GetValues(typeof(Charm)))
            {
                g=new Game(31);
                g.Hp=2; g.Coins=5; g.Active=charm;
                var t=Target(g,300);
                g.Aim=Right;
                g.Tick(default,default,false,true);
                Check(g.Charge==0 && (g.Events & Cue.Charm)!=0,"activation "+charm);
                bool effect=charm switch
                {
                    Charm.Bloom=>g.Hp==4, Charm.Gale=>g.Haste>0, Charm.Aegis=>g.Invincible==4,
                    Charm.Blizzard=>t.Frozen>0, Charm.Wildfire=>t.Burn>0, Charm.Miasma=>t.Poison>0,
                    Charm.Barrier=>g.Shield==2, Charm.Volley=>g.Shots.Count==16,
                    Charm.Forge=>g.Bombs==7, Charm.Trade=>g.Hp==6 && g.Coins==2,
                    Charm.Clock=>t.Chill>0, Charm.Comet=>t.Hp<500 && t.Burn>0,
                    _=>t.Hp<500
                };
                Check(effect,"effect "+charm);
                view.Draw(g);
            }
            g=new Game(10);
            g.Active=Charm.Trade;
            g.Tick(default,default,false,true);
            Check(g.Charge==3,"trade denial");
            g.Active=Charm.Comet;
            Give(g,Relic.Crown,Relic.Venom,Relic.Ice,Relic.Fang,Relic.Shock);
            Check(Game.Restore(g.Snapshot()).Snapshot().SequenceEqual(g.Snapshot()),"extended inventory");
            var first=Target(g,255);
            var second=Target(g,317);
            Give(g,Relic.Shard,Relic.Ember,Relic.Lens,Relic.Frost);
            g.Tick(default,Right,false);
            g.Tick(default,default,false);
            Check(first.Poison>0 && first.Burn>0 && first.Chill>0 && second.Hp==497,"element chain");
            Check(g.Shots.Count==2 && g.Shots.All(s=>s.Secondary),"fragments");
            Check(first.Hp==496,"crown damage");
            int afterImpact=first.Hp;
            for(int i=0;i<31;i++) g.Tick(default,default,false);
            Check(afterImpact-first.Hp==3,"damage over time");
            for(int i=0;i<34;i++) g.Tick(default,Right,false);
            Check(g.Beams.Count>0 && first.Frozen>0 && g.Shots.Count<20,"ice and beam");
            g=new Game(711);
            Give(g,Relic.Focus,Relic.Sprite,Relic.Orbit);
            for(int i=0;i<63;i++) g.Tick(default,default,false);
            Check(g.Ready,"charge ready");
            Target(g,350);
            g.Tick(default,Right,false);
            Check(!g.Ready && g.Shots.Any(s=>s.Secondary) && g.Shots.Any(s=>s.Damage==6),"bird + charge");
            view.Draw(g);
            g=new Game(43);
            g.Active=Charm.Comet;
            first=Target(g,340);
            g.Here.Rocks.Add(new V(280,168));
            g.Aim=Right;
            g.Tick(default,default,false,true);
            Check(first.Hp==500 && g.Beams.Single().To.X<280,"laser through rock");
        }
    }
}
