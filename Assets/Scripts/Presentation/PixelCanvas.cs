using System;

namespace DesktopRogue
{
    // Top-left logical coordinates. Unity reads RGBA32 rows from the bottom up.
    internal sealed partial class PixelScene
    {
        public const int Width = 480, Height = 300;
        const int Ink = 0x241c32, Gold = 0xffd580, Mint = 0x8af0cb, Red = 0xff545f;
        public const int PrintScale=3;
        public readonly int Scale;
        public int RasterWidth => Width*Scale;
        public int RasterHeight => Height*Scale;
        public readonly uint[] Frame;
        public PixelScene(int scale=1)
        {
            Scale=scale;
            pitch=RasterWidth;
            rows=RasterHeight;
            Frame=pixels=new uint[pitch*rows];
        }
        uint[] arena=Array.Empty<uint>();
        int pitch,rows,offsetX,offsetY;
        void CacheTerrain(Room room)
        {
            offsetX=room.PanX;
            offsetY=room.PanY;
            pitch=(Width+2*offsetX)*Scale;
            rows=(Height+2*offsetY)*Scale;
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
                int stride=(Width+2*dx)*Scale;
                int start=((dy+offsetY)*stride+dx-offsetX)*Scale;
                for(int y=0;y<RasterHeight;y++)
                    Array.Copy(arena,start+y*stride,Frame,y*RasterWidth,RasterWidth);
            }
            pitch=RasterWidth;
            rows=RasterHeight;
            pixels=Frame;
        }
        uint[] pixels;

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
            x=(x+offsetX)*Scale;
            y=(y+offsetY)*Scale;
            w*=Scale; h*=Scale;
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
            Wash((x+offsetX)*Scale,(y+offsetY)*Scale,rx*Scale,ry*Scale,Pack(color),alpha);
        }

        void LampLight(int x,int y,int radius,int color)
        {
            Oval(x,y,radius,radius,color,12);
            Oval(x,y,radius*3/4,radius*3/4,color,18);
            Oval(x,y,radius/2,radius/2,color,26);
        }

        void Glow(int x, int y, int r, int color)
        {
            x=(x+offsetX)*Scale; y=(y+offsetY)*Scale; r*=Scale;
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
            float cx=(x+offsetX)*Scale,cy=(y+offsetY)*Scale;
            float outer=r*Scale,inner=Math.Max(0,outer-1.55f*Scale);
            for(int j=(int)(cy-outer);j<cy+outer;j++)
            {
                float dy=j+.5f-cy;
                float w=(float)Math.Sqrt(outer*outer-dy*dy);
                float gap=(float)Math.Sqrt(Math.Max(0,inner*inner-dy*dy));
                SpanRow(j,cx-w,cx-gap,Pack(color),255);
                SpanRow(j,cx+gap,cx+w,Pack(color),255);
            }
        }
    }
}
