using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SlotGame.Editor
{
    /// <summary>Command-line and menu entry points for player builds.</summary>
    public static class BuildScript
    {
        private const string WebGLPath = "Builds/WebGL";

        [MenuItem("SlotGame/Build/WebGL Player")]
        public static void BuildWebGL()
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { SlotMachineBuilder.ScenePath },
                locationPathName = WebGLPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None,
            };

            Build(options, "WEBGL");
        }

        [MenuItem("SlotGame/Build/Windows Player")]
        public static void BuildWindows()
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { SlotMachineBuilder.ScenePath },
                locationPathName = "Builds/Windows/GoldenReels.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };

            Build(options, "WINDOWS");
        }

        private static void Build(BuildPlayerOptions options, string label)
        {
            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;

            Debug.Log($"[SlotGame] {label}_BUILD result={summary.result} bytes={summary.totalSize} errors={summary.totalErrors}");

            if (summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"{label} build failed: {summary.result} ({summary.totalErrors} errors)");
            }

            Debug.Log($"[SlotGame] {label}_BUILD_OK");
        }
    }
}
