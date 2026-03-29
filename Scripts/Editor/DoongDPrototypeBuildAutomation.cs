#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace DoongD.EditorTools
{
    public static class DoongDPrototypeBuildAutomation
    {
        [MenuItem("DoongD/Build/Build Prototype Demo")]
        public static void BuildPrototypeDemo()
        {
            var outputDir = "Builds/DoongDPrototype";
            Directory.CreateDirectory(outputDir);

            var scenes = EditorBuildSettings.scenes;
            if (scenes == null || scenes.Length == 0)
            {
                UnityEditor.EditorUtility.DisplayDialog("DoongD", "No scenes found in Build Settings.", "OK");
                return;
            }

            var enabledScenes = new System.Collections.Generic.List<string>();
            foreach (var scene in scenes)
            {
                if (scene.enabled) enabledScenes.Add(scene.path);
            }

            if (enabledScenes.Count == 0)
            {
                UnityEditor.EditorUtility.DisplayDialog("DoongD", "No enabled scenes in Build Settings.", "OK");
                return;
            }

            var options = new BuildPlayerOptions
            {
                scenes = enabledScenes.ToArray(),
                locationPathName = outputDir + "/DoongDPrototype.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
                UnityEditor.EditorUtility.DisplayDialog("DoongD", "Prototype build completed.", "OK");
            else
                UnityEditor.EditorUtility.DisplayDialog("DoongD", "Prototype build failed.", "OK");
        }
    }
}
#endif
