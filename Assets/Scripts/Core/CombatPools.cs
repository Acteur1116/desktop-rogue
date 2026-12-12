using System.Collections.Generic;

namespace DesktopRogue
{
    // Run-scoped pools have bounded retention. No static references survive a restart.
    internal sealed class Reuse<T> where T:class,new()
    {
        readonly Stack<T> free=new Stack<T>();
        readonly int limit;
        public Reuse(int limit) { this.limit=limit; }
        public int Available => free.Count;
        public T Rent() => free.Count>0 ? free.Pop() : new T();
        public void Return(T value)
        {
            if(free.Count<limit) free.Push(value);
        }
    }

    internal sealed partial class Game
    {
        readonly Reuse<Shot> ammo=new Reuse<Shot>(256);
        readonly Reuse<Spark> particles=new Reuse<Spark>(384);
        readonly Reuse<Enemy> enemies=new Reuse<Enemy>(80);

        void RemoveShot(int i)
        {
            var shot=Shots[i];
            Shots.RemoveAt(i);
            shot.HitTargets?.Clear();
            ammo.Return(shot);
        }

        void ClearShots(bool hostileOnly=false)
        {
            for(int i=Shots.Count-1;i>=0;i--)
                if(!hostileOnly || Shots[i].Hostile) RemoveShot(i);
        }

        void ReleaseEnemy(Enemy enemy)
        {
            // A recycled instance may become a new spore child within the same frame.
            foreach(var shot in Shots) shot.HitTargets?.Remove(enemy);
            enemies.Return(enemy);
        }

        void ReleaseFloor()
        {
            if(Rooms==null) return;
            ClearShots();
            foreach(var room in Rooms)
            {
                foreach(var enemy in room.Enemies) enemies.Return(enemy);
                room.Enemies.Clear();
            }
        }

        int Bonus(Relic relic) => Count(relic)*(int)Catalog.Items[(int)relic].Power;
        float Power(Relic relic) => Count(relic)*Catalog.Items[(int)relic].Power;
    }
}
