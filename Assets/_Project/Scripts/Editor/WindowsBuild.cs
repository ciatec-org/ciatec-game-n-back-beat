using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Ritmo.Editor
{
    /// <summary>
    /// Item de menu que gera a build Windows. Só chama o pipeline de build com as cenas
    /// já registradas pelo aluno; não monta cena nem asset.
    /// </summary>
    public static class WindowsBuild
    {
        public const string MenuPath = "Ritmo/Build/Windows";

        private const string BuildsFolderName = "Builds";
        private const string BuildFolderName = "Ritmo-Windows";
        private const string ExecutableName = "Ritmo.exe";

        /// <summary>Pasta de saída: irmã da pasta do projeto, portanto fora do repositório.</summary>
        public static string ResolveOutputFolder(string projectRoot)
        {
            string root = Path.GetFullPath(projectRoot)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string parent = Directory.GetParent(root).FullName;
            return Path.Combine(parent, BuildsFolderName, BuildFolderName);
        }

        public static string ResolveExecutablePath(string projectRoot)
        {
            return Path.Combine(ResolveOutputFolder(projectRoot), ExecutableName);
        }

        [MenuItem(MenuPath)]
        public static void Build()
        {
            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                Debug.LogError("Build Windows cancelada: nenhuma cena ativa no Build Profiles.");
                return;
            }

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string executablePath = ResolveExecutablePath(projectRoot);
            Directory.CreateDirectory(Path.GetDirectoryName(executablePath));

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = executablePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildSummary summary = BuildPipeline.BuildPlayer(options).summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"Build Windows pronta em: {executablePath}");
            }
            else
            {
                Debug.LogError($"Build Windows falhou ({summary.result}): {summary.totalErrors} erro(s). Veja o Console.");
            }
        }
    }
}
