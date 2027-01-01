#if (UNITY_STANDALONE_OSX || UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX) && !ENABLE_IL2CPP && !UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Ldoe.Runtime.DebugTools
{
    /// <summary>
    /// Dynamically loads 0Harmony.dll + LdoeHarmony.dll from Managed/ in standalone Mono builds.
    /// Keeping Harmony excluded from Unity's Player build pipeline prevents Unity 6 BurstAotCompiler
    /// from hashing MonoMod's ILRepack metadata while enabling 0.3s runtime Client.dll hot-patching.
    /// </summary>
    public static class LdoeHarmonyLoader
    {
        private static bool _loaded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void LoadAndInitialize()
        {
            if (_loaded) return;
            _loaded = true;

            try
            {
                string managedDir = Path.Combine(Application.dataPath, "Resources", "Data", "Managed");
                if (!Directory.Exists(managedDir))
                {
                    managedDir = Path.Combine(Application.dataPath, "Managed");
                }
                string harmonyLib = Path.Combine(managedDir, "0Harmony.dll");
                string patchDll = Path.Combine(managedDir, "LdoeHarmony.dll");
                if (!File.Exists(harmonyLib) || !File.Exists(patchDll))
                {
                    return;
                }

                Assembly.LoadFrom(harmonyLib);
                Assembly asm = Assembly.LoadFrom(patchDll);
                Type boot = asm.GetType("LdoeHarmony.LdoeHarmonyBootstrap", throwOnError: false);
                MethodInfo init = boot?.GetMethod("Initialize", BindingFlags.Public | BindingFlags.Static);
                init?.Invoke(null, null);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[LdoeHarmonyLoader] Optional Harmony load failed: " + ex.Message);
            }
        }
    }
}
#endif
