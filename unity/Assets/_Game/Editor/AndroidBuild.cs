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

        public static void DevelopmentApk()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception($"Android build failed: {report.summary.totalErrors} errors");
            Debug.Log($"[AndroidBuild] {ApkPath} {new System.IO.FileInfo(ApkPath).Length / 1048576} MB in {report.summary.totalTime}");
        }
    }
}
