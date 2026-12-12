using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace DesktopRogue
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
#if NET8_0_OR_GREATER
            ApplicationConfiguration.Initialize();
#else
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
#endif
            Application.Run(new GameForm());
        }
    }

    internal sealed class GameForm : Form
    {
        readonly Timer timer = new Timer { Interval = 10 };
        readonly Stopwatch clock = Stopwatch.StartNew();
        readonly HashSet<Keys> held = new HashSet<Keys>();
        readonly Renderer renderer = new Renderer();
        Game game = new Game(Environment.TickCount);
        bool bomb;
        double last, elapsed;

        public GameForm()
        {
            Text = "烬灯秘窟  ·  Ember Hollow";
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(12, 14, 23);
            DoubleBuffered = true;
            StartPosition = FormStartPosition.CenterScreen;
            var area = Screen.FromControl(this).WorkingArea;
            int scale = area.Width >= 1480 && area.Height >= 970 ? 3 : 2;
            ClientSize = new Size(480 * scale, 300 * scale);
            MinimumSize = new Size(496, 340);
            KeyPreview = true;
            KeyDown += (s, e) => Press(e);
            KeyUp += (s, e) => held.Remove(e.KeyCode);
            Deactivate += (s, e) => {
                held.Clear();
                bomb = false;
                if (game.State == Phase.Playing) game.Pause();
                Invalidate();
            };
            timer.Tick += (s, e) => Frame();
            timer.Start();
        }

        protected override bool IsInputKey(Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;
            return (key >= Keys.Left && key <= Keys.Down) || base.IsInputKey(keyData);
        }

        void Press(KeyEventArgs e)
        {
            if (!held.Add(e.KeyCode)) return;
            if (e.KeyCode == Keys.R || e.KeyCode == Keys.F2)
            {
                game = new Game(e.KeyCode == Keys.F2 ? game.Seed : Environment.TickCount);
                bomb = false;
            }
            if (e.KeyCode == Keys.Escape)
            {
                game.Pause();
                bomb = false;
            }
            if (e.KeyCode == Keys.Space && game.State == Phase.Playing) bomb = true;
            Invalidate();
        }

        int Axis(Keys positive, Keys negative)
        {
            return (held.Contains(positive) ? 1 : 0) - (held.Contains(negative) ? 1 : 0);
        }

        void Frame()
        {
            double now = clock.Elapsed.TotalSeconds;
            elapsed += Math.Min(.1, now - last);
            last = now;
            if (game.State != Phase.Playing) { elapsed = 0; return; }
            if (elapsed < Game.Step) return;
            while (elapsed >= Game.Step)
            {
                game.Tick(new V(Axis(Keys.D,Keys.A), Axis(Keys.S,Keys.W)),
                    new V(Axis(Keys.Right,Keys.Left), Axis(Keys.Down,Keys.Up)), bomb);
                elapsed -= Game.Step;
                bomb = false;
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            renderer.Draw(e.Graphics, ClientSize, game);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { timer.Dispose(); renderer.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
