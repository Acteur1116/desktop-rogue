using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static DesktopRogue.EmberUI;

namespace DesktopRogue
{
    public sealed class TitleMenu : MonoBehaviour
    {
        sealed class Choice
        {
            public Selectable Widget;
            public Image Frame;
            public Text Caption;
            public RectTransform Spark;
            public bool Active;
        }
        readonly List<Choice> home=new List<Choice>(),options=new List<Choice>();
        readonly Preferences prefs=new Preferences();
        readonly Choice[] cards=new Choice[SaveStore.SlotCount],bindings=new Choice[11];
        readonly Text[] summary=new Text[SaveStore.SlotCount],totals=new Text[SaveStore.SlotCount];
        readonly RectTransform[] sparks=new RectTransform[32];
        readonly List<Choice> guide=new List<Choice>();
        List<Choice> page;
        Choice focus,resume,start,settings;
        RectTransform menu,panel,manual,lamp;
        Text hint,status;
        SaveStore[] slots;
        int index;
        SaveStore slot => slots[index];
        Progress data => slot.Data;
        EmberUI ui;
        SoundBank sounds;
        int listenFrame;
        static readonly string[] Actions={"向上","向下","向左","向右","向上射击","向下射击","向左射击","向右射击","震爆","法器","地图与背包"};

        void Awake()
        {
            GameContent.Load();
            DisplaySettings.Apply();
            prefs.Load();
            slots=SessionBridge.OpenSlots();
            index=SessionBridge.ActiveSlot;
            sounds=new SoundBank(gameObject);
            sounds.Volume(data.Volume,data.Muted);
            GetComponent<EventSystem>().sendNavigationEvents=false;
            ui=new EmberUI(transform);
            ui.Sky();
            lamp=ImageAt(ui.Root,"Wisp",65,67,38,42,Gold,ui.Star).rectTransform;
            for(int i=0;i<sparks.Length;i++)
            {
                int size=i%4==0?5:3;
                sparks[i]=ImageAt(ui.Root,"Firefly",0,0,size*2,size*2,i%3==0?Mist:Gold,ui.Star).rectTransform;
            }
            menu=Rect(ui.Root,"Title",0,0,1280,800);
            Label(menu,"烬灯秘窟",-332,251,530,94,0x562e39);
            Label(menu,"烬灯秘窟",-332,257,530,94,Gold);
            Label(menu,"EMBER HOLLOW   ·   无梦之眠",-332,178,540,24,Mint);
            Label(menu,"提灯镇已沉睡，携微光潜入九重梦茧",-332,122,550,22);
            resume=ButtonAt(home,menu,"继续冒险",-332,29,392,62,()=>Launch(StartMode.Continue));
            start=ButtonAt(home,menu,"新的入梦",-332,-46,392,62,()=>Launch(StartMode.Select));
            settings=ButtonAt(home,menu,"操作与视听",-332,-121,392,62,OpenOptions);
            ButtonAt(home,menu,"提灯人手册",-332,-196,392,62,OpenManual);
            ButtonAt(home,menu,"退出游戏",-332,-271,392,62,Quit);
            Label(menu,"旅 行 档 案",338,287,444,32,Gold);
            for(int i=0;i<cards.Length;i++)
            {
                int n=i;
                var card=cards[i]=ButtonAt(home,menu,"",338,149-i*176,454,156,()=>Choose(n));
                card.Caption.rectTransform.anchoredPosition=new Vector2(0,44);
                card.Caption.fontSize=26;
                summary[i]=Label(card.Frame.transform,"",0,0,436,21);
                totals[i]=Label(card.Frame.transform,"",0,-43,436,20,Mint);
            }
            status=Label(menu,"",338,-305,530,19,Gold);
            Label(menu,"W / S  选择      Enter  确认      Esc  返回      F11  全屏",-310,-345,612,19);
            Label(menu,"v"+Application.version,532,-345,158,20);
            page=home;
            Refresh();
            Focus(resume.Widget.interactable?resume:start.Widget.interactable?start:settings,false);
        }

        Choice Control<T>(List<Choice> list,Transform parent,string caption,int x,int y,int w,int h) where T:Selectable
        {
            var image=ImageAt(parent,typeof(T).Name+" "+caption,x,y,w,h,0xffffff,ui.Slate);
            image.raycastTarget=true;
            var obj=image.gameObject;
            var item=new Choice {Frame=image, Widget=obj.AddComponent<T>(),
                Caption=Label(obj.transform,caption,0,0,w-40,h>=60?26:22),
                Spark=ImageAt(obj.transform,"Focus",23-w/2,0,16,16,Gold,ui.Star).rectTransform};
            item.Widget.targetGraphic=image;
            item.Widget.transition=Selectable.Transition.None;
            item.Widget.navigation=new Navigation {mode=Navigation.Mode.None};
            item.Spark.gameObject.SetActive(false);
            var enter=new EventTrigger.Entry {eventID=EventTriggerType.PointerEnter};
            enter.callback.AddListener(_=>Focus(item));
            obj.AddComponent<EventTrigger>().triggers.Add(enter);
            list.Add(item);
            return item;
        }

        Choice ButtonAt(List<Choice> list,Transform parent,string text,int x,int y,int w,int h,Action act)
        {
            var c=Control<Button>(list,parent,text,x,y,w,h);
            ((Button)c.Widget).onClick.AddListener(()=>{
                if(LoadingOverlay.Busy || list!=page || prefs.Waiting) return;
                sounds.Play(Cue.Menu);
                act();
            });
            return c;
        }

        void Paint(Choice c)
        {
            bool enabled=c.Widget.interactable,hot=c==focus && enabled;
            c.Spark.gameObject.SetActive(hot);
            c.Frame.sprite=hot||c.Active?ui.Copper:ui.Slate;
            c.Frame.color=enabled?Color.white:RGB(0x9999ac);
            c.Caption.color=RGB(!enabled?0x938eaa:hot?Gold:c.Active?Mint:Mist);
        }

        void Focus(Choice c,bool play=true)
        {
            if(!page.Contains(c) || c==focus || !c.Widget.interactable || prefs.Waiting || LoadingOverlay.Busy && play) return;
            var prev=focus;
            focus=c;
            if(prev!=null && prev.Frame) Paint(prev);
            Paint(c);
            if(play) sounds.Play(Cue.Menu);
        }

        void Refresh()
        {
            for(int i=0;i<slots.Length;i++)
            {
                var s=slots[i];
                cards[i].Widget.interactable=!s.ReadOnly;
                cards[i].Active=index==i;
                cards[i].Caption.text="档案 0"+(i+1)+(s.ReadOnly?"   /   只读":i==index?"   /   使用中":"");
                summary[i].text=s.ReadOnly?s.Notice:s.Data.HasRun?s.Data.ResumeLabel:"暂无续局";
                summary[i].color=RGB(s.ReadOnly?0xff9485:Mist);
                totals[i].text="通关 "+s.Data.Wins+" 次     ·     传承 "+Enumerable.Range(0,Progress.Gifts.Length).Count(s.Data.Unlocked)+" / "+Progress.Gifts.Length;
            }
            resume.Widget.interactable=SessionBridge.Allowed(slot,StartMode.Continue);
            start.Widget.interactable=SessionBridge.Allowed(slot,StartMode.Select);
            status.text=slot.ReadOnly?"当前档案只读，请选择可用档案":slot.Notice;
            foreach(var c in home) Paint(c);
        }

        void Choose(int n)
        {
            if(slots[n].ReadOnly) return;
            index=n;
            SessionBridge.SelectSlot(n);
            sounds.Volume(data.Volume,data.Muted);
            Refresh();
        }

        void Launch(StartMode mode)
        {
            if(!SessionBridge.Allowed(slot,mode)) return;
            SessionBridge.Launch(mode,index);
        }

        void Quit()
        {
            prefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }

        RectTransform Popup(string title,List<Choice> list)
        {
            menu.gameObject.SetActive(false);
            page=list;
            var shade=ImageAt(ui.Root,"Backdrop",0,0,0,0,Ink);
            Fill(shade.rectTransform);
            shade.color=RGB(Ink,.8f);
            var body=ImageAt(shade.transform,"Panel",0,0,1120,700,0xffffff,ui.Copper);
            Label(body.transform,title,0,296,920,36,Gold);
            return body.rectTransform;
        }

        void Close()
        {
            bool wasSettings=page==options;
            if(wasSettings) prefs.Save();
            var modal=wasSettings?panel:manual;
            modal.parent.gameObject.SetActive(false);
            Destroy(modal.parent.gameObject);
            page.Clear();
            page=home;
            menu.gameObject.SetActive(true);
            Refresh();
            Focus(wasSettings?settings:home[3],false);
        }

        void OpenManual()
        {
            manual=Popup("提 灯 人 手 册",guide);
            string[] lines={
                "大烬灯碎裂，六缕不肯沉睡的执念走进梦茧。",
                "移动  "+string.Join(" ",Enumerable.Range(0,4).Select(prefs.Name))+"      射击  "+string.Join(" ",Enumerable.Range(4,4).Select(prefs.Name)),
                "震爆  "+prefs.Name(8)+"      法器  "+prefs.Name(9)+"      地图与背包  "+prefs.Name(10),
                "金门祭坛选遗物，绿门商店用金币购买补给。",
                "试炼后进入暗室可挑战金色回廊。击败守卫，踏入光环选路。",
                "选人时按 Esc 回到标题。暂停或结算后按 Backspace 返回。",
                "战斗中离开会保留上一个安全点。"
            };
            for(int i=0;i<lines.Length;i++) Label(manual,lines[i],0,205-64*i,1030,24,i==1||i==2?Mint:Mist);
            Focus(ButtonAt(guide,manual,"返回",0,-273,300,58,Close),false);
        }

        void SaveAudio()
        {
            sounds.Volume(data.Volume,data.Muted);
            sounds.Play(Cue.Menu);
            if(!slot.Save()) hint.text=slot.Notice;
        }

        void Switch(string title,int y,bool value,Action<bool> changed,bool enabled=true)
        {
            var c=Control<Toggle>(options,panel,title,-268,y,446,55);
            var toggle=(Toggle)c.Widget;
            toggle.interactable=enabled;
            toggle.SetIsOnWithoutNotify(value);
            void UpdateText(bool on)
            {
                c.Caption.text=title+"    "+(title=="显示模式"?(on?"无边框全屏":"窗口 960×600"):(on?"开启":"关闭"));
                c.Active=on;
                Paint(c);
            }
            UpdateText(value);
            toggle.onValueChanged.AddListener(on=>{UpdateText(on);changed(on);sounds.Play(Cue.Menu);});
        }

        void Volume(string title,int y,int value,Action<int> changed,bool enabled=true)
        {
            var c=Control<Slider>(options,panel,title,-268,y,446,64);
            var bar=(Slider)c.Widget;
            bar.interactable=enabled;
            c.Caption.rectTransform.anchoredPosition=new Vector2(-125,0);
            ImageAt(bar.transform,"Track",62,0,212,6,Blue);
            var track=Rect(bar.transform,"Range",62,0,212,30);
            var knob=ImageAt(track,"Handle",0,0,16,26,Gold);
            knob.rectTransform.anchorMin=Vector2.zero;
            knob.rectTransform.anchorMax=Vector2.up;
            knob.rectTransform.sizeDelta=new Vector2(14,0);
            bar.handleRect=knob.rectTransform;
            bar.maxValue=10;
            bar.wholeNumbers=true;
            bar.SetValueWithoutNotify(value);
            var amount=Label(bar.transform,value.ToString(),191,0,50,20,Mint);
            bar.onValueChanged.AddListener(v=>{amount.text=v.ToString();changed((int)v);});
            Paint(c);
        }

        void OpenOptions()
        {
            panel=Popup("操 作 与 视 听",options);
            hint=Label(panel,"",-268,-218,480,19,Gold);
            Switch("显示模式",216,DisplaySettings.Fullscreen,DisplaySettings.Set);
            Volume("音效",141,data.Volume,n=>{data.Volume=n;SaveAudio();},!slot.ReadOnly);
            Switch("静音",66,data.Muted,v=>{data.Muted=v;SaveAudio();},!slot.ReadOnly);
            Volume("音乐",-9,prefs.Music,n=>{prefs.Music=n;prefs.Save();});
            Switch("屏幕震动",-84,prefs.Shake,v=>{prefs.Shake=v;prefs.Save();});
            Switch("低闪烁",-159,prefs.Calm,v=>{prefs.Calm=v;prefs.Save();});
            for(int i=0;i<bindings.Length;i++)
            {
                int n=i;
                bindings[i]=ButtonAt(options,panel,"",272,234-i*44,446,42,()=>{
                    prefs.Row=n;
                    prefs.Waiting=true;
                    listenFrame=Time.frameCount;
                    ShowKeys();
                });
            }
            ButtonAt(options,panel,"恢复默认按键",272,-275,446,55,()=>{
                prefs.ResetKeys();
                prefs.Save();
                ShowKeys();
            });
            ButtonAt(options,panel,"完成并返回",-268,-275,446,55,Close);
            ShowKeys();
            Focus(options[0],false);
        }

        void ShowKeys()
        {
            hint.text=prefs.Waiting?(prefs.Tip==""?"请按新键，Esc 取消":prefs.Tip):
                slot.ReadOnly?"只读档案，音效与静音已锁定":"左右调整音量，Esc 返回";
            for(int i=0;i<bindings.Length;i++)
            {
                bindings[i].Caption.text=Actions[i]+"      "+(prefs.Waiting && prefs.Row==i?"请按新键…":prefs.Name(i));
                Paint(bindings[i]);
            }
        }

        static bool Down(KeyCode a,KeyCode b) => Input.GetKeyDown(a)||Input.GetKeyDown(b);

        void Update()
        {
            sounds.Mix(null,prefs.Music,data.Muted,Time.unscaledDeltaTime);
            float t=prefs.Calm?0:Time.unscaledTime;
            lamp.localRotation=Quaternion.Euler(0,0,5*Mathf.Sin(1.1f*t));
            lamp.anchoredPosition=new Vector2(65+5*Mathf.Sin(t),67+5*Mathf.Cos(1.4f*t));
            for(int i=0;i<sparks.Length;i++)
            {
                float k=Mathf.Repeat(i*79+t*(11+i%11),650);
                sparks[i].anchoredPosition=new Vector2(i*353%1170-585+11*Mathf.Sin(i+t),k-325);
                sparks[i].localScale=Vector3.one*Mathf.Sin(k*Mathf.PI/650);
            }
            if(focus!=null) focus.Spark.localRotation=Quaternion.Euler(0,0,45+14*Mathf.Sin(5*t));
            if(LoadingOverlay.Busy) return;
            if(prefs.Waiting)
            {
                if(Time.frameCount==listenFrame || !Input.anyKeyDown) return;
                if(Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(0))
                {
                    prefs.Waiting=false;
                    prefs.Tip="";
                }
                else if(prefs.CaptureKey()) prefs.Save();
                ShowKeys();
                return;
            }
            if(Input.GetKeyDown(KeyCode.Escape) || page==options && Input.GetKeyDown(KeyCode.K) ||
                page==guide && Input.GetKeyDown(KeyCode.F1))
            {
                if(page!=home) {sounds.Play(Cue.Menu);Close();}
                else Focus(home[4]);
                return;
            }
            if(page==home && Input.GetKeyDown(KeyCode.K)) {OpenOptions();return;}
            if(page==home && Input.GetKeyDown(KeyCode.F1)) {OpenManual();return;}
            if(Input.GetKeyDown(KeyCode.F11))
            {
                if(page==options) ((Toggle)options[0].Widget).isOn=!DisplaySettings.Fullscreen;
                else DisplaySettings.Toggle();
                return;
            }
            float wheel=Input.mouseScrollDelta.y;
            int delta=Down(KeyCode.DownArrow,KeyCode.S)?1:Down(KeyCode.UpArrow,KeyCode.W)?-1:0;
            int shift=Down(KeyCode.RightArrow,KeyCode.D)?1:Down(KeyCode.LeftArrow,KeyCode.A)?-1:0;
            if(wheel!=0)
            {
                if(focus.Widget is Slider) shift=Math.Sign(wheel);
                else delta=-Math.Sign(wheel);
            }
            if(delta!=0)
            {
                int i=page.IndexOf(focus);
                do i=(i+page.Count+delta)%page.Count; while(!page[i].Widget.interactable);
                Focus(page[i]);
            }
            if(focus.Widget is Slider slider)
            {
                if(shift!=0) slider.value+=shift;
                else if(Down(KeyCode.Return,KeyCode.Space) || Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    int i=page.IndexOf(focus);
                    do i=(i+1)%page.Count; while(!page[i].Widget.interactable);
                    Focus(page[i]);
                }
            }
            else if(Down(KeyCode.Return,KeyCode.Space) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                if(focus.Widget is Toggle toggle) toggle.isOn=!toggle.isOn;
                else if(focus.Widget is Button button && button.interactable) button.onClick.Invoke();
            }
        }

        void OnDestroy()
        {
            sounds?.Dispose();
            ui?.Dispose();
        }
    }
}
