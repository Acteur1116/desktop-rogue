using System;
using System.Collections.Generic;
using System.Linq;

namespace DesktopRogue
{
    internal enum Phase { Playing, Paused, Lost, Won }

    internal sealed class Shot
    {
        public V Pos, Speed;
        public int Damage;
        public float Life;
        public bool Hostile;
    }

    internal sealed class Spark
    {
        public V Pos, Speed;
        public float Life;
        public int Color;
    }

    internal sealed class Game
    {
        public static readonly string[] Relics = { "赤玉", "燕羽", "双月", "灯芯", "风铃", "磁石" };
        public static readonly string[] Effects = {
            "伤害 +1", "射击间隔 -20%", "额外斜射 +1", "生命上限 +1，回满", "移速 +15", "远距吸取金币"
        };
        public static readonly string[] Floors = { "苔灯回廊", "暮紫矿脉", "余烬圣所" };
        public static readonly string[] Keepers = { "苔冠守卫", "紫晶织影", "永燃之王" };
        public const float Step = 1f / 60;
        public readonly List<Shot> Shots = new List<Shot>();
        public readonly List<Spark> Sparks = new List<Spark>();
        public readonly int[] Inventory = new int[Relics.Length];
        readonly Random fx = new Random();
        readonly Random rng;
        public readonly int Seed;
        public List<Room> Rooms;
        public Room Here;
        public Phase State;
        public V Player, Aim = new V(0,1);
        public int Floor, Hp = 6, MaxHp = 6, Coins, Bombs = 3, Kills;
        public float Invincible, Time, MessageTime, Blast, Shake;
        public V BlastOrigin;
        public bool Intro = true, Walking;
        public string Message = "";
        float fireTimer;
        public int Damage { get { return 2 + Inventory[0]; } }
        public float FireDelay { get { return Math.Max(.09f, .24f * (float)Math.Pow(.8, Inventory[1])); } }
        public int Speed { get { return 110 + 15 * Inventory[4]; } }

        public Game(int seed)
        {
            Seed = seed;
            rng = new Random(seed);
            NextFloor();
        }

#if NET8_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.MemberNotNull(nameof(Rooms), nameof(Here))]
#endif
        void NextFloor()
        {
            Rooms = Dungeon.Generate(rng, ++Floor);
            Enter(Rooms[0], Room.Center);
        }

#if NET8_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.MemberNotNull(nameof(Here))]
#endif
        void Enter(Room room, V pos)
        {
            Here = room;
            Here.Visited = true;
            Player = pos;
            Invincible = .75f;
            Shots.Clear();
            Sparks.Clear();
            Blast = Shake = MessageTime = 0;
            fireTimer = 0;
        }

        public void Pause()
        {
            if (State == Phase.Playing) State = Phase.Paused;
            else if (State == Phase.Paused) State = Phase.Playing;
        }

        public void Tick(V move, V fire, bool bomb)
        {
            if (State != Phase.Playing) return;
            Time += Step;
            MessageTime -= Step;
            Invincible -= Step;
            fireTimer -= Step;
            Blast = Math.Max(0, Blast - Step);
            Shake = Math.Max(0, Shake - Step);
            Walking = move.Length > 0;
            if (Walking || fire.Length > 0 || bomb) Intro = false;
            Move(move.Unit * (Speed * Step));
            if (Here.Clear && ThroughDoor(move)) return;
            if (fire.Length > 0)
            {
                Aim = fire.Unit;
                if (fireTimer <= 0)
                {
                    fireTimer = FireDelay;
                    Shoot(Player, Aim, false);
                    for (int j = 0; j < Inventory[2]; j++)
                        Shoot(Player, Aim.Turn((j % 2 == 0 ? 1 : -1) * .18f * (1 + j / 2)), false);
                }
            }
            if (bomb && Bombs > 0)
            {
                Bombs--;
                BlastOrigin = Player;
                Blast = .27f;
                Shake = .16f;
                Shots.RemoveAll(s => s.Hostile);
                Here.Rocks.RemoveAll(p => (p - Player).Length <= 84);
                foreach (Enemy enemy in Here.Enemies)
                    if ((enemy.Pos - Player).Length <= 84 + enemy.Radius) Hit(enemy, 12);
                Burst(Player, 0xffce61, 22);
            }
            UpdateShots();
            if (State != Phase.Playing) return;
            bool fighting = !Here.Clear;
            for (int i = Here.Enemies.Count - 1; i >= 0; --i)
            {
                Enemy enemy = Here.Enemies[i];
                if (enemy.Hp <= 0)
                {
                    Here.Enemies.RemoveAt(i);
                    Kills++;
                    Burst(enemy.Pos, 0xff756f, 15);
                }
                else UpdateEnemy(enemy);
                if (State != Phase.Playing) return;
            }
            if (fighting && Here.Clear) Reward();
            else if (Here.Clear) Collect();
            for (int i = Sparks.Count - 1; i >= 0; i--)
            {
                Spark p = Sparks[i];
                p.Pos += p.Speed * Step;
                p.Speed *= .91f;
                p.Life -= Step;
                if (p.Life <= 0) Sparks.RemoveAt(i);
            }
        }

        static V Constrain(V p, int radius)
        {
            return new V(Math.Max(33 + radius, Math.Min(447 - radius, p.X)),
                         Math.Max(69 + radius, Math.Min(267 - radius, p.Y)));
        }

        bool Blocked(V p, float radius)
        {
            foreach (V rock in Here.Rocks)
                if ((rock - p).Length < radius + 10) return true;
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
                V d = Room.Directions[i], diff = Room.Doors[i] - Player;
                if (next == null || d.X * move.X + d.Y * move.Y <= 0) continue;
                if (Math.Abs(diff.X * d.X + diff.Y * d.Y) > 7.1f || diff.Length > 19) continue;
                Enter(next, Room.Doors[(i + 2) % 4] + d * 13);
                return true;
            }
            return false;
        }

        void Shoot(V pos, V dir, bool hostile, float speed = 236)
        {
            Shots.Add(new Shot { Pos = pos, Speed = dir * speed, Hostile = hostile,
                Life = hostile ? 6 : 1.8f, Damage = hostile ? 1 : Damage });
        }

        void UpdateShots()
        {
            for (int i = Shots.Count - 1; i >= 0; --i)
            {
                Shot s = Shots[i];
                s.Pos += s.Speed * Step;
                s.Life -= Step;
                if (s.Life <= 0 || s.Pos.X < 33 || s.Pos.Y < 69 || s.Pos.X > 447 ||
                    s.Pos.Y > 267 || Blocked(s.Pos, 3))
                {
                    Shots.RemoveAt(i);
                    continue;
                }
                if (s.Hostile)
                {
                    if ((Player - s.Pos).Length < 10)
                    {
                        Hurt();
                        Shots.RemoveAt(i);
                    }
                }
                else
                {
                    foreach (var e in Here.Enemies)
                    {
                        if (e.Hp <= 0 || (s.Pos - e.Pos).Length > e.Radius + 3) continue;
                        Hit(e, s.Damage);
                        Shots.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        void Hit(Enemy e, int damage)
        {
            e.Hp -= damage;
            e.Flash = .09f;
            Burst(e.Pos, 0xffb793, 4);
        }

        void Hurt()
        {
            if (Invincible > 0 || Here.Clear) return;
            Hp--;
            Invincible = 1.15f;
            Shake = .12f;
            Burst(Player, 0xff4266, 10);
            if (Hp <= 0) State = Phase.Lost;
        }

        void UpdateEnemy(Enemy e)
        {
            V diff = Player - e.Pos;
            V dir = diff.Unit;
            e.Flash -= Step;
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
                e.Pos += dir * ((28 + 5 * Floor) * Step);
            else if (e.Kind == Monster.Beetle)
            {
                if (e.Cooldown <= 0)
                {
                    e.Velocity = dir * (162 + Floor * 12);
                    e.Windup = .55f;
                    e.Cooldown = 2.5f;
                }
                else e.Pos += dir * (17 * Step);
            }
            else if (e.Kind == Monster.Eye)
            {
                e.Pos += dir * (Math.Sign(diff.Length - 113) * 19 * Step);
                if (e.Cooldown <= 0)
                {
                    Shoot(e.Pos, dir, true, 73 + Floor * 8);
                    e.Cooldown = 1.9f - .12f * Floor;
                }
            }
            else
            {
                e.Pos += dir * ((19 + Floor * 4) * Step);
                if (e.Cooldown <= 0)
                {
                    int mode = e.Pattern++ % (Floor + 1);
                    int count = 7 + Floor;
                    if (mode == 0 || mode == 3)
                        for (int i = 0; i < count; i++)
                            Shoot(e.Pos, dir.Turn(i * 6.283185f / count + .25f * e.Pattern), true,
                                mode == 3 ? 105 : 68);
                    else if (mode == 1)
                        for (int i = -Floor; i <= Floor; i++)
                            Shoot(e.Pos, dir.Turn(.24f * i), true, 94);
                    else
                    {
                        e.Velocity = dir * 195;
                        e.Windup = .6f;
                    }
                    e.Cooldown = (e.Hp * 2 <= e.MaxHp ? 1.18f : 1.56f) - .09f * Floor;
                }
            }
            e.Pos = Constrain(e.Pos, e.Radius);
            // Slide around rocks so enemies stay in reach of player shots.
            foreach (var rock in Here.Rocks)
            {
                V offset = e.Pos - rock;
                if (offset.Length < 13)
                    e.Pos = rock + (offset.Length < .001f ? new V(1,0) : offset.Unit) * 13;
            }
            if ((Player - e.Pos).Length < e.Radius + 6) Hurt();
        }

        void Reward()
        {
            Shots.Clear();
            if (Here.Kind == RoomKind.Boss)
            {
                if (Floor == Floors.Length) State = Phase.Won;
                else
                {
                    Here.Drops.Add(new Drop(Loot.Portal, Room.Center));
                    Hp = Math.Min(MaxHp, Hp + 2);
                    Bombs++;
                }
                return;
            }
            var random = new Random(Here.Seed);
            Here.Drops.Add(new Drop(Loot.Coin, new V(210,168)));
            Here.Drops.Add(new Drop(Loot.Coin, new V(270,168)));
            Here.Drops.Add(new Drop(random.Next(3) == 0 ? Loot.Bomb : Loot.Heart, new V(240,198)));
        }

        void Collect()
        {
            for (int i = Here.Drops.Count - 1; i >= 0; --i)
            {
                Drop d = Here.Drops[i];
                float distance = (d.Pos - Player).Length;
                if (d.Kind == Loot.Coin && distance < 75 * Inventory[5])
                    d.Pos += (Player - d.Pos).Unit * (210 * Step);
                if (distance > 13 || Coins < d.Price || (d.Kind == Loot.Heart && Hp >= MaxHp)) continue;
                if (d.Kind == Loot.Portal)
                {
                    if (!Walking) continue;
                    NextFloor();
                    return;
                }
                Coins -= d.Price;
                Here.Drops.RemoveAt(i);
                switch (d.Kind)
                {
                    case Loot.Coin: Coins++; break;
                    case Loot.Heart: Hp++; break;
                    case Loot.Bomb: Bombs++; break;
                    case Loot.Relic:
                        Inventory[d.Id]++;
                        if (d.Id == 3) Hp = ++MaxHp;
                        Message = Relics[d.Id] + "   " + Effects[d.Id];
                        MessageTime = 2;
                        if (Here.Kind == RoomKind.Shrine) Here.Drops.Clear();
                        break;
                }
                Burst(d.Pos, 0xffde7c, 9);
                if (Here.Drops.Count == 0) return;
            }
        }

        void Burst(V pos, int color, int count)
        {
            for (int i = 0; i < count; i++)
                Sparks.Add(new Spark { Pos = pos, Color = color,
                    Speed = new V(fx.Next(26,118),0).Turn((float)fx.NextDouble() * 6.28f),
                    Life = .14f + (float)fx.NextDouble() * .22f });
        }
    }
}
