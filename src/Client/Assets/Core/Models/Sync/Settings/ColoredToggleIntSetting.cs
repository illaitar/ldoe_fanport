// PORTED_CLASS: Assets.Core.Models.Sync.Settings.ColoredToggleIntSetting
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public class ColoredToggleIntSetting : global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting
    {
        public global::UnityEngine.Color Color
        {
            // PORTED_RVA: 0x5baa004
            get;
        }

        public override global::Assets.Core.Models.Sync.Settings.Setting.SettingType Type
        {
            // PORTED_RVA: 0x5baa010
            get => global::Assets.Core.Models.Sync.Settings.Setting.SettingType.ColoredIntFlag;
        }

        // PORTED_RVA: 0x5ba9f74
        public ColoredToggleIntSetting(int settingFlag, global::Assets.Core.Models.Sync.IntFlagModel allFlags, string term, global::UnityEngine.Color color) : base(settingFlag, allFlags, term)
        {
            Color = color;
        }
    }
}
