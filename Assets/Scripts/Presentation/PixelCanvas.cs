using System;

namespace DesktopRogue
{
    // Top-left logical coordinates. Unity reads RGBA32 rows from the bottom up.
    internal sealed partial class PixelScene
    {
        public const int Width = 480, Height = 300;
        const int Ink = 0x10131f, Gold = 0xffd582, Mint = 0x6fffe0, Red = 0xff5362;
        public readonly uint[] Frame = new uint[Width * Height];
        uint[] arena=Array.Empty<uint>();
        int pitch=Width,rows=Height,offsetX,offsetY;
        void CacheTerrain(Room room)
        {
            offsetX=room.PanX;
            offsetY=room.PanY;
            pitch=Width+2*offsetX;
            rows=Height+2*offsetY;
            if(arena.Length<pitch*rows) arena=new uint[pitch*rows];
            pixels=arena;
        }

        void Follow(Game game)
        {
            var room=game.Here;
            int dx=room.PanX,dy=room.PanY;
            offsetX=Math.Max(-dx,Math.Min(dx,240-(int)Math.Round(game.Player.X)));
            offsetY=Math.Max(-dy,Math.Min(dy,168-(int)Math.Round(game.Player.Y)));
            if(dx==0 && dy==0) Array.Copy(arena,Frame,Frame.Length);
            else
            {
                int start=(dy+offsetY)*(Width+2*dx)+dx-offsetX;
                for(int y=0;y<Height;y++)
                    Array.Copy(arena,start+y*(Width+2*dx),Frame,y*Width,Width);
            }
            pitch=Width;
            rows=Height;
            pixels=Frame;
        }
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
            x += originX+offsetX;
            y += originY+offsetY;
            int right = Math.Min(pitch, x+w), bottom = Math.Min(rows, y+h);
            x = Math.Max(0,x);
            if (x >= right) return;
            uint src = Pack(color);
            for (int row = Math.Max(y,0); row < bottom; row++)
            {
                int offset = (rows-1-row)*pitch;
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
            x+=offsetX; y+=offsetY;
            uint src = Pack(color);
            for (int dy = Math.Max(-r,-y); dy <= r && y+dy < rows; dy++)
            for (int dx = Math.Max(-r,-x); dx <= r && x+dx < pitch; dx++)
            {
                int a = (int)(105 * (1 - Math.Sqrt(dx*dx + dy*dy)/r));
                if (a <= 0) continue;
                int i = (rows-1-y-dy)*pitch + x+dx;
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
