using System;
using UnityEngine;

namespace LdoeCustom.Hooks
{
    public static class DevBootConfig
    {
        public const string EnvSaveDir = "LDOE_SAVE_DIR";
        public const string EnvStartLocation = "LDOE_START_LOCATION";
        public const string EnvStartLevel = "LDOE_START_LEVEL";
        public const string EnvSkipCustomization = "LDOE_SKIP_CUSTOMIZATION";
        public const string EnvFreshLocation = "LDOE_FRESH_LOCATION";

        private static string _saveDirOverride;
        private static string _startLocationId;
        private static int _startLevel;
        private static bool? _skipCustomization;
        private static bool? _freshLocation;

        public static void Configure(
            string saveDirOverride = null,
            string startLocationId = null,
            int startLevel = 0,
            bool? skipCustomization = null,
            bool? freshLocation = null)
        {
            _saveDirOverride = string.IsNullOrWhiteSpace(saveDirOverride) ? null : saveDirOverride.Trim();
            _startLocationId = string.IsNullOrWhiteSpace(startLocationId) ? null : startLocationId.Trim();
            _startLevel = Math.Max(0, startLevel);
            _skipCustomization = skipCustomization;
            _freshLocation = freshLocation;
            Assets.Core.Helpers.SaveRootPath.Reset();
        }

        public static void Clear()
        {
            _saveDirOverride = null;
            _startLocationId = null;
            _startLevel = 0;
            _skipCustomization = null;
            _freshLocation = null;
            Assets.Core.Helpers.SaveRootPath.Reset();
        }

        public static string SaveDirOverride
        {
            get
            {
                if (!string.IsNullOrEmpty(_saveDirOverride))
                {
                    return _saveDirOverride;
                }
                string env = Environment.GetEnvironmentVariable(EnvSaveDir);
                return string.IsNullOrWhiteSpace(env) ? null : env.Trim();
            }
        }

        public static string StartLocationId
        {
            get
            {
                if (!string.IsNullOrEmpty(_startLocationId))
                {
                    return _startLocationId;
                }
                string env = Environment.GetEnvironmentVariable(EnvStartLocation);
                return string.IsNullOrWhiteSpace(env) ? null : env.Trim();
            }
        }

        public static int StartLevel
        {
            get
            {
                if (!string.IsNullOrEmpty(_startLocationId))
                {
                    return _startLevel;
                }
                string env = Environment.GetEnvironmentVariable(EnvStartLevel);
                return int.TryParse(env, out int parsed) && parsed >= 0 ? parsed : 0;
            }
        }

        public static bool SkipCustomization
        {
            get
            {
                if (_skipCustomization.HasValue)
                {
                    return _skipCustomization.Value;
                }
                if (!string.IsNullOrEmpty(StartLocationId))
                {
                    return true;
                }
                return ParseBoolEnv(EnvSkipCustomization);
            }
        }

        public static bool FreshLocation
        {
            get
            {
                if (_freshLocation.HasValue)
                {
                    return _freshLocation.Value;
                }
                return ParseBoolEnv(EnvFreshLocation);
            }
        }

        private static bool ParseBoolEnv(string name)
        {
            string val = Environment.GetEnvironmentVariable(name);
            if (string.IsNullOrWhiteSpace(val))
            {
                return false;
            }
            val = val.Trim();
            return val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase);
        }
    }
}
