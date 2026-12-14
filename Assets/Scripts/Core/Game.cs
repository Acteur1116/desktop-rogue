using System;
using System.Collections.Generic;
using System.Linq;

namespace DesktopRogue
{
    internal enum Phase { Playing, Paused, Lost, Won, Select, Atlas }

    internal sealed class Shot
    {
        public V Pos, Speed;
        public int Damage;
        public float Life;
        public bool Hostile, Secondary, Icy;
        public int Pierces, Bounces, Curve;
        public float Age;
        public List<Enemy> HitTargets;
    }

    internal sealed class Spark
    {
        public V Pos, Speed;
        public float Life;
        public int Color;
    }

    internal sealed partial class Game
    {
        public Cue Events { get; private set; }
        public int Branches { get; private set; }
        public readonly Hero Character;
        public HeroInfo Stats => Catalog.Heroes[(int)Character];
        public Region Location { get; private set; }
        public Chapter Area => Catalog.Regions[(int)Location];
        public Charm Active;
        public const int MaxCharge = 3;
        public int Charge = MaxCharge, Shield;
        public float Haste, RoomTime;
        public float Pulse => RoomTime % 3;
        public int Count(Relic id) => Inventory[(int)id];
        public const float Step = 1f / 60;
        public readonly List<Shot> Shots = new List<Shot>();
        public readonly List<Spark> Sparks = new List<Spark>();
        public readonly int[] Inventory = new int[Catalog.Items.Length];
        readonly Random fx = new Random();
        readonly Random rng;
        public readonly int Seed;
        public List<Room> Rooms;
        public Room Here;
        public Phase State;
        public V Player, Aim = new V(0,1);
        public bool HasKey
        {
            get
            {
                bool found=false;
                foreach(var room in Rooms)
                {
                    if(room.Kind==RoomKind.Trial && room.Visited) return false;
                    if(room.Kind==RoomKind.Battle && room.Clear) found=true;
                }
                return found;
            }
        }
        public const int BagRows=15;
        public int BagPages
        {
            get
            {
                int occupied=0;
                foreach(int amount in Inventory) if(amount>0) occupied++;
                return Math.Max(1,(occupied+BagRows-1)/BagRows);
            }
        }
        public int RelicCount
        {
            get
            {
                int total=0;
                foreach(int n in Inventory) total+=n;
                return total;
            }
        }
        public int Floor, Hp, MaxHp, Coins, Bombs, Kills;
        public float Invincible, Time, MessageTime, Blast, Shake;
        public V BlastOrigin;
        public bool Intro = true, Walking;
        public string Message = "";
        float fireTimer, portalDelay;
        bool triggerDown, queuedShot, purge;
        public float Recoil { get; private set; }
        public V Facing { get; private set; }
        public V Look { get; private set; }
        public float Flinch { get; private set; }
        public bool Guarded { get; private set; }
        public readonly List<(V pos,V axis,float start,int tint,bool killed)> Impacts =
            new List<(V,V,float,int,bool)>(48);
        void Impact(V pos,V axis,int tint,bool killed)
        {
            if(Impacts.Count>=48) Impacts.RemoveAt(0);
            Impacts.Add((pos,axis,Time,tint,killed));
        }
        public int Damage => Stats.Damage + Bonus(Relic.Ruby) + ConditionalDamage();
        public float FireDelay => Math.Max(.085f, Stats.Delay * (float)Math.Pow(1-Catalog.Items[(int)Relic.Feather].Power/100.0,Count(Relic.Feather)) *
            (Haste > 0 ? .55f : 1)*(1+.25f*Count(Relic.Heavy)));
        public int Speed => Stats.Speed + Bonus(Relic.Bell) + (Here!=null && !Here.Clear?Bonus(Relic.Sprint):0);

        readonly bool classic,singleCell,annexes,stars;
        public readonly bool Night, Ecology, Packs;
        public Game(int seed, Hero character = Hero.Lantern) : this(seed,character,false) { }

        internal Game(int seed, Hero character,bool classic,bool singleCell=false,bool annexes=true,bool stars=true,bool night=true,bool ecology=true,bool packs=true)
        {
            this.classic=classic;
            this.singleCell=singleCell || classic;
            this.annexes=annexes && !this.singleCell;
            this.stars=stars && this.annexes;
            Night=night && this.stars;
            Ecology=ecology && Night;
            Packs=packs && Ecology;
            Character = character;
            Hp = MaxHp = Stats.Hp;
            Active = Stats.Active;
            Bombs = Stats.Bombs;
            Seed = seed;
            rng = new Random(seed);
            NextFloor(0);
        }

        void NextFloor(int branch)
        {
            ReleaseFloor();
            Location = Catalog.Route(++Floor,branch);
            if (branch == 1) Branches |= 1 << (Floor-2);
            Rooms = Dungeon.Generate(rng,Floor,branch,enemies,classic,singleCell,annexes,stars,Night,Ecology,Packs);
            Shield = Bonus(Relic.Halo);
            Hp=Math.Min(MaxHp,Hp+Bonus(Relic.Alms));
            Enter(Rooms[0], Room.Center);
        }

        void RevealStars()
        {
            if(!stars || !Rooms.Exists(r=>r.Kind==RoomKind.Spring && r.Visited) ||
                !Rooms.Exists(r=>r.Kind==RoomKind.Forge && r.Visited)) return;
            var gate=Rooms.Find(r=>r.Kind==RoomKind.Observatory);
            if(!gate.Sealed) return;
            gate.Sealed=false;
            Events|=Cue.Secret;
            Notify("双灯已亮  ·  锻坊的星门已开启",3);
        }

        void Enter(Room room, V pos)
        {
            Here = room;
            if(room.Kind==RoomKind.Secret) RevealGate();
            ResetCombat();
            Events |= room.Guardian && !room.Clear ? Cue.Boss : Cue.Door;
            Here.Visited = true;
            Player = pos;
            Invincible = Math.Max(Invincible, .75f);
            ClearShots();
            foreach(var spark in Sparks) particles.Return(spark);
            Sparks.Clear();
            Blast = Shake = MessageTime = 0;
            fireTimer = RoomTime = Recoil = 0;
            Facing=Look=default;
            Flinch=0;
            Impacts.Clear();
            triggerDown=queuedShot=false;
            purge=false;
            PlateDown=false;
            lastDischarge=-1;
            if(room.Clockwork && !room.Clear) Notify(Visitors[room.Seed%3]+"  ·  踩下蓝色踏板关闭电阵");
            if(room.Kind==RoomKind.Sentinel && !room.Clear) Notify("巡守  ·  "+Sentinels[Floor-1]);
            if(room.Kind==RoomKind.Spring || room.Kind==RoomKind.Forge) RevealStars();
            if (room.Kind == RoomKind.Start && Floor > 1)
                Notify(Area.Name + "   ·   " + Area.Feature);
        }

        public void ClearTrigger() => triggerDown=queuedShot=false;

        public void Pause()
        {
            if (State == Phase.Playing)
            {
                queuedShot=triggerDown=false;
                State = Phase.Paused;
            }
            else if (State == Phase.Paused || State == Phase.Atlas) State = Phase.Playing;
        }

        internal void Notify(string message, float duration = 1.8f)
        {
            Message = message;
            MessageTime = duration;
        }

        static string KeeperWhisper(Region area) => area switch
        {
            Region.Cellar => "“吱……地窖里的灯，都是我的。”",
            Region.Grotto => "“再走一步，就要碰到我的丝了。”",
            Region.Canal => "“看着这盏灯……再近一点。”",
            Region.Foundry => "“烧尽一切，才算真正醒着！”",
            Region.Crypt => "“嘘……别吵醒躺在里面的人。”",
            Region.Garden => "“花瓣合拢时，你就走不掉了。”",
            Region.Rift => "“光太吵了……闭上眼吧。”",
            Region.Spire => "“软弱者不配拥有黑夜！”",
            Region.Abyss => "“最后一盏灯，归鸦群了。”",
            _ => "第二阶段"
        };

        void Activate()
        {
            if (Charge < MaxCharge) { Notify("法器充能不足，清房可补充"); return; }
            float power=Catalog.Charms[(int)Active].Power;
            switch (Active)
            {
                case Charm.Bloom:
                    if (Hp == MaxHp) { Notify("生命已满"); return; }
                    Hp = Math.Min(MaxHp,Hp+(int)power);
                    break;
                case Charm.Gale:
                    ClearShots(true);
                    Haste = power;
                    break;
                case Charm.Aegis:
                    Invincible = power;
                    break;
                case Charm.Nova:
                    if (Here.Clear) { Notify("房间内没有敌人"); return; }
                    foreach (Enemy enemy in Here.Enemies) Hit(enemy,(int)power);
                    break;
                default:
                    if(!ExtraCharm((int)power)) return;
                    break;
            }
            if(!singleCell && Here.Guardian && !Here.Clear &&
               (Character==Hero.Oracle || Character==Hero.Frost))
                Shield=Math.Min(99,Shield+1);
            Events |= Cue.Charm;
            Charge = 0;
            var charm = Catalog.Charms[(int)Active];
            Burst(Player,charm.Color,18);
            Notify(charm.Name + "   ·   " + charm.Effect);
        }

        public void Tick(V move, V fire, bool bomb, bool activate = false)
        {
            Events = Cue.None;
            if (State != Phase.Playing) return;
            Time += Step;
            RoomTime += Step;
            Haste -= Step;
            MessageTime -= Step;
            Invincible -= Step;
            fireTimer -= Step;
            Recoil=Math.Max(0,Recoil-Step*12f);
            portalDelay -= Step;
            Blast = Math.Max(0, Blast - Step);
            Shake = Math.Max(0, Shake - Step);
            Flinch=Math.Max(0,Flinch-Step);
            for(int i=Impacts.Count-1;i>=0;i--)
                if(Time-Impacts[i].start>=(Impacts[i].killed?.34f:.12f)) Impacts.RemoveAt(i);
            Walking = move.Length > 0;
            if(fire.Squared>0) Look=fire.Unit;
            else if(Walking && Recoil<=0) Look=move.Unit;
            if (Walking || fire.Length > 0 || bomb || activate) Intro = false;
            bool exposed=false;
            if(!Here.Clear)
                foreach(V patch in Here.Patches)
                    if((patch-Player).Squared<=Room.PatchRadius*Room.PatchRadius) { exposed=true; break; }
            if (exposed && Room.Pulses(Area.Ground) && Pulse >= 2.4f) Hurt();
            if (State != Phase.Playing) return;
            Move(move.Unit * (Speed * Step * (exposed && Room.Slows(Area.Ground) ? .58f : 1)));
            if(Here.Clockwork && !Here.Clear && !PlateDown) Circuit();
            if(State!=Phase.Playing) return;
            if(fire.Length>0) Aim=fire.Unit;
            if (activate) Activate();
            TickEffects();
            if (Here.Clear && ThroughDoor(move)) return;
            bool pressed=fire.Squared>0;
            // Buffer only a fresh press during the last five ticks. Releasing a
            // sustained burst must never generate an additional shot.
            if(pressed && !triggerDown && fireTimer<=5*Step) queuedShot=true;
            triggerDown=pressed;
            if ((pressed || queuedShot) && fireTimer<=0)
            {
                queuedShot=false;
                fireTimer=FireDelay;
                Recoil=1;
                Facing=Look=Aim;
                Events |= Cue.Shot;
                OnVolley();
            }
            else if(!pressed) idle+=Step;
            if (bomb && Bombs > 0)
            {
                Events |= Cue.Blast;
                Bombs--;
                Haste=Math.Max(Haste,Power(Relic.Tide));
                Invincible=Math.Max(Invincible,Power(Relic.Shell));
                BlastOrigin = Player;
                Blast = .27f;
                Shake = .16f;
                ClearShots(true);
                BreakContainers(Player,84);
                Here.Rocks.RemoveAll(p => (p - Player).Length <= 84);
                foreach (Enemy enemy in Here.Enemies)
                    if ((enemy.Pos - Player).Length <= 84 + enemy.Radius) Hit(enemy, 12 + Bonus(Relic.Furnace));
                for (int i=0; i<4; i++)
                {
                    var neighbor = Here.Exits[i];
                    if (neighbor != null && neighbor.Kind==RoomKind.Secret && neighbor.Sealed && (Here.Door(i)-Player).Length <= 84)
                    {
                        neighbor.Sealed = false;
                        Events |= Cue.Secret;
                        Notify("暗室已开启");
                    }
                }
                Burst(Player, 0xffce61, 22);
            }
            ResolveSeals();
            if(State!=Phase.Playing) return;
            UpdateShots();
            // Defer removal until the current projectile iteration has completed.
            if(purge) { ClearShots(true); purge=false; }
            if (State != Phase.Playing) return;
            bool fighting = !Here.Clear;
            for (int i = Here.Enemies.Count - 1; i >= 0; --i)
            {
                Enemy enemy = Here.Enemies[i];
                if (enemy.Hp <= 0)
                {
                    Here.Enemies.RemoveAt(i);
                    Kills++;
                    OnKill(enemy);
                    if (enemy.Kind == Monster.Spore)
                        for(int side=-1;side<=1;side+=2)
                        {
                            var child=enemies.Rent().Reset(Monster.Wisp,Constrain(enemy.Pos+new V(12*side,0),8),Floor,.7f);
                            child.Hp=child.MaxHp=2;
                            Here.Enemies.Add(child);
                        }
                    Impact(enemy.Pos,(enemy.Pos-Player).Unit,enemy.Kind==Monster.Keeper?0xffdf91:0xff8256,true);
                    Burst(enemy.Pos,0xff756f,12);
                    ReleaseEnemy(enemy);
                }
                else UpdateEnemy(enemy);
                if (State != Phase.Playing) return;
            }
            if(purge) { ClearShots(true); purge=false; }
            if (fighting && Here.Clear) Reward();
            else if (Here.Clear) Collect();
            for (int i = Sparks.Count - 1; i >= 0; i--)
            {
                Spark p = Sparks[i];
                p.Pos += p.Speed * Step;
                p.Speed *= .91f;
                p.Life -= Step;
                if (p.Life <= 0) { Sparks.RemoveAt(i); particles.Return(p); }
            }
        }

        V Constrain(V p, int radius)
        {
            return Here.Clamp(p,radius);
        }

        bool Blocked(V p, float radius)
        {
            foreach (V rock in Here.Rocks)
                if ((rock - p).Squared < (radius+10)*(radius+10)) return true;
            return false;
        }

        void Move(V delta)
        {
            V p = Constrain(Player + new V(delta.X,0), 7);
            if (!Blocked(p, 7)) Player = p;
            p = Constrain(Player + new V(0,delta.Y), 7);
            if (!Blocked(p, 7)) Player = p;
        }

        bool ThroughDoor(V move)
        {
            for (int i = 0; i < 4; i++)
            {
                Room next = Here.Exits[i];
                V d = Room.Directions[i], diff = Here.Door(i) - Player;
                if (next == null || next.Sealed || d.X * move.X + d.Y * move.Y <= 0) continue;
                if (Math.Abs(diff.X * d.X + diff.Y * d.Y) > 7.1f || diff.Length > 19) continue;
                if(next.Kind==RoomKind.Trial && !next.Visited && !HasKey)
                {
                    Notify("试炼锁门  ·  清理一间普通战斗房获得钥匙");
                    return false;
                }
                Enter(next, next.Door((i+2)%4) + d * 13);
                return true;
            }
            return false;
        }

        void Shoot(V pos, V dir, bool hostile, float speed = 236,int damage=0,bool secondary=false)
        {
            int pierces = hostile || secondary ? 0 : Bonus(Relic.Needle) + (Character == Hero.Bulwark ? 1 : 0);
            if (!hostile) speed += Bonus(Relic.Quill);
            var shot=ammo.Rent();
            shot.Pos=pos;
            shot.Secondary=secondary;
            shot.Icy=false;
            shot.Age=0;
            shot.Curve=0;
            shot.Speed=dir*speed;
            shot.Hostile=hostile;
            shot.Pierces=pierces;
            shot.Bounces=hostile || secondary ? 0 : Bonus(Relic.Prism);
            if(pierces>0 && shot.HitTargets==null) shot.HitTargets=new List<Enemy>(4);
            shot.Life=hostile ? 6 : 1.8f+Power(Relic.Long);
            shot.Damage=hostile ? 1 : damage>0?damage:Damage;
            Shots.Add(shot);
        }

        void UpdateShots()
        {
            for (int i = Shots.Count - 1; i >= 0; --i)
            {
                Shot s = Shots[i];
                if (!s.Hostile && (Character == Hero.Oracle || Count(Relic.Snare)>0))
                {
                    float best = 130;
                    V toward = new V();
                    foreach (Enemy enemy in Here.Enemies)
                    {
                        V diff = enemy.Pos - s.Pos;
                        if (diff.Length >= best || enemy.Hp <= 0 || diff.X*s.Speed.X+diff.Y*s.Speed.Y <= 0) continue;
                        toward = diff.Unit;
                        best = diff.Length;
                    }
                    if (best < 130) s.Speed = (s.Speed.Unit + toward*Math.Min(.7f,(Character==Hero.Oracle?.085f:0)+Power(Relic.Snare)/100)).Unit * s.Speed.Length;
                }
                if(s.Curve!=0)
                {
                    float prev=s.Age;
                    s.Age+=Step;
                    s.Speed=s.Speed.Turn(s.Curve*.42f*(float)(Math.Cos(s.Age*16)-Math.Cos(prev*16)));
                }
                s.Pos += s.Speed * Step;
                s.Life -= Step;
                bool wallX = s.Pos.X < Here.Left || s.Pos.X > Here.Right;
                bool wallY = s.Pos.Y < Here.Top || s.Pos.Y > Here.Bottom;
                if(Here.Notch(s.Pos))
                {
                    var prior=s.Pos-s.Speed*Step;
                    wallX=Math.Abs(prior.X-240)<=Here.CornerX;
                    wallY=Math.Abs(prior.Y-168)<=Here.CornerY;
                    if(!wallX && !wallY) { RemoveShot(i); continue; }
                }
                if ((wallX || wallY) && s.Bounces > 0)
                {
                    if (wallX) s.Speed.X *= -1;
                    if (wallY) s.Speed.Y *= -1;
                    s.Pos = Constrain(s.Pos,0);
                    s.Bounces--;
                }
                else if (wallX || wallY) { RemoveShot(i); continue; }
                if (s.Life <= 0 || Blocked(s.Pos,3))
                {
                    RemoveShot(i);
                    continue;
                }
                if(!s.Hostile) BreakContainers(s.Pos,10);
                if (s.Hostile)
                {
                    if ((Player - s.Pos).Squared < 100)
                    {
                        Hurt();
                        RemoveShot(i);
                    }
                }
                else
                {
                    foreach (var e in Here.Enemies)
                    {
                        if (e.Hp <= 0 || (s.Pos - e.Pos).Squared > (e.Radius+3)*(e.Radius+3)) continue;
                        if (s.HitTargets != null && s.HitTargets.Contains(e)) continue;
                        OnImpact(s,e);
                        if (s.Pierces > 0)
                        {
                            s.Pierces--;
                            s.HitTargets.Add(e);
                        }
                        else RemoveShot(i);
                        break;
                    }
                }
            }
        }

        void Hit(Enemy e, int damage)
        {
            if(e.Hp<=0) return;
            e.Hp -= damage+(e.Kind==Monster.Keeper?Bonus(Relic.Hunter):0);
            Events |= Cue.Hit;
            e.Flash = .09f;
            Burst(e.Pos, 0xffb793, 4);
        }

        void Hurt()
        {
            if (Invincible > 0 || Here.Clear) return;
            Guarded=Shield>0;
            Flinch=.25f;
            if (Guarded) Shield--; else Hp--;
            if(Guarded && Shield==0 && Ingredients(5)==3)
            {
                purge=true;
                Ripple(Player,0xffbbcf);
            }
            Events |= Cue.Hurt;
            Invincible = 1.15f+Power(Relic.Veil);
            if(Count(Relic.Spine)>0) foreach(var e in Here.Enemies) Hit(e,Bonus(Relic.Spine));
            Shake = .12f;
            Burst(Player, 0xff4266, 10);
            if (Hp <= 0) { State = Phase.Lost; Events |= Cue.Loss; }
        }

        void UpdateEnemy(Enemy e)
        {
            var info=Catalog.Monsters[(int)e.Kind];
            float speed=info.Speed+Floor*info.SpeedGrowth;
            V before = e.Pos;
            V diff = Player - e.Pos;
            V dir = diff.Unit;
            e.Flash -= Step;
            if(e.Push.Squared>.5f)
            {
                V next=Here.Clamp(e.Pos+e.Push*Step,e.Radius);
                if(!Blocked(next,e.Radius)) e.Pos=next;
                e.Push*=.76f;
            }
            if(e.Frozen>0) { e.Frozen-=Step; return; }
            if(e.Mutation!=0) Mutate(e,dir,ref speed);
            e.Cooldown -= Step;
            if (e.Dash > 0)
            {
                e.Dash -= Step;
                e.Pos += e.Velocity * Step;
            }
            else if (e.Windup > 0)
            {
                e.Windup -= Step;
                if (e.Windup <= 0) e.Dash = .52f;
            }
            else if (e.Kind == Monster.Wisp)
                e.Pos += dir * (speed * Step);
            else if (e.Kind == Monster.Beetle)
            {
                if (e.Cooldown <= 0)
                {
                    e.Velocity = dir * (162 + Floor * 12);
                    Events |= Cue.Warning;
                    e.Windup = .55f;
                    e.Cooldown = 2.5f;
                }
                else e.Pos += dir * (speed * Step);
            }
            else if (e.Kind == Monster.Eye)
            {
                e.Pos += dir * (Math.Sign(diff.Length - 113) * speed * Step);
                if (e.Cooldown <= 0)
                {
                    if(Floor>=3 && ++e.Pattern%2==0)
                    {
                        Shoot(e.Pos,dir.Turn(.21f),true,85);
                        Shoot(e.Pos,dir.Turn(-.21f),true,85);
                    }
                    else Shoot(e.Pos, dir, true, 73 + Floor * 8);
                    e.Cooldown = 1.9f - .12f * Floor;
                }
            }
            else if (e.Kind == Monster.Moth)
            {
                e.Pos += dir.Turn(.92f*(float)Math.Sin(RoomTime*4 + e.MaxHp)) * (speed*Step);
            }
            else if (e.Kind == Monster.Spore)
                e.Pos += dir * (speed*Step);
            else if (e.Kind == Monster.Totem)
            {
                if (e.Cooldown <= 0)
                {
                    for (int i=0; i<4; i++)
                        Shoot(e.Pos,Room.Directions[i].Turn(e.Pattern*(Floor>=4?.3927f:.7854f)),true,78);
                    e.Pattern++;
                    e.Cooldown = 2.45f;
                }
            }
            else if (e.Kind == Monster.Shade)
            {
                e.Pos += dir.Turn(1.15f) * (speed*Step);
                if (e.Cooldown <= 0)
                {
                    Shoot(e.Pos,dir.Turn(.22f),true,88);
                    Shoot(e.Pos,dir.Turn(-.22f),true,88);
                    e.Cooldown=1.95f;
                }
            }
            else if(e.Kind==Monster.Dancer)
            {
                e.Pos+=dir.Turn((e.Pattern%2==0?1:-1)*1.05f)*(speed*Step);
                if(e.Cooldown<=0)
                {
                    e.Pattern++;
                    Shoot(e.Pos,dir,true,84);
                    e.Cooldown=1.65f;
                }
            }
            else if(e.Kind==Monster.Chime)
            {
                if(e.Cooldown>.48f) e.Pos+=dir*(speed*Step);
                if(e.Cooldown<=0)
                {
                    for(int j=0;j<6;j++) Shoot(e.Pos,new V(1,0).Turn(j*1.0472f+e.Pattern*.5236f),true,78);
                    e.Pattern++;
                    e.Cooldown=2.5f;
                }
            }
            else UpdateKeeper(e,dir,speed);
            if (e.Chill > 0)
            {
                e.Pos = before + (e.Pos-before)*.55f;
                e.Chill -= Step;
            }
            e.Pos = Constrain(e.Pos, e.Radius);
            // Slide around rocks so enemies stay in reach of player shots.
            foreach (var rock in Here.Rocks)
            {
                V offset = e.Pos - rock;
                if (offset.Length < 13)
                    e.Pos = rock + (offset.Length < .001f ? new V(1,0) : offset.Unit) * 13;
            }
            if(Here.Notch(e.Pos,e.Radius)) e.Pos=Constrain(e.Pos,e.Radius);
            if ((Player - e.Pos).Length < e.Radius + 6) Hurt();
        }

        // Third beat of a keeper cycle. Positions lock at the warning, never on impact.
        public readonly List<V> Seals=new List<V>(12);
        public float SealDelay { get; private set; }
        public const int SealRadius=16;
        public const float SealWarning=.92f;

        void Inscribe(Enemy keeper)
        {
            Seals.Clear();
            SealDelay=SealWarning;
            Events|=Cue.Warning;
            void Mark(V p)
            {
                if(Here.Inside(p,SealRadius)) Seals.Add(p);
            }
            void Circle(V center,int count,int radius,float angle)
            {
                for(int i=0;i<count;i++) Mark(center+new V(radius,0).Turn(i*6.2831853f/count+angle));
            }
            Mark(Here.Clamp(Player,SealRadius));
            if(Here.Kind==RoomKind.Eclipse)
            {
                Circle(Player,keeper.Ascended?8:5,63,keeper.Pattern*.41f);
                if(keeper.Ascended) Mark(Here.Clamp(Room.Center*2-Player,SealRadius));
                return;
            }
            switch(Location)
            {
                case Region.Cellar:
                    Mark(Player+new V(48,0)); Mark(Player-new V(48,0));
                    break;
                case Region.Grotto:
                    // Radial web anchors. The gaps are wide enough to cross obliquely.
                    int spokes=keeper.Ascended?6:4;
                    for(int i=0;i<spokes;i++) Mark(Player+new V(54,0).Turn(.785398f+i*6.2831853f/spokes));
                    break;
                case Region.Canal:
                    for(int i=1;i<=4;i++) Mark(Player+new V(0,Player.Y<168?i*34:-i*34));
                    break;
                case Region.Foundry:
                    for(int j=-1;j<=1;j+=2)
                    for(int i=-2;i<=2;i++) Mark(Player+new V(38*i,j*56));
                    break;
                case Region.Crypt:
                    foreach(var d in Room.Directions) Mark(Player+d*36);
                    break;
                case Region.Garden:
                    Circle(Player,6,64,keeper.Pattern*.25f);
                    break;
                case Region.Rift:
                    Circle(Room.Center*2-Player,5,42,.62f);
                    break;
                case Region.Spire:
                    Circle(Room.Center,8,78,keeper.Pattern*.24f);
                    break;
                case Region.Abyss:
                    Circle(keeper.Pos,7,56,keeper.Pattern*.4f);
                    for(int i=1;i<=3;i++) Mark(keeper.Pos+(Player-keeper.Pos)*(i*.25f));
                    break;
            }
        }

        void ResolveSeals()
        {
            if(Seals.Count==0) return;
            SealDelay-=Step;
            if(SealDelay>0) return;
            bool touched=false;
            foreach(var p in Seals)
            {
                Burst(p,Area.Accent,6);
                touched|=(Player-p).Squared<=SealRadius*SealRadius;
            }
            Seals.Clear();
            if(touched) Hurt();
        }

        void UpdateKeeper(Enemy e,V dir,float speed)
        {
            if(Here.Kind==RoomKind.Sentinel)
            {
                Patrol(e,dir);
                return;
            }
            bool enraged = e.Hp*2 <= e.MaxHp;
            if(enraged && !e.Ascended)
            {
                e.Ascended=true;
                e.AwakenedAt=Time;
                if(annexes && Shield==0)
                {
                    Shield=1;
                    Ripple(Player,0x80dcff);
                }
                Seals.Clear();
                ClearShots(true);
                e.Pattern=0;
                e.Cooldown=1.05f;
                Events|=Cue.Warning;
                Notify(Here.Kind==RoomKind.Eclipse?"蚀月织王  ·  重影降临":Area.Keeper+"  ·  "+KeeperWhisper(Location), 2.4f);
                Burst(e.Pos,Area.Accent,18);
            }
            V advance=Here.Kind==RoomKind.Boss ? Stalk(e,dir) : dir;
            e.Pos += advance * (speed*Step);
            if (e.Cooldown > 0) return;
            int pattern = e.Pattern++;
            e.Cooldown = (enraged ? 1.24f : 1.62f) - .08f*Floor;
            if(!singleCell && Floor>=3) e.Cooldown+=.14f;
            if(Here.Kind==RoomKind.Eclipse)
            {
                EclipseCast(e,dir,pattern);
                return;
            }
            if(annexes && pattern%3==2)
            {
                Inscribe(e);
                e.Cooldown=Math.Max(e.Cooldown,SealWarning+.24f);
                return;
            }
            if(enraged && pattern%3==0)
            {
                Signature(e,dir,pattern);
                return;
            }
            if(Here.Kind==RoomKind.Boss && BeastAttack(e,dir,pattern)) return;
            if (pattern%3 == 0)
            {
                for (int i=0; i<7+Floor; i++)
                    Shoot(e.Pos, dir.Turn(i*6.283185f/(7+Floor)+pattern*.24f), true, 66+Floor*3);
                return;
            }
            switch (Location)
            {
                case Region.Grotto:
                case Region.Abyss:
                    if (pattern%3 == 1)
                    {
                        e.Velocity = dir * (175+Floor*10);
                        Events |= Cue.Warning;
                        e.Windup = .65f;
                        return;
                    }
                    break;
                case Region.Foundry:
                case Region.Spire:
                    int rays = Location == Region.Spire ? 12 : 8;
                    for (int j=0; j<rays; j++)
                        Shoot(e.Pos, new V(1,0).Turn(j*6.283185f/rays + .34f*pattern),true,102);
                    return;
                case Region.Canal:
                case Region.Rift:
                    for (int i=-2; i<=2; i++)
                        Shoot(e.Pos,dir.Turn(i*.32f),true, i%2==0 ? 75 : 118);
                    return;
                case Region.Garden:
                case Region.Crypt:
                    for (int side=-1; side<=1; side+=2)
                    {
                        V p = Constrain(e.Pos + new V(29*side,0),4);
                        V aim = (Player-p).Unit;
                        for (int j=-1; j<=1; j++) Shoot(p,aim.Turn(.33f*j),true,92);
                    }
                    return;
            }
            for (int i=-Floor; i<=Floor; i++) Shoot(e.Pos,dir.Turn(.24f*i),true,94);
        }

        void Fan(V origin,V aim,int half,float spread,int speed)
        {
            for(int i=-half;i<=half;i++) Shoot(origin,aim.Turn(i*spread),true,speed);
        }

        void Signature(Enemy e,V dir,int pattern)
        {
            switch(Location)
            {
                case Region.Cellar: Fan(e.Pos,dir,2,.4f,85); break;
                case Region.Grotto:
                    Fan(e.Pos,dir.Turn(1.57f),1,.35f,85);
                    Fan(e.Pos,dir.Turn(-1.57f),1,.35f,85);
                    break;
                case Region.Canal:
                    Fan(e.Pos,dir,2,.32f,70);
                    Fan(e.Pos,dir,1,.48f,123);
                    break;
                case Region.Foundry:
                    for(int i=0;i<4;i++) Fan(e.Pos,Room.Directions[i],1,.2f,90);
                    break;
                case Region.Crypt:
                    for(int i=-2;i<=2;i++)
                        Shoot(Constrain(e.Pos+dir.Turn(1.57f)*(i*22),4),dir,true,87);
                    break;
                case Region.Garden:
                    for(int i=0;i<3;i++) Fan(e.Pos,dir.Turn(i*2.0944f),1,.31f,99);
                    break;
                case Region.Rift:
                    foreach(int side in new[]{-1,1})
                    {
                        V p=Constrain(e.Pos+dir.Turn(1.57f)*(side*60),4);
                        Fan(p,(Player-p).Unit,2,.3f,89);
                    }
                    break;
                case Region.Spire:
                    for(int i=0;i<16;i++) Shoot(e.Pos,dir.Turn(i*.3927f+pattern*.15f),true,i%2==0?76:112);
                    break;
                case Region.Abyss:
                    Fan(e.Pos,dir.Turn(.85f),2,.19f,96);
                    Fan(e.Pos,dir.Turn(-.85f),2,.19f,96);
                    e.Velocity=dir*213;
                    e.Windup=.68f;
                    Events|=Cue.Warning;
                    break;
            }
        }

        void Reward()
        {
            Seals.Clear();
            ClearShots();
            if(Here.Kind==RoomKind.Observatory && Here.Wave==1)
            {
                Dungeon.StarWave(Here,Floor,enemies,Player);
                if(Packs) Dungeon.Reinforce(Here,Floor,Area,enemies,Player);
                Invincible=Math.Max(Invincible,1);
                Events|=Cue.Warning;
                Notify("观星台  ·  星阵重聚");
                return;
            }
            if(Here.Kind==RoomKind.Trial && Here.Wave==1)
            {
                Dungeon.Wave(Here,Floor,Area,enemies,Player);
                if(Packs) Dungeon.Reinforce(Here,Floor,Area,enemies,Player);
                Invincible=Math.Max(Invincible,.85f);
                Events|=Cue.Warning;
                Notify("第二波  ·  击败余敌领取遗物");
                return;
            }
            if(Here.Kind==RoomKind.Battle)
            {
                int cleared=Rooms.Count(r=>r.Kind==RoomKind.Battle && r.Clear);
                if(HasKey && cleared==1) Notify("获得试炼钥匙  ·  寻找青色锁门");
                int interval=annexes && (Character==Hero.Falcon || Character==Hero.Frost)?2:3;
                if(!singleCell && cleared%interval==0 && Hp<MaxHp)
                {
                    Hp++;
                    Notify("烬灯回暖  ·  生命 +1");
                }
            }
            Events |= Here.Kind == RoomKind.Boss ? Cue.Keeper : Cue.Clear;
            Charge = Math.Min(MaxCharge,Charge+1+Bonus(Relic.Battery));
            if (Here.Kind == RoomKind.Boss)
            {
                if (Floor == Catalog.LastFloor) { State = Phase.Won; Events |= Cue.Win; }
                else
                {
                    portalDelay = .6f;
                    for (int route=0; route<2; route++)
                        Here.Drops.Add(new Drop(Loot.Portal,new V(164+152*route,168),0,route));
                    Hp = Math.Min(MaxHp,Hp + 2 + Bonus(Relic.Mercy));
                    Bombs++;
                }
                return;
            }
            if(Night && (Here.Kind==RoomKind.Observatory || Here.Kind==RoomKind.Trial) && EclipseReady)
            {
                Rooms.Find(r=>r.Kind==RoomKind.Eclipse).Sealed=false;
                Events|=Cue.Secret;
            }
            var random = new Random(Here.Seed);
            if(Here.Kind==RoomKind.Sentinel)
            {
                Here.Drops.Add(new Drop(Loot.Relic,Room.Center,0,Catalog.Draw(random,Catalog.ShrinePool)));
                Here.Drops.Add(new Drop(Loot.Heart,new V(302,168)));
                Notify("巡守已退  ·  领取遗物后原路返回");
                return;
            }
            if(Here.Kind==RoomKind.Eclipse)
            {
                Here.Drops.Add(new Drop(Loot.Relic,Room.Center,0,Catalog.Draw(random,Catalog.SecretPool)));
                Here.Drops.Add(new Drop(Loot.Chest,new V(310,168),0,2));
                Notify("蚀月织王已败  ·  领取宝藏后原路返回");
                return;
            }
            if(Here.Elite!=0)
                Here.Drops.Add(new Drop(Loot.Chest,Room.Center+new V(-30,-27),0,Here.Elite-1));
            if(Here.Kind==RoomKind.Observatory)
            {
                int first=Catalog.Draw(random,Catalog.SecretPool);
                int second=Catalog.Draw(random,Catalog.SecretPool,first);
                Here.Drops.Add(new Drop(Loot.Relic,new V(164,168),0,first));
                Here.Drops.Add(new Drop(Loot.Relic,new V(316,168),0,second));
                Here.Drops.Add(new Drop(Loot.Gate,new V(240,211),0,2));
                portalDelay=.65f;
                Notify(Night && EclipseReady?"遗物二选一  ·  夜市月门已开":"星辉遗物二选一  ·  金环直达守卫");
                return;
            }
            if(Here.Kind==RoomKind.Vault)
            {
                Here.Drops.Add(new Drop(Loot.Relic,Room.Center,0,Catalog.Draw(random,Catalog.ShopPool)));
                Here.Drops.Add(new Drop(Loot.Gate,new V(118,168),0,1));
                Here.Drops.Add(new Drop(Loot.Gate,new V(362,168),0,2));
                portalDelay=.65f;
                return;
            }
            if(Here.Kind==RoomKind.Trial)
            {
                Notify(Night && EclipseReady?"金色回廊与夜市月门已开":"试炼完成  ·  暗室中出现了金色回廊");
                Here.Drops.Add(new Drop(Loot.Relic,Room.Center,0,Catalog.Draw(random,Catalog.SecretPool)));
                Here.Drops.Add(new Drop(Loot.Heart,new V(240,211)));
                return;
            }
            for (int j=0; j<Bonus(Relic.Coin); j++)
                Here.Drops.Add(new Drop(Loot.Coin,new V(210+(j%5)*15,144-(j/5)*16)));
            Here.Drops.Add(new Drop(Loot.Coin, new V(210,168)));
            Here.Drops.Add(new Drop(Loot.Coin, new V(270,168)));
            Here.Drops.Add(new Drop(random.Next(3) == 0 ? Loot.Bomb : Loot.Heart, new V(240,198)));
        }

        void RevealGate()
        {
            if(Here.Kind==RoomKind.Secret && Rooms.Exists(r=>r.Kind==RoomKind.Trial && r.Clear) &&
                !Here.Drops.Exists(d=>d.Kind==Loot.Gate))
                Here.Drops.Add(new Drop(Loot.Gate,new V(240,218)));
        }

        Room Vault()
        {
            var vault=Rooms.Find(r=>r.Kind==RoomKind.Vault);
            if(vault!=null) return vault;
            vault=new Room {Kind=RoomKind.Vault,Seed=Rooms[0].Seed^0x5be7};
            int radius=classic?2:Dungeon.Radius, width=radius*2+1;
            for(int n=0;n<width*width;n++)
            {
                vault.X=n%width-radius; vault.Y=n/width-radius;
                if(!Rooms.Exists(r=>r.Occupies(vault.X,vault.Y))) break;
            }
            vault.Enemies.Add(enemies.Rent().Reset(Monster.Chime,new V(240,111),Floor,1.4f));
            for(int side=-1;side<=1;side+=2)
            {
                vault.Enemies.Add(enemies.Rent().Reset(Monster.Dancer,new V(240+side*110,164),Floor,1));
                vault.Rocks.Add(new V(240+side*54,154));
            }
            Rooms.Add(vault);
            return vault;
        }

        // Scenery never obstructs movement or absorbs a shot aimed at a creature.
        void BreakContainers(V origin,int radius)
        {
            for(int i=0;i<Here.Containers.Count;i++)
            {
                var pos=Here.Containers[i];
                if(Here.BrokenAt(i) || (pos-origin).Squared>radius*radius) continue;
                Here.Broken|=1<<i;
                Burst(pos,i%2==0?0x70dfde:0xf6b36a,9);
                Events|=Cue.Supply;
                int roll=(Here.Seed%11+i*3)%11;
                if(roll<5) Here.Drops.Add(new Drop(roll==0?Loot.Heart:roll==1?Loot.Bomb:Loot.Coin,pos));
            }
        }

        void Collect()
        {
            if(Night && Here.Kind==RoomKind.Shop && !Here.Refreshed && Walking &&
                (Player-RestockPoint).Squared<12*12) Restock();
            for (int i = Here.Drops.Count - 1; i >= 0; --i)
            {
                Drop d = Here.Drops[i];
                float distance = (d.Pos - Player).Length;
                if (d.Kind == Loot.Coin && distance < Bonus(Relic.Magnet))
                    d.Pos = Here.Clamp(d.Pos + (Player - d.Pos).Unit * (210 * Step),1);
                if (distance > 13 || Coins < d.Price || (d.Kind == Loot.Heart && Hp >= MaxHp)) continue;
                if(d.Kind==Loot.Offer)
                {
                    TakeOffer(d);
                    return;
                }
                if(d.Kind==Loot.Water && Hp==MaxHp && Charge==MaxCharge) continue;
                if(d.Kind==Loot.Ward && Shield>=99) continue;
                if(d.Kind==Loot.Gate)
                {
                    if(!Walking || portalDelay>0) continue;
                    if(Here.Kind==RoomKind.Secret) Enter(Vault(),new V(240,240));
                    else if(d.Id==1) Enter(Rooms.Find(r=>r.Kind==RoomKind.Secret),new V(240,120));
                    else Enter(Rooms.Find(r=>r.Kind==RoomKind.Boss),new V(240,238));
                    portalDelay=.65f;
                    return;
                }
                if (d.Kind == Loot.Portal)
                {
                    if (!Walking || portalDelay > 0) continue;
                    NextFloor(d.Id);
                    return;
                }
                Events |= d.Price > 0 ? Cue.Sale : d.Kind == Loot.Relic ? Cue.Relic :
                    d.Kind == Loot.Coin ? Cue.Coin : Cue.Supply;
                Coins -= d.Price;
                Here.Drops.RemoveAt(i);
                switch (d.Kind)
                {
                    case Loot.Chest:
                        OpenChest(d);
                        return;
                    case Loot.Water:
                        Hp=Math.Min(MaxHp,Hp+2);
                        Charge=MaxCharge;
                        Notify("泉水恢复生命，法器已充满");
                        break;
                    case Loot.Ward:
                        Shield=Math.Min(99,Shield+2);
                        Notify("锻坊  ·  护盾 +2");
                        break;
                    case Loot.Coin: Coins++; break;
                    case Loot.Heart: Hp=Math.Min(MaxHp,Hp+1+Bonus(Relic.Pack)); break;
                    case Loot.Bomb: Bombs++; break;
                    case Loot.Charm:
                        Active = (Charm)d.Id;
                        Charge = MaxCharge;
                        Notify("已装备 " + Catalog.Charms[d.Id].Name);
                        break;
                    case Loot.Relic:
                        Inventory[d.Id]++;
                        switch ((Relic)d.Id)
                        {
                            case Relic.Wick: MaxHp+=(int)Catalog.Items[d.Id].Power; Hp=MaxHp; break;
                            case Relic.Halo: Shield=Math.Min(99,Shield+(int)Catalog.Items[d.Id].Power); break;
                            case Relic.Furnace: Bombs += 2; break;
                            case Relic.Purse: Coins+=(int)Catalog.Items[d.Id].Power; break;
                            case Relic.Cache: Bombs+=(int)Catalog.Items[d.Id].Power; break;
                            case Relic.Mail: Shield=Math.Min(99,Shield+(int)Catalog.Items[d.Id].Power); break;
                        }
                        var item = Catalog.Items[d.Id];
                        Notify(item.Name + "   " + item.Effect);
                        if(Inventory[d.Id]==1)
                            for(int link=0;link<Links.Length;link++)
                                if(((int)Links[link].a==d.Id || (int)Links[link].b==d.Id) && Linked(link))
                                    Notify(item.Name+"  ·  结契 "+Links[link].name+"  ·  每 "+Interval(link)+" 轮触发");
                        if (Here.Kind == RoomKind.Shrine) Here.Drops.Clear();
                        if(Here.Kind==RoomKind.Observatory)
                        {
                            Here.Drops.RemoveAll(p=>p.Kind==Loot.Relic);
                            Burst(d.Pos,0x7dedff,16);
                            return;
                        }
                        break;
                }
                Burst(d.Pos, 0xffde7c, 9);
                if (Here.Drops.Count == 0) return;
            }
        }

        void Burst(V pos, int color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var spark=particles.Rent();
                spark.Pos=pos;
                spark.Color=color;
                spark.Speed=new V(fx.Next(26,118),0).Turn((float)fx.NextDouble()*6.28f);
                spark.Life=.14f+(float)fx.NextDouble()*.22f;
                Sparks.Add(spark);
            }
        }
    }
}
