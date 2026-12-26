// PORTED_CLASS: Client.Models.References.ReferencesDebugger
using System.Collections.Generic;
using System.Diagnostics;

namespace Client.Models.References
{
    public static class ReferencesDebugger
    {
        private static readonly ICollection<string> _debugAddressablePaths;

        // PORTED_RVA: 0x4b3d00c
        static ReferencesDebugger()
        {
            _debugAddressablePaths = new HashSet<string>();
        }

        // PORTED_RVA: 0x4b3cb4c
        [Conditional("UNITY_EDITOR")]
        public static void AddDebugAddressablePath(string addressableAssetPath, string prefix = "")
        {
            if (string.IsNullOrEmpty(addressableAssetPath))
            {
                return;
            }

            _debugAddressablePaths.Add(GetAddressableName(addressableAssetPath, prefix));
        }

        // PORTED_RVA: 0x4b3cc64
        private static string GetAddressableName(string addressableAssetPath, string prefix)
        {
            return string.IsNullOrEmpty(prefix) ? addressableAssetPath : prefix + addressableAssetPath;
        }

        // PORTED_RVA: 0x4b3ccac
        [Conditional("UNITY_EDITOR")]
        public static void AddDebugAddressablePath(IEnumerable<string> addressableAssetPaths, string prefix = "")
        {
            foreach (string path in addressableAssetPaths)
            {
                AddDebugAddressablePath(path, prefix);
            }
        }

        // PORTED_RVA: 0x4b3cf38
        [Conditional("UNITY_EDITOR")]
        public static void ClearAddressablesDebugPaths()
        {
            _debugAddressablePaths.Clear();
        }

        // PORTED_RVA: 0x4b3d004
        public static bool CheckFunction(string key, params object[] param)
        {
            return true;
        }
    }
}
