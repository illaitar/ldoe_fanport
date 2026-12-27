// PORTED_CLASS: Assets.Core.Models.Sync.Settings.BoolFlagSetting
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public abstract class BoolFlagSetting : global::Assets.Core.Models.Sync.Settings.Setting
    {
        public abstract bool IsActive { get; set; }

        public string Term
        {
            // PORTED_RVA: 0x5ba9b60
            get;
        }

        public override global::Assets.Core.Models.Sync.Settings.Setting.SettingType Type
        {
            // PORTED_RVA: 0x5ba9b68
            get => global::Assets.Core.Models.Sync.Settings.Setting.SettingType.BoolFlag;
        }

        // PORTED_RVA: 0x5ba98f4
        protected BoolFlagSetting(string term)
        {
            Term = term;
        }
    }
}
