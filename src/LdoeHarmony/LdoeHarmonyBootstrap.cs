using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace LdoeHarmony
{
    public static class LdoeHarmonyBootstrap
    {
        public const string HarmonyId = "com.illaitar.ldoe.harmony";

        private static Harmony _harmony;
        private static bool _initialized;
        private static string _lastError = string.Empty;

        public static bool IsInitialized => _initialized;
        public static string LastError => _lastError;

        public static int PatchedMethodCount =>
            _harmony == null ? 0 : _harmony.GetPatchedMethods().Count();

        public static string[] GetPatchedMethodNames()
        {
            if (_harmony == null)
                return Array.Empty<string>();
            return _harmony.GetPatchedMethods()
                .Select(m => $"{m.DeclaringType?.FullName}.{m.Name}")
                .OrderBy(s => s, StringComparer.Ordinal)
                .ToArray();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            if (_initialized)
                return;

            try
            {
                _harmony = new Harmony(HarmonyId);
                _harmony.PatchAll(typeof(LdoeHarmonyBootstrap).Assembly);
                _initialized = true;
                _lastError = string.Empty;
                int count = PatchedMethodCount;
                Debug.Log($"[LdoeHarmony] Initialized ({count} patched method(s))");
            }
            catch (Exception ex)
            {
                _lastError = ex.ToString();
                Debug.LogError("[LdoeHarmony] Init failed: " + ex);
            }
        }

        public static void UnpatchAll()
        {
            if (_harmony != null)
            {
                _harmony.UnpatchAll(HarmonyId);
                _harmony = null;
            }
            _initialized = false;
        }
    }

    // Example live runtime hook verifying Harmony patching against Client.dll without recompiling Client.dll.
    [HarmonyPatch]
    internal static class GameManagerBootProbePatch
    {
        private static MethodBase TargetMethod()
        {
            Type gm = AccessTools.TypeByName("Client.GameManager") ?? AccessTools.TypeByName("GameManager");
            return gm != null ? AccessTools.Method(gm, "Awake") : null;
        }

        private static bool Prepare() => TargetMethod() != null;

        private static void Postfix()
        {
            Debug.Log("[LdoeHarmony] Postfix hook fired on GameManager.Awake");
        }
    }
}
