using System;
using System.Linq;

namespace DesktopRogue
{
    internal static class ContentChecks
    {
        // Captured from the v0.1 Windows assembly. Oracle, seed 90210, second chapter (right).
        const string Legacy="YmABAAMAAAACAAAAAQAAAAAAAAAAAHBDAAAoQwQAAAAFAAAAAAAAAB0AAAADAAAAAAAAAAMAAAADAAAAAAAAAAAAAAAAAEA/AQAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAmy3OZQEAAQAAAAAAAAAASefFQgAAAAMAAAAAAL5DAABSQwAAyEIAAPxCAABAQwAAXEMAAAAAzM3uSAAAAAQAAAAAAMhCAABSQwAAvkMAAPxCAABAQwAA6EIAAJBDAABcQwAAAAAl9f0wAAAAAgAAAAAAyEIAAFJDAAC+QwAA/EIAAAAAZSLuBQAAAQAAAAACAAAAAwAAAAsAAAAAAAAAAAAuQwAAKEMDAAAABwAAAAAAAAAAAJlDAAAoQxjw1jEAAAADAAAAAADIQgAAUkMAAL5DAAD8QgAAkEMAAFxDAAAAAIzbnS0AAAAAAAAAAAAAAG94I2YAAAADAAAAAAC+QwAAUkMAAMhCAAD8QgAAQEMAAFxDAAAAAJ4PFFoAAAEAAAAABAAAAAEAAAAAAAAAAgAAAAAAtEIAAChDAwAAAAQAAAAFAAAAAABwQwAAKEMCAAAAAAAAAAIAAAAAAMNDAAAoQwUAAAADAAAABAAAAAAAnEMAANxCYRcyHAABAQAAAAADAAAAAwAAAAcAAAAAAAAAAABwQwAAKEMCAAAAAAAAAAAAAAAAAC5DAAAoQwAAAAAAAAAAAAAAAAAAmUMAAChD";

        static void Check(bool condition,string message)
        {
            if(!condition) throw new InvalidOperationException("Content: "+message);
        }

        static void Reject(Action<ContentData> change)
        {
            var broken=new ContentData();
            change(broken);
            try { broken.Validate(); }
            catch(InvalidOperationException) { return; }
            throw new InvalidOperationException("Invalid content accepted");
        }

        static Game Pair(int first,int second)
        {
            var game=new Game(281);
            foreach(int id in new[]{first,second})
            {
                game.Here.Drops.Add(new Drop(Loot.Relic,game.Player,0,id));
                game.Tick(default,default,false);
            }
            Check(game.Inventory.Sum()==2 && game.Inventory[first]==1 && game.Inventory[second]==1,"pair pickup");
            return game;
        }

        public static void Pairs()
        {
            for(int i=0;i<Catalog.Items.Length;i++)
            for(int j=i+1;j<Catalog.Items.Length;j++)
            {
                var a=Pair(i,j);
                var b=Pair(j,i);
                Check(a.Snapshot().SequenceEqual(b.Snapshot()),"pickup order "+i+"/"+j);
                var restored=Game.Restore(b.Snapshot());
                restored.Pause();
                a.Tick(default,new V(1,0),false);
                restored.Tick(default,new V(1,0),false);
                Check(a.FireDelay==restored.FireDelay && a.Speed==restored.Speed &&
                    a.Shots.Count==restored.Shots.Count && a.Shots.Count>0,"pair stats");
                for(int n=0;n<a.Shots.Count;n++)
                {
                    Shot x=a.Shots[n],y=restored.Shots[n];
                    Check(x.Damage==y.Damage && x.Pierces==y.Pierces && x.Bounces==y.Bounces &&
                        (x.Speed-y.Speed).Length<.001f,"pair shot");
                }
            }
        }

        public static void Run()
        {
            Reject(d=>d.Heroes[1].Id=0);
            Reject(d=>d.Monsters[1].Speed=float.NaN);
            Reject(d=>d.Regions[0].Enemies=new[]{Monster.Keeper});
            Reject(d=>d.ShrinePool=new[]{Relic.Ruby,Relic.Ruby});
            Reject(d=>d.Items[0].Power=.5f);
            Reject(d=>d.Charms[1].Description="");
            var legacy=Convert.FromBase64String(Legacy);
            Check(Game.Restore(legacy).Snapshot().SequenceEqual(legacy),"v0.1 save round trip");
            var data=new ContentData();
            data.Heroes[3].Hp=8;
            data.Heroes[3].Bombs=8;
            data.Items[(int)Relic.Ruby].Power=7;
            data.Charms[0].Power=3;
            data.Monsters[0].Hp=17;
            data.Regions[0].Enemies=new[]{Monster.Wisp};
            Catalog.Use(data);
            var old=Game.Restore(legacy);
            Check(old.MaxHp==8 && old.Hp==7 && old.Coins==29 && old.Location==Region.Canal,"hp rebalance");
            var g=new Game(24,Hero.Oracle);
            g.Inventory[0]=1;
            Check(g.Damage==9 && g.Bombs==8 && Catalog.Items[0].Effect.Contains("7"),"configured stats");
            Check(g.Rooms.Where(r=>r.Kind==RoomKind.Battle).SelectMany(r=>r.Enemies)
                .All(e=>e.Kind==Monster.Wisp && e.MaxHp==18),"configured wave");
            g.Active=Charm.Bloom;
            g.Hp=1;
            g.Tick(default,default,false,true);
            Check(g.Hp==4,"configured active");

            var free=new Reuse<Enemy>(1);
            var enemy=free.Rent().Reset(Monster.Beetle,new V(42,80),1,1);
            enemy.Dash=enemy.Flash=enemy.Windup=enemy.Chill=1;
            enemy.Pattern=5;
            enemy.Velocity=new V(4,9);
            free.Return(enemy);
            free.Return(new Enemy());
            var fresh=free.Rent().Reset(Monster.Wisp,new V(100,80),1,.2f);
            Check(fresh==enemy && free.Available==0 && fresh.Pattern==0 && fresh.Velocity.Length==0 &&
                fresh.Dash+fresh.Flash+fresh.Windup+fresh.Chill==0 && fresh.Hp==18,"stale pooled enemy");

            g=new Game(35,Hero.Bulwark);
            var right=new V(1,0);
            g.Here.Enemies.Add(new Enemy(Monster.Wisp,g.Player+right*10,1,1){Hp=1});
            g.Here.Enemies.Add(new Enemy(Monster.Totem,g.Player+right*100,1,5));
            g.Tick(default,right,false);
            var shot=g.Shots.Single();
            Check(shot.HitTargets.Count==0,"released enemy retained");
            var sparks=g.Sparks.ToArray();
            for(int i=0;i<65;i++) g.Tick(default,default,false);
            Check(g.Shots.Count==0 && g.Sparks.Count==0,"effect lifetime");
            g.Tick(default,right,true);
            Check(g.Shots.Single()==shot && shot.Pierces==1 && shot.HitTargets.Count==0,"shot reuse");
            Check(g.Sparks.Any(s=>sparks.Contains(s)),"particle reuse");
        }
    }
}
