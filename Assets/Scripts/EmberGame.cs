using System;
using System.Linq;
using UnityEngine;

namespace DesktopRogue
{
    internal sealed class Preferences
    {
        static readonly KeyCode[] Defaults={KeyCode.W,KeyCode.S,KeyCode.A,KeyCode.D,
            KeyCode.UpArrow,KeyCode.DownArrow,KeyCode.LeftArrow,KeyCode.RightArrow,
            KeyCode.Space,KeyCode.Q,KeyCode.Tab};
        static readonly KeyCode[] Allowed=Enumerable.Range((int)KeyCode.A,26).Select(i=>(KeyCode)i)
            .Concat(Defaults).Concat(new[]{KeyCode.LeftShift,KeyCode.RightShift,KeyCode.LeftControl,KeyCode.RightControl})
            .Distinct().Where(k=>k!=KeyCode.M && k!=KeyCode.I && k!=KeyCode.R && k!=KeyCode.K).ToArray();
        public readonly KeyCode[] Keys=(KeyCode[])Defaults.Clone();
        public int Row=-1, Music=5;
        public bool Waiting, Calm, Shake=true, Help;
        public int BagPage;
        public string Tip="";
        public bool Open => Row>=0;
        const string Prefix="Ember.Controls.";
        public string Name(int i) => Keys[i] switch
        {
            KeyCode.UpArrow=>"↑",KeyCode.DownArrow=>"↓",KeyCode.LeftArrow=>"←",KeyCode.RightArrow=>"→",
            KeyCode.Space=>"空格",KeyCode.LeftControl=>"左Ctrl",KeyCode.RightControl=>"右Ctrl",
            KeyCode.LeftShift=>"左Shift",KeyCode.RightShift=>"右Shift",_=>Keys[i].ToString()
        };
        public void Load()
        {
            Music=Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"Music",5),0,10);
            Shake=PlayerPrefs.GetInt(Prefix+"Shake",1)!=0;
            Calm=PlayerPrefs.GetInt(Prefix+"Calm",0)!=0;
            for(int i=0;i<Keys.Length;i++) Keys[i]=(KeyCode)PlayerPrefs.GetInt(Prefix+i,(int)Defaults[i]);
            if(Keys.Distinct().Count()!=Keys.Length || !Keys.All(k=>Allowed.Contains(k))) Defaults.CopyTo(Keys,0);
        }
        public bool Bind(KeyCode key)
        {
            if(Row<0 || Row>=Keys.Length || !Allowed.Contains(key) || (key!=Keys[Row] && Keys.Contains(key))) return false;
            Keys[Row]=key;
            return true;
        }
        public void ResetKeys() => Defaults.CopyTo(Keys,0);

        public bool CaptureKey()
        {
            var key=Allowed.FirstOrDefault(k=>Input.GetKeyDown(k));
            Waiting=!Bind(key);
            Tip=Waiting?"按键已占用或保留，请换一个键":"";
            return !Waiting;
        }

        public void Save()
        {
            for(int i=0;i<Keys.Length;i++) PlayerPrefs.SetInt(Prefix+i,(int)Keys[i]);
            PlayerPrefs.SetInt(Prefix+"Music",Music);
            PlayerPrefs.SetInt(Prefix+"Shake",Shake?1:0);
            PlayerPrefs.SetInt(Prefix+"Calm",Calm?1:0);
            PlayerPrefs.Save();
        }

        public void Update()
        {
            if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.K))
            {
                if(!Waiting)
                {
                    Save();
                    Row=-1;
                }
                Waiting=false;
                Tip="";
                return;
            }
            if(Waiting)
            {
                if(!Input.anyKeyDown) return;
                CaptureKey();
                return;
            }
            if(Input.GetKeyDown(KeyCode.UpArrow)) Row=(Row+14)%15;
            if(Input.GetKeyDown(KeyCode.DownArrow)) Row=(Row+1)%15;
            int delta=Input.GetKeyDown(KeyCode.RightArrow)?1:Input.GetKeyDown(KeyCode.LeftArrow)?-1:0;
            bool accept=Input.GetKeyDown(KeyCode.Return);
            if(Row<11) Waiting=accept;
            else if(Row==11) Music=Mathf.Clamp(Music+delta,0,10);
            else if(Row==12 && (accept || delta!=0)) Shake=!Shake;
            else if(Row==13 && (accept || delta!=0)) Calm=!Calm;
            else if(Row==14 && accept) ResetKeys();
        }
    }

    [DisallowMultipleComponent]
    public sealed class EmberGame : MonoBehaviour
    {
        [SerializeField] Camera sceneCamera;
        [SerializeField] Font chineseFont = null;
        [SerializeField] bool useFixedSeed = false;
        [SerializeField] int initialSeed = 23;
        [SerializeField, Range(0, 1)] float shakeStrength = 1;

        const int Ppu = 100;
        readonly PixelScene view = new PixelScene(PixelScene.PrintScale);
        Game game;
        readonly Preferences prefs=new Preferences();
        SaveStore[] slots;
        int activeSlot, cursor=-1;
        SaveStore saves => slots[activeSlot];
        Progress profile => saves.Data;
        SoundBank sounds;
        bool journal;
        string confirm="", reward="";
        float confirmUntil;
        string saveHint="";
        Texture2D texture;
        Sprite screenSprite;
        SpriteRenderer surface;
        GameLabels labels;
        double accumulated;
        float chapterUntil;
        bool chapterVisible => game.State==Phase.Playing && chapterUntil>Time.unscaledTime;
        bool bomb, activate;
        V pendingFire;

        void Awake()
        {
            GameContent.Load();
            prefs.Load();
            DisplaySettings.Apply();
            if (!sceneCamera) sceneCamera = Camera.main;
            if (!sceneCamera) throw new InvalidOperationException("Assign the scene camera to EmberGame.");
            sceneCamera.orthographic = true;
            texture = new Texture2D(view.RasterWidth, view.RasterHeight, TextureFormat.RGBA32, false)
            {
                name = "Ember Hollow • Frame",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            screenSprite = Sprite.Create(texture, new Rect(0,0,texture.width,texture.height),
                new Vector2(.5f,.5f), Ppu*view.Scale, 0, SpriteMeshType.FullRect);
            surface = gameObject.AddComponent<SpriteRenderer>();
            surface.sprite = screenSprite;
            labels=new GameLabels(DisplaySettings.Font ? DisplaySettings.Font : chineseFont);
            slots=SessionBridge.OpenSlots();
            activeSlot=SessionBridge.ActiveSlot;
            sounds=new SoundBank(gameObject);
            sounds.Volume(profile.Volume,profile.Muted);
            if(SessionBridge.Consume()==StartMode.Continue && SessionBridge.Allowed(saves,StartMode.Continue))
                Restore();
            else StartRun(useFixedSeed ? initialSeed : Environment.TickCount,Hero.Lantern,true);
        }

        void Restore()
        {
            game=Game.Restore(profile.Run);
            sounds.Play(Cue.Door);
            saveHint="已恢复安全点，按 Esc 继续";
            confirm="";
            ClearInput();
            Present();
        }

        void StartRun(int seed, Hero hero, bool select = false)
        {
            chapterUntil=0;
            sounds.Stop();
            confirm=reward=saveHint="";
            journal=false;
            game=select ? new Game(seed,hero) : profile.Begin(seed,hero);
            if (select) game.State = Phase.Select;
            else saves.Save();
            sounds.Play(Cue.Menu);
            ClearInput();
            Present();
        }

        void ClearInput()
        {
            accumulated = 0;
            game?.ClearTrigger();
            pendingFire=default;
            bomb = activate = false;
        }

        static int Axis(KeyCode positive, KeyCode negative)
        {
            return (Input.GetKey(positive) ? 1 : 0) - (Input.GetKey(negative) ? 1 : 0);
        }

        void SaveSafe()
        {
            if(game==null || !profile.HasRun ||
                (game.State!=Phase.Playing && game.State!=Phase.Paused && game.State!=Phase.Atlas)) return;
            if(game.Here.Clear) profile.Capture(game);
            if(saves.Save()) saveHint=game.Here.Clear ? "已保存当前房间" : "战斗中，续局将返回上个安全点";
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused || game == null || game.State != Phase.Playing) return;
            game.Pause();
            SaveSafe();
            ClearInput();
            Present();
        }

        void OnApplicationQuit() => SaveSafe();

        bool Confirm(string action)
        {
            if (!profile.HasRun || confirm==action)
            {
                confirm="";
                return true;
            }
            confirm=action;
            confirmUntil=Time.unscaledTime+3;
            sounds.Play(Cue.Menu);
            return false;
        }

        void Controls()
        {
            int delta=(Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus) ? 1 : 0)
                -(Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus) ? 1 : 0);
            if (Input.GetKeyDown(KeyCode.M))
            {
                profile.Muted=!profile.Muted;
                if(!profile.Muted && profile.Volume==0) profile.Volume=7;
            }
            else if (delta!=0)
            {
                profile.Muted=false;
                profile.Volume=Mathf.Clamp(profile.Volume+delta,0,10);
            }
            else return;
            sounds.Volume(profile.Volume,profile.Muted);
            sounds.Play(Cue.Menu);
            saves.Save();
            if(game.State==Phase.Playing)
            {
                game.Intro=false;
                game.Notify("音效  "+profile.SoundLabel);
            }
        }

        static bool Accept() => Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)
            || Input.GetKeyDown(KeyCode.Space);

        void ChooseSlot()
        {
            if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.F))
            {
                cursor=-1;
                sounds.Play(Cue.Menu);
                Present();
                return;
            }
            int delta=Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W)?-1:
                Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S)?1:0;
            if(delta!=0)
            {
                cursor=(cursor+slots.Length+delta)%slots.Length;
                sounds.Play(Cue.Menu);
                Present();
            }
            if(!Accept() || slots[cursor].ReadOnly) return;
            activeSlot=cursor;
            cursor=-1;
            SessionBridge.SelectSlot(activeSlot);
            sounds.Volume(profile.Volume,profile.Muted);
            StartRun(game.Seed,game.Character,true);
        }

        void SelectHero()
        {
            int delta = Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A) ? -1 :
                Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D) ? 1 : 0;
            if (Input.GetKeyDown(KeyCode.U) || journal && (Input.GetKeyDown(KeyCode.Escape) || Accept()))
            {
                journal=!journal;
                confirm="";
                sounds.Play(Cue.Menu);
                Present();
                return;
            }
            if (Input.GetKeyDown(KeyCode.B) || journal && delta!=0)
            {
                confirm="";
                profile.Cycle(delta<0 ? -1 : 1);
                sounds.Play(Cue.Menu);
                saves.Save();
                if(profile.Gift<0 && !Enumerable.Range(0,Progress.Gifts.Length).Any(profile.Unlocked)) journal=true;
                Present();
                return;
            }
            if(journal) return;
            if(Input.GetKeyDown(KeyCode.F))
            {
                cursor=activeSlot;
                confirm="";
                sounds.Play(Cue.Menu);
                Present();
                return;
            }
            if(saves.ReadOnly) return;
            if (profile.HasRun && Input.GetKeyDown(KeyCode.L))
            {
                Restore();
                return;
            }
            int n = Catalog.Heroes.Length;
            if (delta != 0)
                StartRun(game.Seed,(Hero)(((int)game.Character+n+delta)%n),true);
            for (int i=0; i<n; i++)
                if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))
                    StartRun(game.Seed,(Hero)i,true);
            if (Accept() && Confirm("出发"))
            {
                StartRun(game.Seed,game.Character);
                chapterUntil=Time.unscaledTime+.6f;
            }
        }

        void Update()
        {
            if(LoadingOverlay.Busy) return;
            if(chapterVisible)
            {
                if(!Input.anyKeyDown) return;
                chapterUntil=0;
                if(!Input.GetKeyDown(KeyCode.R) && !Input.GetKeyDown(KeyCode.F2) &&
                    !Input.GetKeyDown(KeyCode.F11)) return;
            }
            if(Input.GetKeyDown(KeyCode.F11)) { DisplaySettings.Toggle(); return; }
            if(prefs.Help)
            {
                if(Input.GetKeyDown(KeyCode.F1) || Input.GetKeyDown(KeyCode.Escape))
                {
                    prefs.Help=false;
                    sounds.Play(Cue.Menu);
                    Present();
                }
                return;
            }
            if(cursor>=0) { ChooseSlot(); return; }
            if(prefs.Open) { prefs.Update(); if(!prefs.Open) sounds.Play(Cue.Menu); Present(); return; }
            if(game.StudyRow>=0)
            {
                if(Input.GetKeyDown(KeyCode.F3) || Input.GetKeyDown(KeyCode.Escape)) game.StudyRow=-1;
                else if(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) game.StudyRow=0;
                else if(Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) game.StudyRow=1;
                else if((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && game.Learn(game.StudyRow==1))
                {
                    SaveSafe();
                    sounds.Play(Cue.Unlock);
                    Present();
                    return;
                }
                else return;
                sounds.Play(Cue.Menu);
                Present();
                return;
            }
            if(Input.GetKeyDown(KeyCode.F3) && !journal && game.Book<0)
            {
                confirm="";
                game.StudyRow=0;
                ClearInput();
                sounds.Play(Cue.Menu);
                Present();
                return;
            }
            if(Input.GetKeyDown(KeyCode.F1) && !journal && game.Book<0)
            {
                if(game.State==Phase.Playing) { game.Pause(); SaveSafe(); }
                confirm="";
                prefs.Help=true;
                sounds.Play(Cue.Menu);
                ClearInput();
                Present();
                return;
            }
            if(Input.GetKeyDown(KeyCode.K) && !journal && game.Book<0 &&
                (game.State==Phase.Select || game.State==Phase.Paused || game.State==Phase.Playing))
            {
                if(game.State==Phase.Playing) { game.Pause(); SaveSafe(); }
                confirm="";
                prefs.Row=0;
                sounds.Play(Cue.Menu);
                ClearInput();
                Present();
                return;
            }
            Controls();
            if(Time.unscaledTime>confirmUntil) confirm="";
            if(confirm!="" && Input.GetKeyDown(KeyCode.Escape)) { confirm=""; return; }
            if(Input.GetKeyDown(KeyCode.I) || (game.Book>=0 && Input.GetKeyDown(KeyCode.Escape)))
            {
                confirm="";
                if(game.Book>=0) game.Book=-1;
                else
                {
                    if(game.State==Phase.Playing) { game.Pause(); SaveSafe(); }
                    game.Book=0;
                }
                ClearInput();
                sounds.Play(Cue.Menu);
                Present();
                return;
            }
            if(game.Book>=0)
            {
                int turn=Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D)?1:
                    Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A)?-1:0;
                if(turn!=0)
                {
                    game.Book=(game.Book+turn+Game.BookPages)%Game.BookPages;
                    sounds.Play(Cue.Menu);
                    Present();
                }
                return;
            }
            bool back=game.State==Phase.Select ? !journal && Input.GetKeyDown(KeyCode.Escape) :
                (game.State==Phase.Paused || game.State==Phase.Lost || game.State==Phase.Won) &&
                Input.GetKeyDown(KeyCode.Backspace);
            if(back)
            {
                SaveSafe();
                ClearInput();
                LoadingOverlay.Travel("Title");
                return;
            }
            if (game.State == Phase.Select) { SelectHero(); return; }
            if (Input.GetKeyDown(KeyCode.C) && (game.State==Phase.Paused ||
                game.State==Phase.Lost || game.State==Phase.Won))
            {
                SaveSafe();
                StartRun(useFixedSeed ? initialSeed : Environment.TickCount,game.Character,true);
                return;
            }
            if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.F2))
            {
                bool replay=Input.GetKeyDown(KeyCode.F2);
                if(Confirm(replay ? "F2" : "R"))
                    StartRun(replay ? game.Seed : Environment.TickCount,game.Character);
                else if(game.State==Phase.Playing || game.State==Phase.Atlas)
                {
                    game.State=Phase.Paused;
                    SaveSafe();
                    ClearInput();
                    Present();
                }
                return;
            }
            if(game.State==Phase.Atlas)
            {
                int turn=Input.GetKeyDown(KeyCode.PageDown) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow) ? 1 :
                    Input.GetKeyDown(KeyCode.PageUp) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : 0;
                if(turn!=0)
                {
                    int pages=game.BagPages;
                    prefs.BagPage=(prefs.BagPage+pages+turn)%pages;
                    sounds.Play(Cue.Menu);
                    Present();
                    return;
                }
            }
            if (Input.GetKeyDown(prefs.Keys[10]) && (game.State == Phase.Playing || game.State == Phase.Atlas))
            {
                prefs.BagPage=0;
                game.State = game.State == Phase.Playing ? Phase.Atlas : Phase.Playing;
                ClearInput();
                Present();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                game.Pause();
                if(game.State==Phase.Paused) SaveSafe();
                ClearInput();
                Present();
                return;
            }
            if (game.State != Phase.Playing) return;
            bomb |= Input.GetKeyDown(prefs.Keys[8]);
            activate |= Input.GetKeyDown(prefs.Keys[9]);
            // A complete tap can fit between two simulation ticks on high refresh displays.
            var held = new V(Axis(prefs.Keys[7],prefs.Keys[6]), Axis(prefs.Keys[5],prefs.Keys[4]));
            if(held.Squared>0) pendingFire=held;
            accumulated += Math.Min(.1, Time.unscaledDeltaTime);
            if (accumulated < Game.Step) return;
            var move = new V(Axis(prefs.Keys[3],prefs.Keys[2]), Axis(prefs.Keys[1],prefs.Keys[0]));
            var fire=pendingFire;
            pendingFire=default;
            while (accumulated >= Game.Step)
            {
                int floor=game.Floor, rank=game.Rank;
                game.Tick(move,fire,bomb,activate);
                fire=held;
                Cue cues=game.Events;
                if(profile.Observe(game,out string unlocked))
                {
                    saves.Save();
                    if(unlocked!=null)
                    {
                        reward="已解锁开局遗物  ·  "+unlocked;
                        game.Notify(reward);
                        cues|=Cue.Unlock;
                    }
                }
                if(game.Rank>rank && game.State==Phase.Playing)
                {
                    game.Notify("灯火成长  ·  清房后按 F3 分配点数",2.6f);
                    cues|=Cue.Unlock;
                }
                sounds.Play(cues);
                accumulated -= Game.Step;
                bomb = activate = false;
                if(game.Floor!=floor)
                {
                    chapterUntil=Time.unscaledTime+.6f;
                    ClearInput();
                    break;
                }
                if(game.State!=Phase.Playing) { ClearInput(); break; }
            }
            Present();
        }

        void LateUpdate()
        {
            sounds.Mix(game,prefs.Music,profile.Muted,Time.unscaledDeltaTime);
            float aspect = Mathf.Max(.01f,sceneCamera.aspect);
            sceneCamera.orthographicSize = Mathf.Max(PixelScene.Height, PixelScene.Width/aspect)/(2*Ppu);
        }

        void Present()
        {
            view.Calm=prefs.Calm;
            view.Draw(game,journal,cursor,prefs.BagPage);
            if(prefs.Open) view.Options(prefs.Row);
            if(prefs.Help) view.Help();
            texture.SetPixelData(view.Frame,0);
            texture.Apply(false,false);
            float shake = !prefs.Shake?0:game.Shake * 19 * Mathf.Sin(game.Time*75) * shakeStrength;
            surface.transform.localPosition = new Vector3(Mathf.Round(shake)/Ppu,0,0);
        }

        void OnGUI()
        {
            if(Event.current.type != EventType.Repaint || game==null || LoadingOverlay.Busy) return;
            if(chapterVisible) labels.Chapter(game);
            else labels.Draw(game,slots,activeSlot,cursor,journal,confirm,saveHint,reward,prefs);
        }

        void OnDestroy()
        {
            SaveSafe();
            sounds?.Dispose();
            if (screenSprite) Destroy(screenSprite);
            if (texture) Destroy(texture);
        }
    }
}
