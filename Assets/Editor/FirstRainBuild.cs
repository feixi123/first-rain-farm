using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FirstRain.EditorTools
{
    public static class FirstRainBuild
    {
        public static void BuildWindows()
        {
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            string project = Directory.GetParent(Application.dataPath).FullName;
            string folder = Path.Combine(project, "Builds", "Windows");
            Directory.CreateDirectory(folder);
            string executable = Path.Combine(folder, "FirstRain.exe");
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/FirstRain.unity" },
                locationPathName = executable,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Windows build failed: " + report.summary.result);
            Debug.Log("FirstRain Windows build ready: " + executable);
        }
    }
}
