using System.Drawing.Drawing2D;

namespace DesktopRogue;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new GameForm());
    }
}

internal sealed class GameForm : Form
{
    private const int Tile = 56;
    private const int MapWidth = DungeonRun.Width * Tile;
    private const int MapHeight = DungeonRun.Height * Tile;
    private const int Sidebar = 234;
    private readonly Font heading = new("Microsoft YaHei UI", 15, FontStyle.Bold);
    private readonly Font body = new("Microsoft YaHei UI", 10);
    private readonly Font token = new("Microsoft YaHei UI", 17, FontStyle.Bold);
    private readonly Image? tiles = LoadArt("maps", "tiles.png");
    private readonly Image? characters = LoadArt("characters", "characters.png");
    private readonly Image? bossArt = LoadArt("characters", "relay-boss.png");
    private readonly Image? items = LoadArt("items", "items.png");
    private DungeonRun run = new(Random.Shared);
    private int playerFrame;

    internal GameForm()
    {
        Text = "深窟回声 · 七层井道";
        ClientSize = new Size(MapWidth + Sidebar, MapHeight + 90);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        KeyPreview = true;
        BackColor = Color.FromArgb(16, 23, 31);
    }

    protected override bool IsInputKey(Keys keyData) =>
        (keyData & Keys.KeyCode) is Keys.Up or Keys.Down or Keys.Left or Keys.Right || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.R)
        {
            run = new DungeonRun(Random.Shared);
            playerFrame = 0;
        }
        else
        {
            var direction = e.KeyCode switch
            {
                Keys.Up or Keys.W => new Point(0, -1),
                Keys.Down or Keys.S => new Point(0, 1),
                Keys.Left or Keys.A => new Point(-1, 0),
                Keys.Right or Keys.D => new Point(1, 0),
                _ => Point.Empty
            };
            if (direction == Point.Empty && e.KeyCode != Keys.Space) return;
            var previous = run.Player;
            run.Act(direction);
            playerFrame = previous == run.Player ? 0 : playerFrame == 1 ? 2 : 1;
        }
        e.Handled = true;
        e.SuppressKeyPress = true;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        using var rock = new SolidBrush(Color.FromArgb(36, 41, 52));
        using var floor = new SolidBrush(Color.FromArgb(55, 67, 73));
        using var warning = new SolidBrush(Color.FromArgb(135, 176, 58, 39));
        using var warningLine = new Pen(Color.FromArgb(255, 195, 125), 2);
        var doors = run.Current.Doors.Keys.Select(DungeonRun.Door).ToHashSet();
        for (int y = 0; y < DungeonRun.Height; y++)
        for (int x = 0; x < DungeonRun.Width; x++)
        {
            var p = new Point(x, y);
            var dest = Cell(p);
            bool walkable = DungeonRun.IsInterior(p) || doors.Contains(p);
            int index = walkable ? ((x + 2 * y) % 9 == 0 ? 1 : 0) : 2;
            if (run.Current.Blocks.Contains(p)) index = 6;
            if (!Blit(g, tiles, index, run.Theme.ArtRow, 28, dest))
                g.FillRectangle(walkable && index != 6 ? floor : rock, dest);
            if (run.Warning.Contains(p))
            {
                g.FillRectangle(warning, dest);
                g.DrawLine(warningLine, dest.Left + 8, dest.Top + 8, dest.Right - 8, dest.Bottom - 8);
                g.DrawLine(warningLine, dest.Right - 8, dest.Top + 8, dest.Left + 8, dest.Bottom - 8);
            }
        }
        foreach (var door in doors)
            Label(g, door, run.Current.BossHealth > 0 ? "封" : "门",
                run.Current.BossHealth > 0 ? Brushes.Salmon : Brushes.LightGray);
        if (run.Current.Kind == RoomKind.Boss && run.Current.BossHealth == 0)
        {
            if (!Blit(g, tiles, 3, run.Theme.ArtRow, 28, Cell(run.Stairs))) Label(g, run.Stairs, "▼", Brushes.Gold);
        }
        if (run.Current.Potion is Point potion && !Blit(g, items, 0, 0, 28, Cell(potion)))
            Label(g, potion, "♥", Brushes.DeepSkyBlue);
        foreach (var enemy in run.Current.Enemies)
            if (!Blit(g, characters, 0, 4, 28, Cell(enemy))) Label(g, enemy, "卫", Brushes.IndianRed);
        if (run.Current.BossHealth > 0) DrawBoss(g);
        if (!Blit(g, characters, playerFrame, 0, 28, Cell(run.Player))) Label(g, run.Player, "@", Brushes.White);
        DrawSidebar(g);
        DrawBottom(g);
        if (run.Dead || run.Won) DrawEnd(g);
    }

    private void DrawBoss(Graphics g)
    {
        var area = run.BossArea;
        var dest = new Rectangle(area.X * Tile, area.Y * Tile, area.Width * Tile, area.Height * Tile);
        if (run.Level == DungeonRun.Campaign.Length)
        {
            int frame = run.Beat switch
            {
                BossBeat.Warning => 1,
                BossBeat.Recovery => 2,
                _ => run.Current.BossHealth <= run.Theme.Health / 2 ? 3 : 0
            };
            if (Blit(g, bossArt, frame, 0, 56, dest)) return;
        }
        var circle = Rectangle.Inflate(dest, -5, -5);
        g.FillEllipse(Brushes.DarkSlateGray, circle);
        using var outline = new Pen(run.Beat == BossBeat.Warning ? Color.SandyBrown : Color.IndianRed, 2);
        g.DrawEllipse(outline, circle);
        Label(g, area.Location, run.Theme.Symbol.ToString(), Brushes.MistyRose);
    }

    private void DrawSidebar(Graphics g)
    {
        int x = MapWidth + 18;
        g.DrawString($"第 {run.Level} / {DungeonRun.Campaign.Length} 层", heading, Brushes.WhiteSmoke, x, 20);
        g.DrawString(run.Theme.Name, body, Brushes.LightSteelBlue, x, 59);
        g.DrawString($"生命  {run.Health} / {run.MaxHealth}     攻击  {run.Attack}", body, Brushes.WhiteSmoke, x, 103);
        g.DrawString($"守关者已击败  {run.DefeatedBosses} / {DungeonRun.Campaign.Length}", body, Brushes.LightGray, x, 132);
        g.DrawLine(Pens.DarkSlateGray, x, 165, x + Sidebar - 36, 165);
        string room = run.Current.Kind switch
        {
            RoomKind.Entrance => "入口", RoomKind.Supply => "补给室",
            RoomKind.Boss => "Boss 房", _ => "战斗房"
        };
        g.DrawString(room, heading, Brushes.WhiteSmoke, x, 180);
        if (run.Current.Kind == RoomKind.Boss)
        {
            g.DrawString(run.Theme.Boss, body, Brushes.LightSteelBlue, x, 215);
            string boss = run.Current.BossHealth == 0 ? "楼梯已开启" : $"生命  {run.Current.BossHealth} / {run.Theme.Health}";
            g.DrawString(boss, body, Brushes.LightGray, x, 243);
            if (run.WarningTurns > 0)
                g.DrawString($"预警 · {run.WarningTurns} 次行动后结算", body, Brushes.SandyBrown, x, 270);
        }
        g.DrawLine(Pens.DarkSlateGray, x, 299, x + Sidebar - 36, 299);
        g.DrawString("已探索路线", body, Brushes.LightGray, x, 312);
        DrawMinimap(g, new Rectangle(x, 340, Sidebar - 36, 130));
    }

    private void DrawMinimap(Graphics g, Rectangle area)
    {
        var visible = run.Rooms.Values.Where(room => room.Visited).ToArray();
        var discovered = visible.Concat(visible.SelectMany(room => room.Doors.Values)).Distinct().ToArray();
        int left = discovered.Min(room => room.Position.X);
        int top = discovered.Min(room => room.Position.Y);
        int width = discovered.Max(room => room.Position.X) - left + 1;
        int height = discovered.Max(room => room.Position.Y) - top + 1;
        int step = Math.Min(28, Math.Min(area.Width / width, area.Height / height));
        Point Origin(Room r) => new(area.X + (r.Position.X - left) * step + step / 2,
            area.Y + (r.Position.Y - top) * step + step / 2);
        using var links = new Pen(Color.SlateGray, 2);
        foreach (var room in visible)
            foreach (var neighbor in room.Doors.Values) g.DrawLine(links, Origin(room), Origin(neighbor));
        int half = Math.Max(3, step / 3);
        foreach (var room in discovered)
        {
            var p = Origin(room);
            var rect = new Rectangle(p.X - half, p.Y - half, half * 2, half * 2);
            if (!room.Visited) { g.FillRectangle(Brushes.DarkSlateGray, rect); g.DrawRectangle(Pens.SlateGray, rect); continue; }
            var brush = room.Kind switch
            {
                RoomKind.Boss => Brushes.IndianRed, RoomKind.Supply => Brushes.MediumTurquoise,
                _ => Brushes.SlateGray
            };
            g.FillRectangle(brush, rect);
            if (room == run.Current) g.DrawRectangle(Pens.WhiteSmoke, rect);
        }
    }

    private void DrawBottom(Graphics g)
    {
        g.DrawLine(Pens.DarkSlateGray, 0, MapHeight, ClientSize.Width, MapHeight);
        g.DrawString(run.Message, body, Brushes.WhiteSmoke, 17, MapHeight + 15);
        g.DrawString("方向键 / WASD 移动与攻击     空格 等待     R 重新开始", body, Brushes.LightSteelBlue, 17, MapHeight + 50);
    }

    private void DrawEnd(Graphics g)
    {
        using var dark = new SolidBrush(Color.FromArgb(232, 12, 18, 26));
        using var centered = new StringFormat { Alignment = StringAlignment.Center };
        g.FillRectangle(dark, 0, 0, MapWidth, MapHeight);
        var title = run.Won ? "你带着井下的回声回到了地面" : "红线还系在井栏上";
        g.DrawString(title, heading, Brushes.WhiteSmoke, new RectangleF(0, 207, MapWidth, 40), centered);
        g.DrawString(run.Won ? "七层守关者已击败  ·  R 再走一局" : $"倒在第 {run.Level} 层  ·  R 重新下井",
            body, Brushes.LightSteelBlue, new RectangleF(0, 257, MapWidth, 30), centered);
    }

    private void Label(Graphics g, Point p, string text, Brush brush)
    {
        using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(text, token, brush, Cell(p), centered);
    }

    private static Rectangle Cell(Point p) => new(p.X * Tile, p.Y * Tile, Tile, Tile);

    private static Image? LoadArt(string group, string name)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "art", group, name);
        return File.Exists(path) ? Image.FromFile(path) : null;
    }

    private static bool Blit(Graphics g, Image? source, int column, int row, int size, Rectangle dest)
    {
        if (source == null) return false;
        g.DrawImage(source, dest, new Rectangle(column * size, row * size, size, size), GraphicsUnit.Pixel);
        return true;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            heading.Dispose();
            body.Dispose();
            token.Dispose();
            tiles?.Dispose();
            characters?.Dispose();
            bossArt?.Dispose();
            items?.Dispose();
        }
        base.Dispose(disposing);
    }
}
