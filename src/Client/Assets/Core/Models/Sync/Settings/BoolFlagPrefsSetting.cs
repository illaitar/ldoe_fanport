// PORTED_CLASS: Assets.Core.Models.Sync.Settings.BoolFlagPrefsSetting
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public sealed class BoolFlagPrefsSetting : global::Assets.Core.Models.Sync.Settings.BoolFlagSetting
    {
        private readonly string _setting;

        public override bool IsActive
        {
            // PORTED_RVA: 0x5ba9a38
            get => global::Utils.LdoePlayerPrefs.GetInt(_setting) != 0;
            // PORTED_RVA: 0x5ba9aa4
            set
            {
                int val = value ? 1 : 0;
                if (global::Utils.LdoePlayerPrefs.GetInt(_setting) != val)
                {
                    global::Utils.LdoePlayerPrefs.SetInt(_setting, val);
                    global::Utils.LdoePlayerPrefs.Save();
                }
            }
        }

        // PORTED_RVA: 0x5ba9958
        public BoolFlagPrefsSetting(string setting, bool defaultValue, string term) : base(term)
        {
            _setting = setting;
            if (!global::Utils.LdoePlayerPrefs.HasKey(_setting))
            {
                global::Utils.LdoePlayerPrefs.SetInt(_setting, defaultValue ? 1 : 0);
            }
        }
    }
}
