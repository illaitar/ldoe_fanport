// PORTED_CLASS: Framework.Legacy.Utility.Custom.EnvironmentVariables
#nullable enable
using System;

namespace Framework.Legacy.Utility.Custom
{
    public static class EnvironmentVariables
    {
        private static bool? _isCheatEnabled;

        public static bool IsCheatEnabled
        {
            // PORTED_RVA: 0x891fad0
            get
            {
                if (!_isCheatEnabled.HasValue)
                {
                    _isCheatEnabled = Convert.ToBoolean(Environment.GetEnvironmentVariable("IS_CHEAT_ENABLED") ?? "false");
                }
                return _isCheatEnabled.Value;
            }
        }
    }
}
