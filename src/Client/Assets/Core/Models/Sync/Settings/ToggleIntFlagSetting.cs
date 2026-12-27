// PORTED_CLASS: Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public class ToggleIntFlagSetting : global::Assets.Core.Models.Sync.Settings.UpdatingSetting
    {
        private readonly int _settingFlag;
        private readonly global::Assets.Core.Models.Sync.IntFlagModel _allFlags;

        public int SettingFlag
        {
            // PORTED_RVA: 0x5bab924
            get => _settingFlag;
        }

        public bool IsEnabled
        {
            // PORTED_RVA: 0x5bab92c
            get => (_allFlags.Value & _settingFlag) == _settingFlag;
        }

        public string Term
        {
            // PORTED_RVA: 0x5bab958
            get;
        }

        public override global::Assets.Core.Models.Sync.Settings.Setting.SettingType Type
        {
            // PORTED_RVA: 0x5bab960
            get => global::Assets.Core.Models.Sync.Settings.Setting.SettingType.IntFlag;
        }

        // PORTED_RVA: 0x5ba9fb0
        public ToggleIntFlagSetting(int settingFlag, global::Assets.Core.Models.Sync.IntFlagModel allFlags, string term)
        {
            _settingFlag = settingFlag;
            _allFlags = allFlags;
            Term = term;
        }

        // PORTED_RVA: 0x5bab8d0
        public void Toggle()
        {
            _allFlags.Value ^= _settingFlag;
            CallUpdate();
            SavePlayer();
        }
    }
}
