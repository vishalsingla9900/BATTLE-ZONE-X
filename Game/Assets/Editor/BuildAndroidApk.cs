using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BattleZone.Editor
{
    public static class BuildAndroidApk
    {
        private const string ScenePath = "Assets/Scenes/BattleZoneMain.unity";

        [MenuItem("BATTLE-ZONE-X/Build Android APK")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "BattleZoneMain";
            var root = new GameObject("BATTLE-ZONE-X Runtime Bootstrap");
            EditorSceneManager.SaveScene(scene, ScenePath);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            PlayerSettings.productName = "BATTLE-ZONE-X";
            PlayerSettings.companyName = "BZX Studio";
            PlayerSettings.applicationIdentifier = "com.bzx.battlezonex";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            var outputDirectory = Path.GetFullPath("Builds/Android");
            Directory.CreateDirectory(outputDirectory);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = Path.Combine(outputDirectory, "BATTLE-ZONE-X.apk"),
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new System.Exception("Android APK build failed: " + report.summary.result);
            Debug.Log("BATTLE-ZONE-X APK created: " + options.locationPathName);
        }
    }
}
