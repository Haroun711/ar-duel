using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ARDuel.EditorTools
{
    /// <summary>
    /// Entry points the cloud build calls. GameCI runs these in batch mode:
    ///   buildMethod: ARDuel.EditorTools.CIBuild.BuildAndroid
    ///   buildMethod: ARDuel.EditorTools.CIBuild.BuildIOS
    /// </summary>
    public static class CIBuild
    {
        /// <summary>
        /// Used by .github/workflows/unity-license.yml to prove that the Unity secrets
        /// work. Unity only starts in batch mode with a valid license, so reaching the
        /// log line below means activation succeeded.
        /// </summary>
        public static void LicenseCheck()
        {
            Debug.Log("[ARDuel] Unity " + Application.unityVersion + " started, the license is valid.");
        }

        public static void BuildAndroid()
        {
            ProjectBootstrap.EnsureProject();
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.buildAppBundle = false;

            string outputPath = Path.Combine(BuildFolder("Android"), "ARDuel.apk");
            Build(BuildTarget.Android, outputPath);
        }

        public static void BuildIOS()
        {
            ProjectBootstrap.EnsureProject();
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
            Build(BuildTarget.iOS, BuildFolder("iOS"));
        }

        static string BuildFolder(string platform)
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string folder = Path.Combine(projectRoot, Path.Combine("build", platform));
            Directory.CreateDirectory(folder);
            return folder;
        }

        static void Build(BuildTarget target, string outputPath)
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ProjectBootstrap.ScenePath },
                locationPathName = outputPath,
                target = target,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("[ARDuel] Build for " + target + " failed: " + summary.result +
                               " (" + summary.totalErrors + " errors, " + summary.totalWarnings + " warnings)");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("[ARDuel] Build for " + target + " succeeded: " + summary.outputPath +
                      " (" + (summary.totalSize / (1024 * 1024)) + " MB)");
        }
    }
}
