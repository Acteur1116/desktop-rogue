using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DesktopRogue
{
    // Coordinates use the centre of a 1280 x 800 canvas. Keep controls inside ±360 on Y.
    internal sealed class EmberUI
    {
        public const int Ink=0x10131f, Gold=0xffd582, Mint=0x6fffe0, Mist=0xd9d2e9, Blue=0x5a6988;
        public static Color RGB(int c,float alpha=1) => new Color((c>>16)/255f,(c>>8&255)/255f,(c&255)/255f,alpha);
        public readonly RectTransform Root;
        public readonly Sprite Copper,Slate,Lantern;
        readonly List<Object> owned=new List<Object>();

        public EmberUI(Transform owner,int order=0)
        {
            var go=new GameObject("Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            Root=(RectTransform)go.transform;
            Root.SetParent(owner,false);
            var canvas=go.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=order;
            var scale=go.GetComponent<CanvasScaler>();
            scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution=new Vector2(1280,800);
            scale.matchWidthOrHeight=.5f;
            Copper=Frame(0xbe8649,0x282232);
            Slate=Frame(Blue,0x181c2c);
            Lantern=Lamp();
        }

        public static RectTransform Rect(Transform parent,string name,float x,float y,float w,float h)
        {
            var rect=(RectTransform)new GameObject(name,typeof(RectTransform)).transform;
            rect.SetParent(parent,false);
            rect.anchoredPosition=new Vector2(x,y);
            rect.sizeDelta=new Vector2(w,h);
            return rect;
        }

        public static void Fill(RectTransform r)
        {
            r.anchorMin=Vector2.zero;
            r.anchorMax=Vector2.one;
            r.offsetMin=r.offsetMax=Vector2.zero;
        }

        public static Image ImageAt(Transform parent,string name,float x,float y,float w,float h,int color=0xffffff,Sprite art=null)
        {
            var image=Rect(parent,name,x,y,w,h).gameObject.AddComponent<Image>();
            image.color=RGB(color);
            image.sprite=art;
            if(art && art.border!=Vector4.zero) image.type=Image.Type.Sliced;
            image.raycastTarget=false;
            return image;
        }

        public static Text Label(Transform parent,string text,float x,float y,float w,int size,int color= Mist,TextAnchor align=TextAnchor.MiddleCenter)
        {
            var t=Rect(parent,"Label",x,y,w,size*1.5f).gameObject.AddComponent<Text>();
            t.font=DisplaySettings.Font;
            t.fontSize=size;
            t.alignment=align;
            t.color=RGB(color);
            t.text=text;
            t.horizontalOverflow=HorizontalWrapMode.Overflow;
            t.verticalOverflow=VerticalWrapMode.Overflow;
            t.raycastTarget=false;
            t.supportRichText=false;
            return t;
        }

        Sprite Make(Texture2D texture,int border=0)
        {
            texture.filterMode=FilterMode.Point;
            texture.wrapMode=TextureWrapMode.Clamp;
            texture.Apply(false,true);
            var result=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),Vector2.one*.5f,
                100,0,SpriteMeshType.FullRect,Vector4.one*border);
            owned.Add(result);
            owned.Add(texture);
            return result;
        }

        Sprite Frame(int edge,int inside)
        {
            var tex=new Texture2D(25,25,TextureFormat.RGBA32,false);
            for(int x=0;x<25;x++)
            for(int y=0;y<25;y++)
            {
                int i=Mathf.Min(x,24-x),j=Mathf.Min(y,24-y),d=Mathf.Min(i,j);
                int diamond=Mathf.Abs(i-4)+Mathf.Abs(j-4);
                int c=diamond==0?0xffffcf:diamond==1?Gold:diamond==2?Ink:diamond==3?edge:
                    d==2?edge:d==0?Ink:d==4?(inside==0x181c2c?0x26344b:0x573946):
                    y>=18 && d>4?inside+0x050507:inside;
                tex.SetPixel(x,y,i+j<4?Color.clear:RGB(c));
            }
            return Make(tex,11);
        }

        Sprite Lamp()
        {
            var tex=new Texture2D(39,53,TextureFormat.RGBA32,false);
            for(int y=0;y<53;y++)
            for(int x=0;x<39;x++)
            {
                int u=Mathf.Abs(x-19),v=y-22,c=0;
                if(u<=12 && y>=7 && y<=35) c=u>=10?0x581f2b:0xc75925;
                if(u<=9 && y>=9 && y<=33) c=0xff9c32;
                if(v*v+u*u*2<102 && v<6-u) c=Gold;
                if(u<=3 && v>=-9 && v<6-2*u) c=0xffffce;
                if(u==8 && y>=8 && y<=35)c=0x712f29;
                if((y==19 || y==28) && u<11)c=0xec7525;
                if(y>=36 && y<45 && u<=15-(y-36)) c=(y%4==0 || u<3)?Gold:0x843e34;
                if(y>=45 && y<52 && (u==4 || y==51&&u<4))c=Gold;
                if(y>=3 && y<=8 && u<=8+(y-3))c=0x77362a;
                if((y==7 || y==36) && u<16)c=Gold;
                if((y==5 || y==34) && u<14)c=0x291c2b;
                if(y<4 && u<=1)c=Gold;
                tex.SetPixel(x,y,c==0?Color.clear:RGB(c));
            }
            return Make(tex);
        }

        public void Sky()
        {
            var view=new PixelScene();
            view.NightSky();
            var tex=new Texture2D(PixelScene.Width,PixelScene.Height,TextureFormat.RGBA32,false);
            tex.SetPixelData(view.Frame,0);
            var sky=ImageAt(Root,"Moonrise",0,0,1280,800,0xffffff,Make(tex));
            var fit=sky.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio=1.6f;
            fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;
        }

        public void Dispose()
        {
            foreach(var o in owned) Object.Destroy(o);
            owned.Clear();
        }
    }
}
