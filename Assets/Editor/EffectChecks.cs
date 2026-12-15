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

        static void Resonances()
        {
            var g=new Game(986);
            Give(g,Relic.Ember,Relic.Venom);
            var a=Target(g,255);
            var b=Target(g,282);
            a.Burn=a.Poison=2;
            g.Tick(default,Right,false);
            g.Tick(default,default,false);
            Check(a.Hp==495 && b.Hp==497 && g.Ripples.Count==1,"flare area");
            for(int i=0;i<20;i++) g.Tick(default,Right,false);
            Check(b.Hp==497 && g.Ripples.Count==0,"flare cooldown");
            g=new Game(985);
            Give(g,Relic.Frost,Relic.Shard);
            a=Target(g,255);
            b=Target(g,290);
            b.Pos.Y+=17;
            for(int i=0;i<13;i++) g.Tick(default,Right,false);
            Check(b.Chill>0 && b.Hp==499 && g.Shots.Count<=1,"ice fragments do not recurse");
            g=new Game(984);
            Give(g,Relic.Shock,Relic.Copper);
            a=Target(g,255);
            b=Target(g,310);
            var c=Target(g,378);
            g.Tick(default,Right,false);
            g.Tick(default,default,false);
            Check(a.Hp==498 && b.Hp==496 && c.Hp==496 && g.Beams.Count==2,"twin arc");
            g=new Game(983,Hero.Weaver);
            g.Shield=4;
            g.Tick(default,default,false,true);
            Check(g.Shield==4 && g.Charge==3,"barrier should preserve stronger shield");
            g.Shield=1;
            g.Tick(default,default,false,true);
            Check(g.Shield==2 && g.Charge==0,"barrier top up");
            g=new Game(982);
            g.Tick(default,Right,false);
            for(int i=0;i<10;i++) g.Tick(default,default,false);
            g.Tick(default,new V(0,-1),false);
            Check(g.Shots.Count==1,"buffer respects cooldown");
            for(int i=0;i<6;i++) g.Tick(default,default,false);
            Check(g.Shots.Count==2 && g.Shots[1].Speed.Y<0,"buffered tap");
        }

        static void Mastery()
        {
            for(int i=0;i<Game.Links.Length;i++)
            {
                var g=new Game(915,(Hero)i) { Kills=17 };
                Check(!g.Learn(false),"early learning");
                g.Kills=18;
                Check(g.Learn(false) && g.Interval(i)==8 && !g.Learn(true),"first rank");
                g.Kills=65;
                g.Hp--;
                Check(g.Learn(true) && g.MaxHp==g.Stats.Hp+1 && g.Hp==g.Stats.Hp,"heart rank");
                var link=Game.Links[i];
                Give(g,link.a,link.a);
                Check(!g.Linked(i),"duplicate ingredient");
                Give(g,link.b);
                Check(g.Interval(i)==7,"native link");
                g.Kills=115;
                var bytes=g.Snapshot();
                g=Game.Restore(bytes);
                Check(g.Points==1 && g.HeartRank==1 && g.Interval(i)==7 &&
                    g.Snapshot().SequenceEqual(bytes),"mastery save");
                Check(g.Learn(false) && g.Interval(i)==5 && !g.Learn(true),"rank cap");
                bytes[15]|=7;
                try { Game.Restore(bytes); Check(false,"overspent save"); }
                catch(System.IO.InvalidDataException) { }

                g=new Game(916,(Hero)((i+1)%6)) { Kills=115 };
                Give(g,link.b,link.a);
                Target(g,390);
                Check(!g.Learn(false) && g.Interval(i)==9,"borrowed art");
                int shots=0;
                for(int tick=0;tick<300 && shots<9;tick++)
                {
                    g.Tick(default,Right,false);
                    if((g.Events&Cue.Shot)!=0) shots++;
                    if(shots<9) Check(g.Ripples.Count==0,"premature signature");
                }
                Check(shots==9 && g.Ripples.Any(r=>r.color==Catalog.Heroes[i].Color),"signature "+i);
                Check(i switch {
                    0 => g.Beams.Any(b=>b.Color==0xffda63),
                    1 => g.Shots.Count(s=>s.Secondary && s.Bounces==2)==2,
                    2 => g.Shots.Any(s=>s.Secondary && s.Pierces==3),
                    3 => g.Beams.Count>0,
                    4 => g.Shots.Count(s=>s.Icy)==3,
                    _ => g.Shots.Count(s=>s.Secondary)==8
                },"signature effect "+i);
                g.StudyRow=i%2;
                new PixelScene().Draw(g);
            }
        }

        public static void Run()
        {
            Mastery();
            Resonances();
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
            var masks=new HashSet<ulong>();
            var art=new PixelScene(2);
            var listed=new HashSet<ItemInfo>();
            for(int page=0;page<Game.BookPages;page++)
            {
                g.Book=page;
                view.Draw(g);
                for(int j=0;j<Game.Rows;j++)
                {
                    var entry=Game.Entry(page,j,out bool active);
                    if(entry==null) continue;
                    Check(listed.Add(entry),"duplicate entry");
                    // Compare actual silhouettes, ignoring tint.
                    for(int y=0;y<40;y++) Array.Clear(art.Frame,y*art.RasterWidth,40);
                    art.Icon(entry.Id,active,10,PixelScene.Height-10,2);
                    ulong mask=0;
                    for(int y=0;y<40;y++)
                    for(int x=0;x<40;x++)
                        if(art.Frame[y*art.RasterWidth+x]!=0) mask=unchecked(mask*65599+(ulong)(1+x+y*40));
                    Check(mask!=0 && masks.Add(mask),"missing or duplicate art "+entry.Name);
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
