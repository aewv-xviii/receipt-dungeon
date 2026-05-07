using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ReceiptDungeon.Editor
{
    public static class ReceiptDungeonBuild
    {
        [MenuItem("Tools/Receipt Dungeon/Build Windows Demo")]
        public static void BuildWindowsDemo()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
            }

            var outputDirectory = "Builds/Windows";
            Directory.CreateDirectory(outputDirectory);
            var report = BuildPipeline.BuildPlayer(
                new[] { "Assets/_ReceiptDungeon/Scenes/Main.unity" },
                Path.Combine(outputDirectory, "ReceiptDungeon.exe"),
                BuildTarget.StandaloneWindows64,
                BuildOptions.None);

            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                throw new System.Exception("Windows build failed: " + report.summary.result);
            }

            Debug.Log($"Receipt Dungeon Windows build succeeded: {report.summary.totalSize} bytes");
        }

        [MenuItem("Tools/Receipt Dungeon/Build WebGL Demo")]
        public static void BuildWebGlDemo()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            }

            var outputDirectory = "Builds/WebGL";
            Directory.CreateDirectory(outputDirectory);

            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.dataCaching = false;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.defaultWebScreenWidth = 540;
            PlayerSettings.defaultWebScreenHeight = 960;
            PlayerSettings.companyName = "Receipt Dungeon Prototype";
            PlayerSettings.productName = "오늘의 영수증 던전";

            var report = BuildPipeline.BuildPlayer(
                new[] { "Assets/_ReceiptDungeon/Scenes/Main.unity" },
                outputDirectory,
                BuildTarget.WebGL,
                BuildOptions.None);

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new System.Exception("WebGL build failed: " + report.summary.result);
            }

            Debug.Log($"Receipt Dungeon WebGL build succeeded: {report.summary.totalSize} bytes");
        }
    }
}
