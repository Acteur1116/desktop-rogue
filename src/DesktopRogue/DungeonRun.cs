using System.Drawing;

namespace DesktopRogue;

internal enum RoomKind { Entrance, Combat, Supply, Boss }
internal enum BossPattern { Target, Row, Cross, Bell, Column, Diagonals, Alternating }
internal enum BossBeat { Ready, Warning, Recovery }

internal sealed record FloorTheme(string Name, string Boss, char Symbol, BossPattern Pattern, int Health, int ArtRow);

internal sealed class DungeonRun
{
    internal const int Width = 13;
    internal const int Height = 9;
    internal static readonly Point Center = new(Width / 2, Height / 2);
    internal static readonly Point[] Directions = [new(0, -1), new(0, 1), new(-1, 0), new(1, 0)];
    internal static readonly FloorTheme[] Campaign =
    [
        new("废灯班房", "灯甲哨兵", '甲', BossPattern.Target, 6, 0),
        new("运轨岔道", "推车工", '轨', BossPattern.Row, 9, 0),
        new("听矿道", "回声学徒", '声', BossPattern.Cross, 12, 1),
        new("停钟堂", "断钟人", '钟', BossPattern.Bell, 16, 2),
        new("沉水泵站", "掌闸机", '闸', BossPattern.Column, 20, 1),
        new("名簿库", "抄名人", '名', BossPattern.Diagonals, 24, 2),
        new("总听室", "总听机守卫", '听', BossPattern.Alternating, 36, 3)
    ];

    private readonly Random random;
    private readonly Dictionary<Point, Room> rooms = [];
    private readonly HashSet<Point> warning = [];
    private int pulse;
    private int warningTurns;

    internal DungeonRun(Random random)
    {
        this.random = random;
        MakeFloor();
    }

    internal int Level { get; private set; } = 1;
    internal int Health { get; private set; } = 12;
    internal int MaxHealth { get; private set; } = 12;
    internal int Attack => Level + 1;
    internal int DefeatedBosses { get; private set; }
    internal bool Dead => Health <= 0;
    internal bool Won { get; private set; }
    internal string Message { get; private set; } = "";
    internal FloorTheme Theme => Campaign[Level - 1];
    internal IReadOnlyDictionary<Point, Room> Rooms => rooms;
    internal IReadOnlySet<Point> Warning => warning;
    internal Room Current { get; private set; } = null!;
    internal Point Player { get; private set; }
    internal BossBeat Beat { get; private set; }
    internal int WarningTurns => warningTurns;
    internal Rectangle BossArea => new(Center.X - 1, Center.Y - 1, Level == Campaign.Length ? 2 : 1, Level == Campaign.Length ? 2 : 1);
    internal Point Stairs => new(Center.X, Center.Y + 1);

    private void MakeFloor()
    {
        rooms.Clear();
        warning.Clear();
        Beat = BossBeat.Ready;
        pulse = 0;
        warningTurns = 0;
        var entrance = new Room(Point.Empty, 0) { Kind = RoomKind.Entrance, Visited = true };
        rooms.Add(entrance.Position, entrance);
        int count = Math.Min(9, 5 + (Level + 1) / 2);
        while (rooms.Count < count)
        {
            var exits = rooms.Values.SelectMany(room => Directions.Select(direction => (room, direction)))
                .Where(exit => !rooms.ContainsKey(Add(exit.room.Position, exit.direction))).ToArray();
            var (parent, direction) = exits[random.Next(exits.Length)];
            var position = Add(parent.Position, direction);
            var room = new Room(position, parent.Depth + 1);
            rooms.Add(position, room);
            parent.Doors.Add(direction, room);
            room.Doors.Add(Negate(direction), parent);
        }

        int depth = rooms.Values.Max(room => room.Depth);
        var candidates = rooms.Values.Where(room => room.Depth == depth).ToArray();
        var boss = candidates[random.Next(candidates.Length)];
        boss.Kind = RoomKind.Boss;
        boss.BossHealth = Theme.Health;
        var supply = rooms.Values.Where(room => room.Kind == RoomKind.Combat)
            .OrderBy(room => room.Doors.Count).ThenBy(room => room.Depth).First();
        supply.Kind = RoomKind.Supply;
        supply.Potion = Center;
        foreach (var room in rooms.Values.Where(room => room.Kind == RoomKind.Combat))
        {
            int side = random.Next(2) == 0 ? -1 : 1;
            room.Blocks.Add(new Point(Center.X + 2 * side, 2));
            room.Blocks.Add(new Point(Center.X - 2 * side, Height - 3));
            var slots = Enumerable.Range(3, Width - 6).SelectMany(x => Enumerable.Range(2, Height - 4)
                .Select(y => new Point(x, y))).Where(p => !room.Blocks.Contains(p) && p != Center).ToArray();
            random.Shuffle(slots);
            int enemies = 1 + random.Next(Level >= 4 ? 3 : 2);
            room.Enemies.AddRange(slots.Take(enemies));
        }
        Current = entrance;
        Player = Center;
        Message = "沿门道探索，在这一层找到守关者。";
    }

    internal void Act(Point direction)
    {
        if (Dead || Won) return;
        var next = Add(Player, direction);
        if (direction != Point.Empty)
        {
            if (Current.Doors.TryGetValue(direction, out var neighbor) && next == Door(direction))
            {
                if (Current.BossHealth > 0)
                {
                    Message = "Boss 房已封门。击败守关者才能离开。";
                    return;
                }
                Current = neighbor;
                Current.Visited = true;
                Player = Landing(Negate(direction));
                Message = Current.Kind switch
                {
                    RoomKind.Boss when Current.BossHealth > 0 => $"门已封闭 · {Theme.Boss}",
                    RoomKind.Supply => "发现补给室。蓝药可恢复 4 点生命。",
                    _ => "门道可往返，已走过的房间会保留状态。"
                };
                return;
            }
            if (!IsInterior(next) || Current.Blocks.Contains(next)) return;
            if (Current.BossHealth > 0 && BossArea.Contains(next))
            {
                Current.BossHealth = Math.Max(0, Current.BossHealth - Attack);
                if (Current.BossHealth == 0)
                {
                    warning.Clear();
                    Beat = BossBeat.Ready;
                    warningTurns = 0;
                    DefeatedBosses++;
                    Message = Level < Campaign.Length ? "守关者已倒下。金色楼梯开启。" : "最后的守关者已倒下。出口开启。";
                    return;
                }
            }
            else
            {
                if (!Current.Enemies.Remove(next)) Player = next;
                if (Player == Current.Potion && Health < MaxHealth)
                {
                    Health = Math.Min(MaxHealth, Health + 4);
                    Current.Potion = null;
                    Message = "喝下蓝药，恢复生命。";
                }
                if (Current.Kind == RoomKind.Boss && Current.BossHealth == 0 && Player == Stairs)
                {
                    if (Level == Campaign.Length)
                    {
                        Won = true;
                        Message = "你带着井下的回声回到了地面。";
                    }
                    else
                    {
                        Level++;
                        MaxHealth++;
                        Health = Math.Min(MaxHealth, Health + 3);
                        MakeFloor();
                    }
                    return;
                }
            }
        }
        if (Current.BossHealth > 0) AdvanceBoss();
        else AdvanceEnemies();
    }

    private void AdvanceEnemies()
    {
        for (int i = 0; i < Current.Enemies.Count; i++)
        {
            var enemy = Current.Enemies[i];
            int distance = Distance(enemy, Player);
            if (distance == 1)
            {
                Health = Math.Max(0, Health - 1);
                Message = "石耳守卫击中了你。";
                if (Dead) return;
                continue;
            }
            var next = Directions.Select(d => Add(enemy, d))
                .FirstOrDefault(p => IsInterior(p) && Distance(p, Player) < distance && p != Player &&
                    !Directions.Any(d => Landing(d) == p) && !Current.Blocks.Contains(p) && !Current.Enemies.Contains(p));
            if (next != Point.Empty) Current.Enemies[i] = next;
        }
    }

    private void AdvanceBoss()
    {
        switch (Beat)
        {
            case BossBeat.Ready:
                MarkAttack();
                Beat = BossBeat.Warning;
                Message = $"{Theme.Boss} 蓄力。离开标记地砖。";
                break;
            case BossBeat.Warning:
                if (--warningTurns > 0)
                {
                    Message = "回声正在成形。还有一次行动可以离开标记地砖。";
                    break;
                }
                bool hit = warning.Contains(Player);
                if (hit) Health = Math.Max(0, Health - (Level >= 5 ? 3 : 2));
                warning.Clear();
                Beat = BossBeat.Recovery;
                Message = hit ? "你被脉冲击中。守关者正在恢复。" : "躲过了攻击。趁守关者恢复时靠近。";
                break;
            case BossBeat.Recovery:
                Beat = BossBeat.Ready;
                break;
        }
    }

    private void MarkAttack()
    {
        var pattern = Theme.Pattern;
        if (pattern == BossPattern.Alternating) pattern = pulse++ % 2 == 0 ? BossPattern.Row : BossPattern.Cross;
        warningTurns = pattern == BossPattern.Cross ? 2 : 1;
        Point target = Player;
        for (int y = 1; y < Height - 1; y++)
        for (int x = 1; x < Width - 1; x++)
        {
            var point = new Point(x, y);
            bool marked = pattern switch
            {
                BossPattern.Row => y == target.Y,
                BossPattern.Column => x == target.X,
                BossPattern.Cross => Distance(point, target) <= 1,
                BossPattern.Bell => Distance(point, BossArea.Location) == 1,
                BossPattern.Diagonals => point == target || (Math.Abs(x - target.X) == 1 && Math.Abs(y - target.Y) == 1),
                _ => point == target
            };
            if (marked && !BossArea.Contains(point)) warning.Add(point);
        }
    }

    internal static Point Add(Point p, Point d) => new(p.X + d.X, p.Y + d.Y);
    private static Point Negate(Point p) => new(-p.X, -p.Y);
    internal static int Distance(Point a, Point b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    internal static bool IsInterior(Point p) => p.X > 0 && p.X < Width - 1 && p.Y > 0 && p.Y < Height - 1;
    internal static Point Door(Point d) => new(d.X == 0 ? Center.X : (d.X < 0 ? 0 : Width - 1),
        d.Y == 0 ? Center.Y : (d.Y < 0 ? 0 : Height - 1));
    private static Point Landing(Point d) => Add(Door(d), Negate(d));
}

internal sealed class Room(Point position, int depth)
{
    internal Point Position { get; } = position;
    internal int Depth { get; } = depth;
    internal RoomKind Kind { get; set; } = RoomKind.Combat;
    internal bool Visited { get; set; }
    internal int BossHealth { get; set; }
    internal Point? Potion { get; set; }
    internal Dictionary<Point, Room> Doors { get; } = [];
    internal HashSet<Point> Blocks { get; } = [];
    internal List<Point> Enemies { get; } = [];
}
