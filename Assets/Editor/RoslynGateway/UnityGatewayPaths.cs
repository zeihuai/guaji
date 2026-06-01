using System;
using System.IO;
using UnityEngine;

namespace ProjectMagicEscape.Editor.RoslynGateway
{
    internal static class UnityGatewayPaths
    {
        private const string GatewayCliRelativePath = "Assets/Editor/RoslynGateway/PyScripts/ai_gateway_client.py";

        public static string UnityProjectRoot => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

        public static string RepositoryRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));

        public static string RoslynGatewayRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "Editor", "RoslynGateway"));

        public static string GatewayToolDirectory => Path.GetFullPath(Path.Combine(RoslynGatewayRoot, "PyScripts"));

        public static string SkillSourceDirectory => Path.GetFullPath(Path.Combine(RoslynGatewayRoot, "skill", "unity-roslyn-gateway"));

        /// <summary>
        /// Skill 安装使用的项目根目录，允许在控制面板中手动覆盖。
        /// </summary>
        public static string SkillInstallProjectRoot => Path.GetFullPath(UnityGatewayExecutionSettings.SkillInstallProjectRoot);

        public static string CodexSkillInstallDirectory => Path.GetFullPath(Path.Combine(SkillInstallProjectRoot, ".codex", "skills", "unity-roslyn-gateway"));

        public static string ClaudeSkillInstallDirectory => Path.GetFullPath(Path.Combine(SkillInstallProjectRoot, ".claude", "skills", "unity-roslyn-gateway"));

        public static string GatewayCliProjectRelativePath => GatewayCliRelativePath.Replace('\\', '/');

        /// <summary>
        /// 判断路径是否位于当前 Skill 安装项目根目录内，避免误删到其他位置。
        /// </summary>
        public static bool IsPathUnderSkillInstallProjectRoot(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            string fullPath = AppendDirectorySeparator(Path.GetFullPath(path));
            string projectRoot = AppendDirectorySeparator(SkillInstallProjectRoot);
            return fullPath.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase);
        }

        private static string AppendDirectorySeparator(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }

            return path.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
                ? path
                : path + Path.DirectorySeparatorChar;
        }
    }
}
