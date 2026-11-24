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
    const int W = 31, H = 21, Tile = 28, Hud = 100;
    readonly Random rng = new();
    readonly bool[,] floor = new bool[W, H];
    readonly List<Point> enemies = new();
    readonly List<Point> potions = new();
    Point player, stairs;
    int hp, maxHp, attack, level, turns;
    bool dead;

    public GameForm()
    {
        Text = "深窟回声 · 单机 Roguelike";
        ClientSize = new Size(W * Tile, H * Tile + Hud);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true; KeyPreview = true; BackColor = Color.FromArgb(14, 18, 27);
        Font = new Font("Segoe UI", 10, FontStyle.Regular);
        KeyDown += OnKeyDown;
        NewRun();
    }

    void NewRun() { hp = maxHp = 12; attack = 2; level = 1; dead = false; Generate(); }
    void Generate()
    {
        Array.Clear(floor); enemies.Clear(); potions.Clear(); turns = 0;
        // Carve connected rooms joined by corridors.
        var rooms = new List<Rectangle>();
        for (int i = 0; i < 70 && rooms.Count < 8; i++)
        {
            int rw = rng.Next(4, 9), rh = rng.Next(3, 7), x = rng.Next(1, W-rw-1), y = rng.Next(1, H-rh-1);
            var r = new Rectangle(x,y,rw,rh);
            if (rooms.Any(q => Rectangle.Inflate(q,1,1).IntersectsWith(r))) continue;
            rooms.Add(r); for(int xx=x;xx<x+rw;xx++) for(int yy=y;yy<y+rh;yy++) floor[xx,yy]=true;
        }
        if (rooms.Count == 0) { for(int x=2;x<9;x++) for(int y=2;y<8;y++) floor[x,y]=true; rooms.Add(new Rectangle(2,2,7,6)); }
        for(int i=1;i<rooms.Count;i++)
        {
            var a=Center(rooms[i-1]); var b=Center(rooms[i]);
            if(rng.Next(2)==0){CarveX(a.X,b.X,a.Y);CarveY(a.Y,b.Y,b.X);}else{CarveY(a.Y,b.Y,a.X);CarveX(a.X,b.X,b.Y);}
        }
        player=Center(rooms[0]); stairs=Center(rooms[^1]);
        for(int i=0;i<Math.Min(3+level,12);i++) Place(enemies);
        for(int i=0;i<2;i++) Place(potions);
        Invalidate();
    }
    static Point Center(Rectangle r)=>new(r.X+r.Width/2,r.Y+r.Height/2);
    void CarveX(int a,int b,int y){for(int x=Math.Min(a,b);x<=Math.Max(a,b);x++)floor[x,y]=true;}
    void CarveY(int a,int b,int x){for(int y=Math.Min(a,b);y<=Math.Max(a,b);y++)floor[x,y]=true;}
    void Place(List<Point> into){for(int i=0;i<300;i++){var p=new Point(rng.Next(1,W-1),rng.Next(1,H-1));if(floor[p.X,p.Y]&&p!=player&&p!=stairs&&!enemies.Contains(p)&&!potions.Contains(p)){into.Add(p);return;}}}

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); var g=e.Graphics; g.SmoothingMode=SmoothingMode.AntiAlias;
        using var wall=new SolidBrush(Color.FromArgb(24,30,42)); using var ground=new SolidBrush(Color.FromArgb(48,57,71));
        for(int x=0;x<W;x++) for(int y=0;y<H;y++){var r=new Rectangle(x*Tile,y*Tile,Tile-1,Tile-1);g.FillRectangle(floor[x,y]?ground:wall,r);}
        Draw(g,stairs,"▼",Color.Gold); foreach(var p in potions)Draw(g,p,"♥",Color.DeepSkyBlue); foreach(var p in enemies)Draw(g,p,"g",Color.IndianRed); Draw(g,player,"@",Color.White);
        using var hud=new SolidBrush(Color.FromArgb(20,25,36));g.FillRectangle(hud,0,H*Tile,ClientSize.Width,Hud);
        using var text=new SolidBrush(Color.White); using var small=new Font("Segoe UI",10);using var title=new Font("Segoe UI",11,FontStyle.Bold);
        g.DrawString($"深窟回声     第 {level} 层",title,text,18,H*Tile+12);
        g.DrawString($"生命 {new string('♥',Math.Max(0,hp))}{new string('♡',Math.Max(0,maxHp-hp))}   攻击 {attack}   击败 {turns}",small,text,18,H*Tile+39);
        g.DrawString("移动：方向键 / WASD   ·   空格：等待   ·   R：重新开始",small,Brushes.LightGray,18,H*Tile+66);
        if(dead){using var overlay=new SolidBrush(Color.FromArgb(220,5,8,14));g.FillRectangle(overlay,0,0,ClientSize.Width,H*Tile);using var big=new Font("Segoe UI",28,FontStyle.Bold);var msg="你倒在了地牢深处";var size=g.MeasureString(msg,big);g.DrawString(msg,big,Brushes.White,(ClientSize.Width-size.Width)/2,(H*Tile-size.Height)/2);}
    }
    static void Draw(Graphics g,Point p,string s,Color c){using var f=new Font("Consolas",17,FontStyle.Bold);using var b=new SolidBrush(c);g.DrawString(s,f,b,p.X*Tile+5,p.Y*Tile+3);}
    void OnKeyDown(object? sender,KeyEventArgs e)
    {
        if(e.KeyCode==Keys.R){NewRun();return;} if(dead)return;
        var d=e.KeyCode switch{Keys.Up or Keys.W=>new Point(0,-1),Keys.Down or Keys.S=>new Point(0,1),Keys.Left or Keys.A=>new Point(-1,0),Keys.Right or Keys.D=>new Point(1,0),_=>Point.Empty};
        if(d==Point.Empty&&e.KeyCode!=Keys.Space)return; e.Handled=true;
        var next=new Point(player.X+d.X,player.Y+d.Y);
        if(d!=Point.Empty&&Inside(next)&&floor[next.X,next.Y])
        {
            int ei=enemies.IndexOf(next);
            if(ei>=0){enemies.RemoveAt(ei);turns++;}
            else{player=next;int pi=potions.IndexOf(player);if(pi>=0){potions.RemoveAt(pi);hp=Math.Min(maxHp,hp+4);}if(player==stairs){level++;maxHp++;hp=Math.Min(maxHp,hp+3);attack++;Generate();return;}}
        }
        EnemyTurn(); if(hp<=0)dead=true; Invalidate();
    }
    bool Inside(Point p)=>p.X>=0&&p.X<W&&p.Y>=0&&p.Y<H;
    void EnemyTurn(){for(int i=enemies.Count-1;i>=0;i--){var p=enemies[i];int dist=Math.Abs(p.X-player.X)+Math.Abs(p.Y-player.Y);if(dist==1){hp--;continue;}if(dist>7)continue;var options=new[]{new Point(p.X+Math.Sign(player.X-p.X),p.Y),new Point(p.X,p.Y+Math.Sign(player.Y-p.Y))}.OrderBy(_=>rng.Next()).ToArray();foreach(var n in options)if(Inside(n)&&floor[n.X,n.Y]&&n!=player&&!enemies.Contains(n)){enemies[i]=n;break;}}}
}
