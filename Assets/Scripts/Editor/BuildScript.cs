using System.IO;
using UnityEditor;
using UnityEngine;

namespace RedShift.Editor
{
    public static class BuildScript
    {
        static readonly string BuildPath = "Builds/RedShiftExplorer.exe";

        [MenuItem("Red Shift/Build Windows")]
        public static void BuildWindows()
        {
            Build();
        }

        public static void Build()
        {
            ShaderIncludeSetup.EnsureAlwaysIncluded();
            ArtImportSetup.EnsureImported();
            MaterialAssetBake.Bake();

            var scenes = new[] { "Assets/Scenes/PrototypeScene.unity" };
            var dir = Path.GetDirectoryName(BuildPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var report = BuildPipeline.BuildPlayer(scenes, BuildPath, BuildTarget.StandaloneWindows64,
                BuildOptions.None);

            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
                Debug.Log($"[Build] Sucesso: {Path.GetFullPath(BuildPath)}");
            else
                Debug.LogError($"[Build] Falhou: {report.summary.result}");
        }
    }
}
