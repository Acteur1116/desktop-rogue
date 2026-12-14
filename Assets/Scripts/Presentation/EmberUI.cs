using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DesktopRogue
{
    // Coordinates use the centre of a 1280 x 800 canvas. Keep controls inside ±360 on Y.
    internal sealed class EmberUI
    {
        public const int Ink=0x20142a, Gold=0xffd582, Mint=0x6fffe0, Mist=0xd9d2e9, Blue=0x5a6988;
        public static Color RGB(int c,float alpha=1) => new Color((c>>16)/255f,(c>>8&255)/255f,(c&255)/255f,alpha);
        public readonly RectTransform Root;
        public readonly Sprite Copper,Slate,Lantern,Star;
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
            Copper=Frame(0xffcd75,0x593749);
            Slate=Frame(0x927492,0x30253f);
            Lantern=Lamp();
            Star=Lamp(true);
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
            texture.filterMode=FilterMode.Bilinear;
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
            var tex=new Texture2D(56,56,TextureFormat.RGBA32,false);
            for(int x=0;x<56;x++)
            for(int y=0;y<56;y++)
            {
                float u=Mathf.Max(0,19-Mathf.Min(x,55-x)),v=Mathf.Max(0,19-Mathf.Min(y,55-y));
                float d=19-Mathf.Sqrt(u*u+v*v);
                int c=d<2?Ink:d<4?edge:d<6?Ink:d<8?inside+0x15121b:inside;
                tex.SetPixel(x,y,RGB(c,Mathf.Clamp01(d+.5f)));
            }
            return Make(tex,23);
        }

        Sprite Lamp(bool star=false)
        {
            var tex=new Texture2D(120,156,TextureFormat.RGBA32,false);
            tex.SetPixelData(PixelScene.Emblem(star),0);
            return Make(tex);
        }

        public void Sky()
        {
            var view=new PixelScene(PixelScene.PrintScale);
            view.NightSky();
            var tex=new Texture2D(view.RasterWidth,view.RasterHeight,TextureFormat.RGBA32,false);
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
