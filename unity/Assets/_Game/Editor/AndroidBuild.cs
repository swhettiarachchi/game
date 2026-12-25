using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Command-line Android builds. Throws on failure, so batch mode returns a non-zero exit code.</summary>
    public static class AndroidBuild
    {
        const string ApkPath = "Builds/game-dev.apk";

        public static void DevelopmentApk() => Build(ApkPath, BaseBuilder.ScenePath);

        /// <summary>Starts in the feel test room. Its far door leads to the mission.</summary>
        public static void FeelApk() => Build("Builds/feel-dev.apk", FeelRoomBuilder.ScenePath);

        static void Build(string path, string first)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).OrderBy(s => s != first).ToArray(),
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception($"Android build failed: {report.summary.totalErrors} errors");
            Debug.Log($"[AndroidBuild] {path} {new System.IO.FileInfo(path).Length / 1048576} MB in {report.summary.totalTime}");
        }
    }
}
