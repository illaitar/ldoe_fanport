// PORTED_CLASS: Assets.Core.Helpers.SaveRootPath
namespace Assets.Core.Helpers
{
    public static class SaveRootPath
    {
        private static string _root;

        // PORTED_RVA: 0x5b507ac
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _root = null;
        }

        // LDOE_PATCH: DevBootConfig isolated save root override for tests/presets
        public static void Reset()
        {
            _root = null;
        }

        // PORTED_RVA: 0x5b50800
        public static string Get()
        {
            // LDOE_PATCH: redirect save path when DevBootConfig.SaveDirOverride is set
            string overrideDir = global::LdoeCustom.Hooks.DevBootConfig.SaveDirOverride;
            if (!string.IsNullOrEmpty(overrideDir))
            {
                return overrideDir;
            }

            if (_root == null)
            {
                _root = BuildPath();
            }

            return _root;
        }

        // PORTED_RVA: 0x5b50874
        private static string BuildPath()
        {
            if (global::Assets.Core.Any.Platform.CurrentLdoePlatform == global::Assets.Core.Manager.LdoePlatform.UITest)
            {
                return global::System.IO.Path.Combine(global::UnityEngine.Application.persistentDataPath, "asn", global::System.Guid.NewGuid().ToString());
            }

            return global::UnityEngine.Application.persistentDataPath;
        }
    }
}
