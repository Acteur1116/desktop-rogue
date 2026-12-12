using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;

namespace DesktopRogue
{
    public static class ProjectTools
    {
        const string MainScene = "Assets/Scenes/Main.unity";
        const string Output = "Builds/Windows/EmberHollow.exe";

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
            if (EditorBuildSettings.scenes.FirstOrDefault(s => s.enabled)?.path != MainScene)
                throw new InvalidOperationException("Main.unity must be the first enabled scene.");
            var preview = SceneManager.GetSceneByPath(MainScene);
            bool opened = !preview.isLoaded;
            if (opened) preview = EditorSceneManager.OpenScene(MainScene, OpenSceneMode.Additive);
            try
            {
                var roots = preview.GetRootGameObjects();
                var controllers = roots.SelectMany(r => r.GetComponentsInChildren<EmberGame>()).ToArray();
                if (controllers.Length != 1)
                    throw new InvalidOperationException("Main.unity needs one EmberGame. Check the scene script and EmberGame.cs.meta GUID.");
                var game = controllers[0];
                var camera = new SerializedObject(game).FindProperty("sceneCamera").objectReferenceValue as Camera;
                if (!game.enabled || !camera || !camera.enabled || !camera.orthographic ||
                    !camera.GetComponent<AudioListener>() || !camera.GetComponent<AudioListener>().enabled)
                    throw new InvalidOperationException("Missing controller, orthographic camera or audio listener.");
            }
            finally
            {
                if (opened) EditorSceneManager.CloseScene(preview, true);
            }
            GameContent.Load();
            AssetDatabase.SaveAssetIfDirty(AssetDatabase.LoadAssetAtPath<GameContent>(ContentEditor.Path));
            Checks.Run();
            Debug.Log("PASS: Main scene, 9000 maps, 16 routes, combat, items, transitions, saves, unlocks, audio, content, 1225 relic pairs, 15 charms, status effects, trials, keeper phases, pools, 3 slots, v1-v4 migration, vault, input, music, endurance, v0.1 saves and pixel rendering.");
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

        [MenuItem("Ember Hollow/Build Windows x64")]
        public static void BuildWindows()
        {
            Validate();
            Simulate();
            Matrix();
            Directory.CreateDirectory(Path.GetDirectoryName(Output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { MainScene },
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
