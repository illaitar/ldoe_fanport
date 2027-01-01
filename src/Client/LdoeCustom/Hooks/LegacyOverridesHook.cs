using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace LdoeCustom.Hooks
{
    public static class LegacyOverridesHook
    {
        public static Action<IDictionary<string, object>> ApplyOverrides;
        public static readonly HashSet<string> LegacyDefaultBoolFlags =
            new HashSet<string>(StringComparer.Ordinal);

        private static bool _fallbackProbed;

        public static void Invoke(IDictionary<string, object> repositories)
        {
            if (ApplyOverrides == null && !_fallbackProbed)
            {
                _fallbackProbed = true;
                TryLoadExternalHooks();
            }

            if (ApplyOverrides != null)
            {
                ApplyOverrides(repositories);
            }
            else
            {
                Debug.LogWarning("[LegacyOverridesHook] ApplyOverrides delegate is not registered (is LdoeCustom.dll loaded?).");
            }
        }

        private static void TryLoadExternalHooks()
        {
            try
            {
                Type pipeline = Type.GetType("LdoeCustom.Overrides.LegacyOverridesPipeline, LdoeCustom", throwOnError: false);
                MethodInfo reg = pipeline?.GetMethod("RegisterHooks", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                reg?.Invoke(null, null);
            }
            catch (Exception ex)
            {
                Debug.LogError("[LegacyOverridesHook] Failed lazy registration of LdoeCustom: " + ex);
            }
        }
    }
}
