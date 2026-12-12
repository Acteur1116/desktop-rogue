using System;

namespace DesktopRogue
{
    // Top-left logical coordinates. Unity reads RGBA32 rows from the bottom up.
    internal sealed partial class PixelScene
    {
        public const int Width = 480, Height = 300;
        const int Ink = 0x10131f, Gold = 0xffd582, Mint = 0x6fffe0, Red = 0xff5362;
        public readonly uint[] Frame = new uint[Width * Height];
        readonly uint[] arena = new uint[Width * Height];
        uint[] pixels;
        int originX, originY, rotation;

        static uint Pack(int color)
        {
            return 0xff000000u | (uint)((color & 255) << 16 | (color & 0xff00) | color >> 16);
        }

        static uint Blend(uint dst, uint src, int a)
        {
            int b = 255 - a;
            return 0xff000000u |
                (uint)(((dst & 255) * b + (src & 255) * a) / 255) |
                (uint)((((dst >> 8 & 255) * b + (src >> 8 & 255) * a) / 255) << 8) |
                (uint)((((dst >> 16 & 255) * b + (src >> 16 & 255) * a) / 255) << 16);
        }

        void Box(int x, int y, int w, int h, int color, int alpha = 255)
        {
            // Door primitives use a local coordinate system rotated in quarter turns.
            switch (rotation)
            {
                case 1: (x, y, w, h) = (-y-h, x, h, w); break;
                case 2: (x, y) = (-x-w, -y-h); break;
                case 3: (x, y, w, h) = (y, -x-w, h, w); break;
            }
            x += originX;
            y += originY;
            int right = Math.Min(Width, x+w), bottom = Math.Min(Height, y+h);
            x = Math.Max(0,x);
            if (x >= right) return;
            uint src = Pack(color);
            for (int row = Math.Max(y,0); row < bottom; row++)
            {
                int offset = (Height-1-row)*Width;
                for (int i = offset+x; i < offset+right; i++)
                    pixels[i] = alpha == 255 ? src : Blend(pixels[i],src,alpha);
            }
        }

        void Oval(int x, int y, int rx, int ry, int color, int alpha = 255)
        {
            for (int row = -ry; row < ry; row++)
            {
                double t = (row + .5) / ry;
                int half = (int)Math.Round(rx * Math.Sqrt(1 - t*t));
                Box(x-half, y+row, half*2, 1, color, alpha);
            }
        }

        void LampLight(int x,int y,int radius,int color)
        {
            Oval(x,y,radius,radius,color,12);
            Oval(x,y,radius*3/4,radius*3/4,color,18);
            Oval(x,y,radius/2,radius/2,color,26);
        }

        void Glow(int x, int y, int r, int color)
        {
            uint src = Pack(color);
            for (int dy = Math.Max(-r,-y); dy <= r && y+dy < Height; dy++)
            for (int dx = Math.Max(-r,-x); dx <= r && x+dx < Width; dx++)
            {
                int a = (int)(105 * (1 - Math.Sqrt(dx*dx + dy*dy)/r));
                if (a <= 0) continue;
                int i = (Height-1-y-dy)*Width + x+dx;
                pixels[i] = Blend(pixels[i],src,a);
            }
        }

        void Ring(int x, int y, int r, int color)
        {
            for (int dy = -r; dy <= r; dy++)
            {
                int dx = (int)Math.Sqrt(r*r - dy*dy);
                int inner = (int)Math.Sqrt(Math.Max(0, (r-2)*(r-2) - dy*dy));
                int span = dx - inner + 1;
                Box(x-dx,y+dy,span,1,color);
                Box(x+inner,y+dy,span,1,color);
            }
        }
    }
}
