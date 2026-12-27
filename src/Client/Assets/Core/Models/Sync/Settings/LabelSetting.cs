// PORTED_CLASS: Assets.Core.Models.Sync.Settings.LabelSetting
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public sealed class LabelSetting : global::Assets.Core.Models.Sync.Settings.Setting
    {
        public string Term
        {
            // PORTED_RVA: 0x5baa048
            get;
        }

        public override global::Assets.Core.Models.Sync.Settings.Setting.SettingType Type
        {
            // PORTED_RVA: 0x5baa050
            get => global::Assets.Core.Models.Sync.Settings.Setting.SettingType.Label;
        }

        // PORTED_RVA: 0x5baa018
        public LabelSetting(string term)
        {
            Term = term;
        }
    }
}
