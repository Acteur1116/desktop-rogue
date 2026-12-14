using UnityEngine;

namespace DesktopRogue
{
    internal static class DisplaySettings
    {
        const string Key="Ember.Controls.Fullscreen";
        public static bool Fullscreen => PlayerPrefs.GetInt(Key,0)!=0;
        static Font font;
        public static Font Font
        {
            get
            {
                if(font) return font;
                var installed=UnityEngine.Font.GetOSInstalledFontNames();
                foreach(string name in new[]{"Microsoft YaHei UI","Microsoft YaHei","Noto Sans CJK SC","PingFang SC"})
                    if(System.Array.IndexOf(installed,name)>=0)
                    {
                        font=UnityEngine.Font.CreateDynamicFontFromOSFont(name,32);
                        if(font) return font;
                    }
                font=Resources.Load<Font>("EmberLanternSC");
                if(!font) font=UnityEngine.Font.CreateDynamicFontFromOSFont(new[]{"SimHei","Arial"},24);
                return font;
            }
        }

        public static void Toggle() => Set(!Fullscreen);
        public static void Set(bool full)
        {
            PlayerPrefs.SetInt(Key,full?1:0);
            PlayerPrefs.Save();
            Apply();
        }
        public static void Apply()
        {
            if(Application.isEditor) return;
            if(Fullscreen)
            {
                if(Screen.fullScreenMode!=FullScreenMode.FullScreenWindow)
                    Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);
            }
            else if(Screen.fullScreen || Screen.width!=960 || Screen.height!=600)
                Screen.SetResolution(960,600,FullScreenMode.Windowed);
        }
    }
}
