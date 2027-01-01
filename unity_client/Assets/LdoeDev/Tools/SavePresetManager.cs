using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets.Core.Helpers;
using Assets.Core.Manager;
using UnityEditor;
using UnityEngine;

namespace Ldoe.Dev.Tools
{
    public static class SavePresetManager
    {
        public static string PresetsRoot => Path.Combine(Application.dataPath, "LdoeDev", "Presets");

        public static string EditorSandboxRoot
        {
            get
            {
                string repoRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));
                return Path.Combine(repoRoot, "artifacts", "editor_sandbox_save");
            }
        }

        public static string[] ListPresets()
        {
            if (!Directory.Exists(PresetsRoot))
            {
                return Array.Empty<string>();
            }
            return Directory.GetDirectories(PresetsRoot)
                .Select(Path.GetFileName)
                .Where(n => !string.IsNullOrEmpty(n) && !n.StartsWith("."))
                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        public static string PrepareSandboxDir(string presetName)
        {
            string dst = Path.Combine(EditorSandboxRoot, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(dst);

            if (!string.IsNullOrWhiteSpace(presetName))
            {
                string src = Path.Combine(PresetsRoot, presetName.Trim());
                if (Directory.Exists(src))
                {
                    CopySaveFiles(src, dst);
                }
                else
                {
                    Debug.LogWarning($"[SavePresetManager] Preset '{presetName}' not found at {src}; starting fresh sandbox.");
                }
            }
            return dst;
        }

        public static string SnapshotCurrentSaveAsPreset(string presetName)
        {
            string cleanName = SanitizePresetName(presetName);
            if (string.IsNullOrEmpty(cleanName))
            {
                throw new ArgumentException("Preset name cannot be empty", nameof(presetName));
            }

            if (Application.isPlaying && GameManager.Instance != null && GameManager.Instance.LoadCompleted)
            {
                CryptoManager.SetForcedSave();
                GameManager.Instance.CryptoManager.FlushSaveSync();
            }

            string src = SaveRootPath.Get();
            if (!Directory.Exists(src))
            {
                throw new DirectoryNotFoundException("Current save directory not found: " + src);
            }

            string dst = Path.Combine(PresetsRoot, cleanName);
            if (Directory.Exists(dst))
            {
                foreach (string existing in Directory.GetFiles(dst))
                {
                    if (!existing.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                    {
                        File.Delete(existing);
                    }
                }
            }
            Directory.CreateDirectory(dst);

            int copied = CopySaveFiles(src, dst);
            AssetDatabase.Refresh();
            Debug.Log($"[SavePresetManager] Saved preset '{cleanName}' ({copied} files) from {src} -> {dst}");
            return dst;
        }

        public static int CopySaveFiles(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            int copied = 0;
            foreach (string f in Directory.GetFiles(sourceDir))
            {
                string name = Path.GetFileName(f);
                if (name.EndsWith(".meta", StringComparison.OrdinalIgnoreCase) ||
                    name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) ||
                    name == ".DS_Store")
                {
                    continue;
                }
                File.Copy(f, Path.Combine(destDir, name), overwrite: true);
                copied++;
            }
            return copied;
        }

        private static string SanitizePresetName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            char[] invalid = Path.GetInvalidFileNameChars();
            return new string(raw.Trim().Select(c => invalid.Contains(c) || char.IsWhiteSpace(c) ? '_' : c).ToArray());
        }
    }
}
