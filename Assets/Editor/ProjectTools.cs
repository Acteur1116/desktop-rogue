using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;

namespace DesktopRogue
{
    public static class ProjectTools
    {
        const string TitleScene = "Assets/Scenes/Title.unity";
        const string MainScene = "Assets/Scenes/Main.unity";
        const string Output = "Builds/Windows/EmberHollow.exe";

        [MenuItem("Ember Hollow/Open Title Scene")]
        public static void OpenTitle()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(TitleScene);
        }

        static void CheckScene(string path)
        {
            var scene=SceneManager.GetSceneByPath(path);
            bool opened=!scene.isLoaded;
            if(opened) scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try
            {
                var roots=scene.GetRootGameObjects();
                T[] All<T>() where T:Component => roots.SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
                var cam=All<Camera>().Single();
                if(!cam.isActiveAndEnabled || !cam.orthographic || !cam.CompareTag("MainCamera") ||
                    !All<AudioListener>().Single().isActiveAndEnabled || !cam.GetComponent<AudioListener>())
                    throw new InvalidOperationException("Invalid camera or listener in "+path);
                if(path==TitleScene)
                {
                    var events=All<EventSystem>().Single();
                    if(!All<TitleMenu>().Single().isActiveAndEnabled || !events.isActiveAndEnabled ||
                        events.sendNavigationEvents || !events.GetComponent<StandaloneInputModule>().isActiveAndEnabled ||
                        All<EmberGame>().Length!=0)
                        throw new InvalidOperationException("Invalid Title controller or event system");
                }
                else
                {
                    var game=All<EmberGame>().Single();
                    if(!game.isActiveAndEnabled || All<TitleMenu>().Length!=0 ||
                        new SerializedObject(game).FindProperty("sceneCamera").objectReferenceValue!=cam)
                        throw new InvalidOperationException("Invalid Main controller or camera");
                }
            }
            finally { if(opened) EditorSceneManager.CloseScene(scene,true); }
        }

        [MenuItem("Ember Hollow/Open Main Scene")]
        public static void OpenMain()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(MainScene);
        }

        [MenuItem("Ember Hollow/Run Checks")]
        public static void Validate()
        {
            if (Application.unityVersion != "2022.3.62f3")
                throw new InvalidOperationException("Expected Unity 2022.3.62f3. Found " + Application.unityVersion);
            if(!EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).SequenceEqual(new[]{TitleScene,MainScene}))
                throw new InvalidOperationException("Enable Title.unity then Main.unity in Build Settings.");
            CheckScene(TitleScene);
            CheckScene(MainScene);
            var font=Resources.Load<Font>("EmberLanternSC");
            if(!font || !"烬灯秘窟继续冒险操作与视听↑↓←→".All(font.HasCharacter))
                throw new InvalidOperationException("Missing title glyphs in EmberLanternSC");
            GameContent.Load();
            AssetDatabase.SaveAssetIfDirty(AssetDatabase.LoadAssetAtPath<GameContent>(ContentEditor.Path));
            ArtChecks.Run();
            Checks.Run();
            Debug.Log("PASS: Title and Main scenes, 9000 maps, 16 routes, combat, items, transitions, saves, unlocks, audio, content, 6 signatures, mastery saves, 1225 relic pairs, 15 charms, status effects, trials, keeper phases, pools, 3 slots, v1-v11 migration, vault, input, music, endurance, v0.1 saves and pixel rendering.");
        }

        [MenuItem("Ember Hollow/Simulate 18 Runs")]
        public static void Simulate()
        {
            GameContent.Load();
            var report=Endurance.Run();
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/playthrough.csv",report);
            Debug.Log(report);
        }

        [MenuItem("Ember Hollow/Simulate All Hero Routes")]
        public static void Matrix()
        {
            GameContent.Load();
            Directory.CreateDirectory("Logs");
            var results=Endurance.Matrix();
            File.WriteAllText("Logs/hero-routes.csv",results);
            Debug.Log("Full simulation: Logs/hero-routes.csv");
        }

        [MenuItem("Ember Hollow/Simulate 96 Holdout Runs")]
        public static void Holdout()
        {
            GameContent.Load();
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/holdout.csv",Endurance.Matrix(8400));
            Debug.Log("Holdout simulation: Logs/holdout.csv");
        }

        [MenuItem("Ember Hollow/Build Windows x64")]
        public static void BuildWindows()
        {
            Validate();
            Simulate();
            Matrix();
            Directory.CreateDirectory(Path.GetDirectoryName(Output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { TitleScene, MainScene },
                locationPathName = Output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Windows build: " + report.summary.result);
            File.Copy("docs/Font-OFL.txt","Builds/Windows/Font-OFL.txt",true);
            File.Copy("docs/quickstart.txt","Builds/Windows/Quickstart.txt",true);
            Debug.Log("Built " + Output);
        }
    }
}
