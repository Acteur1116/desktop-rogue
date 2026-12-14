using System;

namespace DesktopRogue
{
    // Coordinates remain in game units. Curves, silhouettes and strokes are
    // rasterised at the target density without intermediate Unity objects.
    internal sealed partial class PixelScene
    {
        const int Line=0x2c1d30, Milk=0xfff0ce, Paper=0xfff9e6;
        static int Mix(int a,int b,int alpha) => (int)(Blend((uint)a,(uint)b,alpha)&0xffffff);
        readonly V[] points=new V[192];
        readonly float[] crossings=new float[192];
        int pointCount;

        void SpanRow(int y,float left,float right,uint color,int alpha)
        {
            if(y<0 || y>=rows || right<=0 || left>=pitch || right<=left) return;
            left=Math.Max(0,left); right=Math.Min(pitch,right);
            int a=(int)left,b=(int)right,at=(rows-1-y)*pitch;
            if(a==b) { pixels[at+a]=Blend(pixels[at+a],color,(int)(alpha*(right-left))); return; }
            if(a<left) { pixels[at+a]=Blend(pixels[at+a],color,(int)(alpha*(a+1-left))); a++; }
            if(alpha==255) for(int i=at+a;i<at+b;i++) pixels[i]=color;
            else for(int i=at+a;i<at+b;i++) pixels[i]=Blend(pixels[i],color,alpha);
            if(b<right) pixels[at+b]=Blend(pixels[at+b],color,(int)(alpha*(right-b)));
        }

        void Wash(float x,float y,float rx,float ry,uint color,int alpha=255)
        {
            if(ry<=0 || rx<=0) return;
            int top=Math.Max(0,(int)(y-ry)),bottom=Math.Min(rows,(int)(y+ry+1));
            for(int j=top;j<bottom;j++)
            {
                float d=(j+.5f-y)/ry;
                if(d*d>=1) continue;
                float dx=rx*(float)Math.Sqrt(1-d*d);
                SpanRow(j,x-dx,x+dx,color,alpha);
            }
        }

        void Ribbon(V a,V b,float radius,uint color)
        {
            float u=b.X-a.X,v=b.Y-a.Y;
            int n=(int)Math.Ceiling(Math.Max(Math.Abs(u),Math.Abs(v))/Math.Max(.62f,radius*.65f));
            if(n<1) n=1;
            for(int i=0;i<n;i++)
                Wash(a.X+i*u/n,a.Y+i*v/n,radius,radius,color);
        }

        void PaintPath(int fill,int outline,float weight,int alpha)
        {
            int n=pointCount;
            if(fill>=0)
            {
                float top=rows,bottom=0;
                for(int j=0;j<n;j++)
                {
                    top=Math.Min(top,points[j].Y); bottom=Math.Max(bottom,points[j].Y);
                }
                uint color=Pack(fill);
                int last=Math.Min(rows,(int)(bottom+1));
                for(int y=Math.Max(0,(int)top);y<last;y++)
                {
                    float row=y+.5f;
                    int count=0;
                    var a=points[n-1];
                    for(int j=0;j<n;j++)
                    {
                        V b=points[j];
                        if((a.Y<=row)!=(b.Y<=row))
                        {
                            float xx=a.X+(row-a.Y)*(b.X-a.X)/(b.Y-a.Y);
                            int k=count++;
                            while(k>0 && xx<crossings[k-1]) { crossings[k]=crossings[k-1]; k--; }
                            crossings[k]=xx;
                        }
                        a=b;
                    }
                    for(int i=1;i<count;i+=2) SpanRow(y,crossings[i-1],crossings[i],color,alpha);
                }
            }
            if(outline<0 || weight<=0) return;
            uint ink=Pack(outline);
            float r=Math.Max(.55f,weight*.5f);
            for(int i=1;i<n;i++) Ribbon(points[i-1],points[i],r,ink);
            if(fill>=0) Ribbon(points[n-1],points[0],r,ink);
            else Wash(points[n-1].X,points[n-1].Y,r,r,ink);
        }

        Pen At(float x,float y,float scale=1,bool flip=false,int turn=0) =>
            new Pen(this,x,y,scale,flip,turn);

        // A pen carries its local pose. Finish each path before starting another.
        readonly struct Pen
        {
            readonly PixelScene page;
            readonly float x,y,z,sx;
            readonly int rotation;
            internal Pen(PixelScene page,float x,float y,float scale,bool flip,int turn)
            {
                this.page=page;
                this.x=(x+page.offsetX)*page.Scale;
                this.y=(y+page.offsetY)*page.Scale;
                z=scale*page.Scale;
                sx=flip?-z:z;
                rotation=turn;
            }
            V Point(float u,float v)
            {
                u*=sx; v*=z;
                return rotation switch {1=>new V(x-v,y+u),2=>new V(x-u,y-v),3=>new V(x+v,y-u),_=>new V(x+u,y+v)};
            }
            public Pen M(float u,float v) { page.pointCount=0; return L(u,v); }
            public Pen L(float u,float v) { page.points[page.pointCount++]=Point(u,v); return this; }
            public Pen Q(float u,float v,float a,float b)
            {
                V p=page.points[page.pointCount-1],c=Point(u,v),d=Point(a,b);
                for(int i=1;i<=8;i++)
                {
                    float t=i*.125f,s=1-t;
                    page.points[page.pointCount++]=p*(s*s)+c*(2*s*t)+d*(t*t);
                }
                return this;
            }
            public Pen C(float u,float v,float a,float b,float m,float n)
            {
                V p=page.points[page.pointCount-1],c=Point(u,v),d=Point(a,b),e=Point(m,n);
                int steps=Math.Abs(p.X-e.X)+Math.Abs(p.Y-e.Y)>130?24:12;
                for(int i=1;i<=steps;i++)
                {
                    float t=(float)i/steps,s=1-t;
                    page.points[page.pointCount++]=p*(s*s*s)+c*(3*s*s*t)+d*(3*s*t*t)+e*(t*t*t);
                }
                return this;
            }
            public void F(int color,float weight=1.2f,int edge=Line,int opacity=255) =>
                page.PaintPath(color,edge,weight*z,opacity);
            public void S(int color=Line,float weight=1) => page.PaintPath(-1,color,weight*z,255);
            public void D(float u,float v,float w,float h,int color,float border=0,int edge=Line,int alpha=255)
            {
                V p=Point(u,v);
                if((rotation&1)!=0) (w,h)=(h,w);
                if(border>0) page.Wash(p.X,p.Y,(w+border*.5f)*z,(h+border*.5f)*z,Pack(edge));
                page.Wash(p.X,p.Y,(w-border*.5f)*z,(h-border*.5f)*z,Pack(color),alpha);
            }
            public void Star(float a,float b,float r,int c)
            {
                float k=r*.26f;
                M(a,b-r).L(a+k,b-k).L(a+r,b).L(a+k,b+k).L(a,b+r).L(a-k,b+k).L(a-r,b).L(a-k,b-k).F(c,0);
            }
            public void Round(float a,float b,float w,float h,float r,int c,float edge=1,int outline=Line)
            {
                float m=a+w,n=b+h;
                M(a+r,b).L(m-r,b).Q(m,b,m,b+r).L(m,n-r).Q(m,n,m-r,n)
                    .L(a+r,n).Q(a,n,a,n-r).L(a,b+r).Q(a,b,a+r,b).F(c,edge,outline);
            }
        }
    }
}
