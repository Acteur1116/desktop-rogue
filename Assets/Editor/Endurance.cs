using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DesktopRogue
{
    // The driver inspects the map, spends points in safe rooms and moves via Tick inputs.
    internal static class Endurance
    {
        static readonly V[] Moves={new V(1,0),new V(0,1),new V(-1,0),new V(0,-1),
            new V(1,1),new V(-1,1),new V(-1,-1),new V(1,-1),default};

        static V Aim(V diff)
        {
            float x=Math.Abs(diff.X),y=Math.Abs(diff.Y);
            return new V(x<y*.414f?0:Math.Sign(diff.X),y<x*.414f?0:Math.Sign(diff.Y));
        }

        static V Dodge(Game g,Enemy target)
        {
            V best=default;
            float high=float.MinValue;
            foreach(var input in Moves)
            {
                V delta=input.Unit*(g.Speed*.1f);
                float score=0;
                for(int i=1;i<=3;i++)
                {
                    V p=g.Player+delta*i;
                    if(!g.Here.Inside(p,8)) score-=40;
                    foreach(var rock in g.Here.Rocks)
                        if((rock-p).Length<18) score-=65;
                    foreach(var e in g.Here.Enemies)
                    {
                        float d=(e.Pos-p).Length-e.Radius;
                        if(d<32) score-=3*(32-d);
                    }
                    foreach(var s in g.Shots)
                    {
                        if(!s.Hostile) continue;
                        float d=(s.Pos+s.Speed*(i*.1f)-p).Length;
                        if(d<20) score-=6*(20-d);
                    }
                    foreach(var patch in g.Here.Patches)
                        if((patch-p).Length<=23 && g.Pulse>1.6f) score-=30;
                    V diff=target.Pos-p,axis=Aim(diff).Unit;
                    score-=Math.Abs(diff.X*axis.Y-diff.Y*axis.X)*.7f+Math.Abs(diff.Length-74)*.35f;
                }
                if(score>high) { high=score; best=input; }
            }
            return best;
        }

        // Flood from a safe point just inside the desired exit, avoiding remaining rocks.
        static V Navigate(Game g,V goal,bool precise=false)
        {
            if((goal-g.Player).Length<21) return Aim(goal-g.Player);
            var q=new Queue<V>();
            var seen=new HashSet<(int,int)>();
            q.Enqueue(goal);
            while(q.Count>0)
            {
                V p=q.Dequeue();
                if((p-g.Player).Length<13)
                {
                    var steer=Aim(p-g.Player);
                    V step=g.Player+steer.Unit*(g.Speed*Game.Step*4);
                    if(!precise || g.Here.Rocks.All(r=>(r-step).Squared>=17*17)) return steer;
                }
                foreach(V m in Room.Directions)
                {
                    V to=p+m*(precise?7:10);
                    if(!g.Here.Inside(to,8) || !seen.Add(((int)to.X,(int)to.Y))) continue;
                    if(g.Here.Rocks.All(r=>(r-to).Squared>(precise?18*18:19*19))) q.Enqueue(to);
                }
            }
            return Aim(goal-g.Player);
        }

        // Use the actual movement distance for four ticks to recover from a blocked tangent.
        internal static V GridStep(Game g,V goal)
        {
            float step=g.Speed*Game.Step*4;
            var queue=new Queue<(int x,int y,V first)>();
            var seen=new HashSet<(int,int)> { (0,0) };
            queue.Enqueue((0,0,default));
            while(queue.Count>0)
            {
                var (x,y,first)=queue.Dequeue();
                V p=g.Player+new V(x*step,y*step);
                foreach(var dir in Room.Directions)
                {
                    int a=x+(int)dir.X,b=y+(int)dir.Y;
                    V to=g.Player+new V(a*step,b*step);
                    if(!g.Here.Inside(to,7) || seen.Contains((a,b))) continue;
                    // An arc can clip the rim of a rock on tick one or three
                    // even when both the midpoint and destination are free.
                    bool clear=true;
                    V sample=p;
                    for(int tick=0;tick<4 && clear;tick++)
                    {
                        sample+=dir*(g.Speed*Game.Step);
                        if(!g.Here.Inside(sample,7)) clear=false;
                        foreach(var rock in g.Here.Rocks)
                            if((sample-rock).Squared<17*17) { clear=false; break; }
                    }
                    if(!clear) continue;
                    V input=first.Squared==0?dir:first;
                    if((goal-to).Length<10) return input;
                    seen.Add((a,b));
                    queue.Enqueue((a,b,input));
                }
            }
            return Navigate(g,goal,true);
        }

        static string Play(int seed,Hero hero,int path)
        {
            var g=new Game(seed,hero);
            var previous=g.Here;
            int entered=0,peak=0,walking=0;
            V move=default;
            for(int tick=0;tick<48000 && g.State==Phase.Playing;tick++)
            {
                if(g.Here.Clear && g.Points>0) g.Learn(g.ArtRank==1 && g.HeartRank==0);
                if(previous!=g.Here) { previous=g.Here; entered=tick; walking=0; }
                if(tick-entered>3600)
                {
                    string Point(V v) => $"({v.X:F1},{v.Y:F1})";
                    UnityEngine.Debug.LogWarning($"Timeout {seed}: {g.Here.Shape} ({g.Here.ExtX},{g.Here.ExtY}), " +
                        $"player {Point(g.Player)}, moving {Point(move)}, " +
                        "targets "+string.Join(" ",g.Here.Enemies.Select(e=>e.Kind+Point(e.Pos)))+
                        " rocks "+string.Join(" ",g.Here.Rocks.Select(Point)));
                    break;
                }
                if(!g.Here.Clear)
                {
                    var target=g.Here.Enemies[0];
                    foreach(var enemy in g.Here.Enemies)
                        if((enemy.Pos-g.Player).Length<(target.Pos-g.Player).Length) target=enemy;
                    if(tick%4==0 || entered==tick)
                    {
                        move=Dodge(g,target);
                        if(target.Kind!=Monster.Keeper && tick-entered>240)
                        {
                            if(target.Kind==Monster.Totem && tick-entered>960)
                            {
                                V flank=target.Pos;
                                float best=float.MaxValue;
                                foreach(var direction in Moves)
                                {
                                    if(direction.Length==0) continue;
                                    V point=target.Pos+direction.Unit*54;
                                    if(!g.Here.Inside(point,10)) continue;
                                    bool blocked=false;
                                    foreach(V rock in g.Here.Rocks)
                                        for(int n=1;n<=6;n++)
                                            if((target.Pos+direction.Unit*(n*9)-rock).Length<20) blocked=true;
                                    if(blocked) continue;
                                    float cost=(point-g.Player).Length;
                                    if(cost<best) { best=cost; flank=point; }
                                }
                                move=(flank-g.Player).Length<=10?default:
                                    tick-entered>1800?GridStep(g,flank):Navigate(g,flank,true);
                            }
                            else if((tick-entered)%300<135 && (target.Pos-g.Player).Length>49)
                                move=Navigate(g,target.Pos);
                            else if(tick-entered>600 && tick%300>160)
                                move=Navigate(g,Room.Center+Room.Directions[(tick/300)%4]*60);
                        }
                    }
                    V diff=target.Pos-g.Player;
                    bool bomb=(diff.Length<75 && (target.Kind==Monster.Keeper || tick-entered>270)) || (tick-entered>660 && tick%180==0 && g.Here.Rocks.Count>0);
                    bool use=g.Active!=Charm.Bloom || g.Hp<=g.MaxHp-2;
                    g.Tick(move,Aim(diff),bomb,use && g.Charge==Game.MaxCharge);
                }
                else if(g.Here.Kind==RoomKind.Boss)
                {
                    int branch=(path>>(g.Floor-1))&1;
                    var portal=g.Here.Drops.First(d=>d.Kind==Loot.Portal && d.Id==branch);
                    V diff=portal.Pos-g.Player;
                    g.Tick(diff.Length<2?new V(1,0):Aim(diff),default,false);
                }
                else
                {
                    walking++;
                    Room next=g.Rooms.First(r=>r.Kind==RoomKind.Boss);
                    while(next.Depth>g.Here.Depth+1)
                        next=next.Exits.First(r=>r!=null && r.Kind!=RoomKind.Secret && r.Depth==next.Depth-1);
                    int d=Array.IndexOf(g.Here.Exits,next);
                    if(d<0) throw new InvalidOperationException("Off route");
                    V goal=g.Here.Door(d)-Room.Directions[d]*12;
                    // Near a doorway, the four-tick grid can oscillate either side of the
                    // staging point. If already in the door radius, walk straight out.
                    if((goal-g.Player).Length<10 || (walking>300 && (g.Here.Door(d)-g.Player).Length<18))
                        move=Room.Directions[d];
                    else if(tick%4==0 || tick==entered) move=walking>180?GridStep(g,goal):Navigate(g,goal);
                    g.Tick(move,default,tick-entered>800 && tick%240==0 && g.Here.Rocks.Count>0);
                }
                peak=Math.Max(peak,g.Shots.Count);
            }
            return string.Join(",",seed,(int)hero,path,g.State,g.Floor,g.Kills,(int)g.Time,peak,g.Here.Kind);
        }

        public static string Run() => Report(18);

        public static string Matrix(int firstSeed=1600) => Report(96,firstSeed);

        static string Report(int count,int firstSeed=1600)
        {
            var result=new StringBuilder("seed,hero,path,result,floor,kills,seconds,peakShots,room\n");
            for(int i=0;i<count;i++) result.AppendLine(Play(firstSeed+i,(Hero)(i%6),count==18?i%16:i/6));
            return result.ToString();
        }
    }
}
