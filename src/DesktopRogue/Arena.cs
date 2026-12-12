using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace DesktopRogue
{
    internal sealed partial class Renderer : IDisposable
    {
        const int Ink = 0x10131f, Gold = 0xffd582, Mint = 0x6fffe0, Red = 0xff5362;
        readonly Bitmap scene = new Bitmap(480,300);
        readonly Bitmap arena = new Bitmap(480,300);
        readonly SolidBrush brush = new SolidBrush(Color.White);
        // The active drawing surface is scoped to Draw and its helper methods.
#if NET8_0_OR_GREATER
        Graphics g = null!;
        Room? cached;
#else
        Graphics g;
        Room cached;
#endif
        int accent, moss, stone, tile;
        static Color RGB(int c) { return Color.FromArgb(c >> 16 & 255, c >> 8 & 255, c & 255); }

        void Box(int x, int y, int w, int h, int color, int alpha = 255)
        {
            brush.Color = Color.FromArgb(alpha, RGB(color));
            g.FillRectangle(brush, x, y, w, h);
        }

        void Oval(int x, int y, int rx, int ry, int color, int alpha = 255)
        {
            brush.Color = Color.FromArgb(alpha, RGB(color));
            g.FillEllipse(brush, x-rx, y-ry, rx*2, ry*2);
        }

        void Glow(int x, int y, int r, int color)
        {
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(x-r, y-r, r*2, r*2);
                using (var b = new PathGradientBrush(path))
                {
                    b.CenterColor = Color.FromArgb(105, RGB(color));
                    b.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(b, path);
                }
            }
        }

        void Block(int x, int y, int w, int h, int color)
        {
            Box(x, y, w, h, Ink);
            Box(x+1, y+1, w-2, h-3, color);
            Box(x+2, y+1, w-4, 1, 0xd4f3ff, 44);
            Box(x+1, y+h-4, w-2, 2, Ink, 92);
            Box(x+w-3, y+2, 2, h-5, Ink, 62);
            Box(x+2, y+2, 2, 1, 0xffffff, 28);
        }

        void BuildArena(Game game)
        {
            cached = game.Here;
            var rng = new Random(cached.Seed);
            int f = game.Floor-1;
            tile = new[] { 0x294146, 0x39334c, 0x483035 }[f];
            stone = new[] { 0x45576a, 0x584d72, 0x65494c }[f];
            moss = new[] { 0x367458, 0x795c98, 0x984836 }[f];
            accent = new[] { 0x83c871, 0xea99eb, 0xff9966 }[f];
            using (g = Graphics.FromImage(arena))
            {
                g.Clear(RGB(Ink));
                Box(32,66,416,204,tile);
                for (int y = 68; y < 270; y += 20)
                {
                    for (int x = 16 + (y/20%2)*16; x < 448; x += 32)
                    {
                        Box(x,y,31,19,0x081429,rng.Next(0,42));
                        Box(x,y+19,32,1,Ink,55);
                        Box(x+31,y,1,20,Ink,64);
                        Box(x+1,y,30,1,0xddddff,9);
                        if (rng.Next(5) == 0)
                        {
                            int dx = x + rng.Next(8,22);
                            for (int j = 0; j < 5; j++)
                            {
                                Box(dx,y+j*2,2,2,Ink,90);
                                dx += rng.Next(2) == 0 ? -2 : 2;
                            }
                        }
                    }
                }
                for (int i = 0; i < 470; i++)
                    Box(rng.Next(33,445),rng.Next(69,265),rng.Next(1,4),rng.Next(1,3),
                        i%3 == 0 ? 0xe6ffe3 : Ink, i%3 == 0 ? 18 : 75);
                if (cached.Kind != RoomKind.Battle)
                {
                    for (int j = 0; j < 3; j++)
                        for (int a = 0; a < 360; a++)
                        {
                            double rad = a * Math.PI / 180;
                            int r = j == 0 ? 41 : j == 1 ? 38 : 27;
                            if (j == 2 && a % 15 != 0) continue;
                            Box(240+(int)(r*Math.Cos(rad)),168+(int)(r*Math.Sin(rad)),
                                2,2,accent,52);
                        }
                }
                for (int j = 0; j < 12; j++)
                {
                    Box(32+j*2,68+j*2,416-j*4,1,Ink,120-j*9);
                    Box(32+j,267-j,416-j*2,1,Ink,135-j*10);
                    Box(32+j,68,1,200,Ink,130-j*10);
                    Box(447-j,68,1,200,Ink,130-j*10);
                }
                Box(0,35,480,33,0x171b2b);
                for (int y = 36; y < 66; y += 10)
                    for (int x = y == 46 ? -10 : 0; x < 480; x += 24)
                        Block(x,y,24,11,stone - rng.Next(0,16)*0x010101);
                for (int x = 0; x < 480; x += 30)
                {
                    Block(x,33,30,9,stone);
                    Block(x,268,30,14,stone);
                }
                for (int y = 40; y < 268; y += 19)
                {
                    Block(7,y,26,20,stone);
                    Block(447,y,26,20,stone);
                }
                foreach (int x in new[] { 20,100,380,460 })
                {
                    Block(x-9,40,18,27,stone);
                    Block(x-12,36,24,8,stone);
                    Block(x-12,61,24,9,stone);
                    Box(x-5,45,2,16,Ink,114);
                    Box(x+3,45,2,16,Ink,114);
                }
                for (int i = 0; i < 90; i++)
                {
                    int x = rng.Next(12,468);
                    if (Math.Abs(x-240) < 29 || Math.Abs(x-100)<12 || Math.Abs(x-380)<12) continue;
                    int n = rng.Next(1,10);
                    for (int j = 0; j < n; j++)
                    {
                        int y = 35 + j*3;
                        Box(x,y,2,4,Ink);
                        Box(x+(j%2 == 0 ? -2 : 1),y,3,3,moss);
                        Box(x+(j%2 == 0 ? -2 : 1),y,2,1,accent,135);
                    }
                }
                for (int i = 0; i < 220; i++)
                {
                    int x = rng.Next(35,445), y = rng.Next(2)==0 ? rng.Next(69,79) : rng.Next(257,268);
                    if (Math.Abs(x-240) < 28) continue;
                    Box(x,y,4,2,Ink,125);
                    Box(x,y-2,2,3,moss);
                    Box(x+2,y-4,1,4,accent,170);
                }
                foreach (int x in new[] { 60,420 })
                    foreach (int y in new[] { 87,246 })
                    {
                        Oval(x,y,12,4,Ink,160);
                        Box(x-5,y-8,2,8,0xffdab4);
                        Box(x-9,y-9,10,4,0xe35d51);
                        Box(x-7,y-11,6,3,0xff9668);
                        Box(x-6,y-10,2,2,0xffebbf);
                        Box(x+3,y-3,2,4,0xffdab4);
                        Box(x+1,y-5,6,3,0xe35d51);
                    }
                foreach (int x in new[] { 100,380 })
                    foreach (int y in new[] { 53,265 })
                    {
                        Glow(x,y,49,0xffa534);
                        Box(x-3,y,6,9,Ink);
                        Box(x-6,y+2,12,4,0x803e32);
                        Box(x-5,y+2,10,1,Gold);
                    }
            }
        }

        void Doors(Room room)
        {
            for (int i = 0; i < 4; i++)
            {
                Room target = room.Exits[i];
                if (target == null) continue;
                int hue = RoomColor(target);
                V p = Room.Doors[i];
                var state = g.Save();
                g.TranslateTransform(p.X, p.Y);
                g.RotateTransform(90*i);
                Block(-24,-22,8,23,stone);
                Block(16,-22,8,23,stone);
                Block(-24,-29,48,10,stone);
                Box(-16,-20,32,21,Ink);
                if (room.Clear)
                {
                    for (int j = 0; j < 8; j++) Box(-16,j-7,32,1,hue,30+j*11);
                    Box(-16,0,32,2,hue);
                    Box(-6,-10,12,2,hue);
                    Box(-4,-12,8,2,hue);
                    Box(-2,-14,4,2,hue);
                    Box(-2,-8,4,4,hue);
                }
                else
                {
                    for (int x = -14; x < 16; x += 6) Block(x,-19,5,20,stone);
                    Box(-16,-10,32,3,Ink);
                    Box(-4,-13,8,8,Red);
                    Box(-1,-11,2,5,Ink);
                }
                Box(-5,-28,10,8,Ink);
                Box(-3,-26,6,4,hue);
                g.Restore(state);
            }
        }

        static int RoomColor(Room r)
        {
            switch (r.Kind)
            {
                case RoomKind.Boss: return Red;
                case RoomKind.Shop: return Mint;
                case RoomKind.Shrine: return Gold;
                case RoomKind.Start: return 0xadccff;
                default: return 0xdddce2;
            }
        }

        public void Dispose()
        {
            brush.Dispose();
            scene.Dispose();
            arena.Dispose();
        }
    }
}
