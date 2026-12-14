using System;
using System.Linq;

namespace DesktopRogue
{
    internal static class EcologyChecks
    {
        static void Check(bool pass,string name)
        {
            if(!pass) throw new InvalidOperationException("Ecology: "+name);
        }

        public static void Run()
        {
            foreach(var shape in new[]{RoomShape.Cross,RoomShape.Tee})
            {
                var g=new Game(263);
                var room=g.Here=g.Rooms.Single(r=>r.Shape==shape);
                room.Visited=true;
                room.Enemies.Clear();
                var foe=new Enemy(Monster.Totem,g.Node(1),1,100){Hp=32};
                room.Enemies.Add(foe);
                g.Invincible=0;
                g.RoomTime=2.2f;
                g.Player=g.Node(0);
                int hp=g.Hp;
                for(int i=0;i<44;i++) g.Tick(default,default,false);
                Check(g.Hp==hp && foe.Hp==32,"premature pulse");
                for(int i=0;i<10;i++) g.Tick(default,default,false);
                Check(g.Hp==hp-1 && foe.Hp==27,"one shared pulse");
                g.Player=room.Plate;
                g.Tick(default,default,false);
                Check(g.PlateDown && foe.Frozen>0,"switch");
                g.Player=g.Node(0);
                for(int i=0;i<225;i++) g.Tick(default,default,false);
                Check(foe.Hp==27 && g.Hp==hp-1,"disarmed circuit");
                foreach(int side in new[]{-1,1})
                {
                    g.Player=Room.Center+new V(76*side,78);
                    for(int i=0;i<25;i++)
                        g.Tick(new V(side,0),i==0?new V(side,0):default,false);
                    Check(room.Inside(g.Player,7) && g.Shots.Count==0,"inner wall");
                    Check(room.Notch(Room.Center+new V(side*120,-84))==(shape==RoomShape.Cross),"tee opening");
                }
                foe.Hp=0;
                g.Tick(default,default,false);
                var saved=Game.Restore(g.Snapshot());
                Check(saved.Here.Shape==shape && saved.Here.Clear,"clockwork save");
            }

            var run=new Game(145);
            for(int floor=1;floor<=5;floor++)
            {
                var here=run.Here=run.Rooms.Single(r=>r.Kind==RoomKind.Sentinel);
                here.Visited=true;
                run.Player=new V(120,168);
                run.Invincible=10;
                var e=here.Enemies.Single();
                e.Cooldown=0;
                run.Tick(default,default,false);
                Check(e.Pattern==1 && (floor==5?run.Seals.Count>0:run.Shots.Count>0),"sentinel cast");
                e.Hp=e.MaxHp/2;
                run.Tick(default,default,false);
                Check(e.Ascended,"sentinel second phase");
                e.Hp=0;
                run.Tick(default,default,false);
                Check(run.Floor==floor && run.State==Phase.Playing && here.Drops.Count==2 &&
                    Game.Restore(run.Snapshot()).Here.Clear,"sentinel loot");
                run.Here=run.Rooms.Single(r=>r.Kind==RoomKind.Boss);
                run.Here.Enemies[0].Hp=0;
                run.Tick(default,default,false);
                if(floor==5) break;
                for(int i=0;i<40;i++) run.Tick(default,default,false);
                run.Player=run.Here.Drops[0].Pos;
                run.Tick(new V(1,0),default,false);
            }
            for(int i=0;i<Game.Recipes.Length;i++)
            {
                var g=new Game(173);
                var r=Game.Recipes[i];
                g.Inventory[(int)r.first]=g.Inventory[(int)r.second]=1;
                Check(g.Ingredients(i)==2,"partial recipe");
                g.Inventory[(int)r.third]=1;
                Check(g.Ingredients(i)==3 && g.Resonance.Contains(r.name),"complete recipe");
                var e=new Enemy(Monster.Totem,new V(394,168),1,99){Hp=200};
                g.Here.Enemies.Add(e);
                if(i==3)
                {
                    g.Tick(default,default,false);
                    Check(g.Shots.Count==3 && g.Shots.All(s=>s.Secondary),"flock");
                }
                if(i==4)
                {
                    for(int j=0;j<33;j++) g.Tick(default,new V(1,0),false);
                    Check(g.Shots.Count(s=>s.Secondary && s.Bounces==2)==2,"refraction");
                }
                if(i==5)
                {
                    g.Invincible=0;
                    g.Shield=1;
                    g.Shots.Add(new Shot{Pos=Room.Center,Hostile=true,Life=1});
                    g.Shots.Add(new Shot{Pos=new V(300,168),Hostile=true,Life=1});
                    g.Tick(default,default,false);
                    Check(g.Shield==0 && g.Hp==g.MaxHp && g.Shots.Count==0,"shield purge");
                }
            }
        }
    }
}
