using System;
using UnityEngine;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        static ArtLibrary Art => ArtLibrary.Current;

        // Grid indices start at the upper left. Unity stores RGBA rows bottom first.
        // Sampling is confined to one cell even when the viewport clips a flipped sprite.
        void Stamp(Texture2D texture,float x,float y,float width,float height,
            int col=0,int row=0,int columns=1,int lines=1,bool mirror=false,int turn=0,
            int cropWidth=0,int cropHeight=0,int tint=-1)
        {
            int w=(int)Math.Round(width*Scale),h=(int)Math.Round(height*Scale);
            if(w<1 || h<1) return;
            int dw=(turn&1)==0?w:h,dh=(turn&1)==0?h:w;
            int left=(int)Math.Round((x+offsetX)*Scale-dw*.5f);
            int top=(int)Math.Round((y+offsetY)*Scale-dh*.5f);
            int minX=Math.Max(0,-left),maxX=Math.Min(dw,pitch-left);
            int minY=Math.Max(0,-top),maxY=Math.Min(dh,rows-top);
            if(minX>=maxX || minY>=maxY) return;
            int stride=texture.width,cw=stride/columns,ch=texture.height/lines;
            int sw=cropWidth>0?cropWidth:cw,sh=cropHeight>0?cropHeight:ch;
            int sx=col*cw+(cw-sw)/2,sy=(lines-row)*ch-1-(ch-sh)/2;
            var data=texture.GetPixelData<uint>(0);
            uint key=tint<0?0:Pack(tint);
            for(int j=minY;j<maxY;j++)
            {
                int dst=(rows-top-1-j)*pitch+left;
                for(int i=minX;i<maxX;i++)
                {
                    int u=i,v=j;
                    switch(turn)
                    {
                        case 1: u=j; v=h-i-1; break;
                        case 2: u=w-i-1; v=h-j-1; break;
                        case 3: u=w-j-1; v=i; break;
                    }
                    if(mirror) u=w-1-u;
                    int tx=(2*u+1)*sw/(2*w),ty=(2*v+1)*sh/(2*h);
                    uint color=data[(sy-ty)*stride+sx+tx];
                    int opacity=(int)(color>>24);
                    if(opacity==0) continue;
                    if(tint>=0 && (color&0xffffff)==0xffffff) color=key;
                    pixels[dst+i]=opacity==255?color:Blend(pixels[dst+i],color,opacity);
                }
            }
        }
    }
}
