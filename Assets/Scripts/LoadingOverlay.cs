using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using static DesktopRogue.EmberUI;

namespace DesktopRogue
{
    public sealed class LoadingOverlay : MonoBehaviour
    {
        static LoadingOverlay current;
        public static bool Busy => current;
        public static bool Opaque => current && current.group && current.group.alpha>=1;
        static readonly string[] Tips={
            "遇到紫色裂纹时，在墙边震爆可打开暗室",
            "完成试炼后进入暗室，踏入金色回廊可直达守卫",
            "灯油还够再熬一夜。",
            "清空房间后会保存安全点，战斗中退出可从安全点继续",
            "碎掉的光，也能缝回来。"
        };
        EmberUI ui;
        CanvasGroup group;

        public static void Travel(string scene)
        {
            if(Busy) return;
            current=new GameObject("LoadingOverlay").AddComponent<LoadingOverlay>();
            DontDestroyOnLoad(current.gameObject);
            current.StartCoroutine(current.Load(scene));
        }

        IEnumerator Load(string scene)
        {
            ui=new EmberUI(transform,32767);
            group=ui.Root.gameObject.AddComponent<CanvasGroup>();
            var screen=ImageAt(ui.Root,"Shade",0,0,0,0,Ink);
            screen.raycastTarget=true;
            Fill(screen.rectTransform);
            var lamp=ImageAt(ui.Root,"Lamp",0,40,117,159,0xffffff,ui.Lantern);
            Label(ui.Root,scene=="Main"?"潜 入 梦 茧":"回 到 提 灯 镇",0,-88,680,26,Gold);
            Label(ui.Root,Tips[Random.Range(0,Tips.Length)],0,-240,1040,24);
            var stars=new RectTransform[13];
            for(int i=0;i<stars.Length;i++)
            {
                stars[i]=ImageAt(ui.Root,"Spark",(i-6)*19,-148,6,6,Gold).rectTransform;
                stars[i].localRotation=Quaternion.Euler(0,0,45);
            }
            bool calm=PlayerPrefs.GetInt("Ember.Controls.Calm",0)!=0;
            float start=Time.realtimeSinceStartup;
            yield return null;
            var op=SceneManager.LoadSceneAsync(scene,LoadSceneMode.Single);
            op.allowSceneActivation=false;
            while(true)
            {
                float time=Time.realtimeSinceStartup-start;
                float t=Mathf.Min(Mathf.Clamp01(time/.62f),Mathf.Clamp01(op.progress/.9f));
                lamp.color=Color.Lerp(RGB(0x513451),Color.white,t);
                if(!calm) lamp.rectTransform.localRotation=Quaternion.Euler(0,0,5*Mathf.Sin(time*6));
                for(int i=0;i<stars.Length;i++) stars[i].localScale=Vector3.one*(i<=12*t?1.25f:.35f);
                if(t>=1) break;
                yield return null;
            }
            op.allowSceneActivation=true;
            yield return op;
            yield return null;
            for(float t=0;t<.2f;t+=Time.unscaledDeltaTime)
            {
                group.alpha=1-Mathf.SmoothStep(0,1,t/.2f);
                yield return null;
            }
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if(current==this) current=null;
            ui?.Dispose();
        }
    }
}
