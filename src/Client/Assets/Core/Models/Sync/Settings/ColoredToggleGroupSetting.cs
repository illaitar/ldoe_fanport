// PORTED_CLASS: Assets.Core.Models.Sync.Settings.ColoredToggleGroupSetting
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public class ColoredToggleGroupSetting : global::Assets.Core.Models.Sync.Settings.UpdatingSetting
    {
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting> _settingsGroup;
        private readonly global::Assets.Core.Models.Sync.IntFlagModel _allFlags;

        public bool IsEnabled
        {
            // PORTED_RVA: 0x5ba9dfc
            get => (_allFlags.Value & SettingFlag) == SettingFlag;
        }

        public bool IsDisabled
        {
            // PORTED_RVA: 0x5ba9e48
            get => (_allFlags.Value & SettingFlag) == 0;
        }

        public global::UnityEngine.Color Color
        {
            // PORTED_RVA: 0x5ba9f58
            get;
        }

        public string Term
        {
            // PORTED_RVA: 0x5ba9f64
            get;
        }

        public int SettingFlag
        {
            // PORTED_RVA: 0x5ba9e84
            get => global::System.Linq.Enumerable.Aggregate(_settingsGroup, 0, Sum);
        }

        public override global::Assets.Core.Models.Sync.Settings.Setting.SettingType Type
        {
            // PORTED_RVA: 0x5ba9f6c
            get => global::Assets.Core.Models.Sync.Settings.Setting.SettingType.ColoredGroupFlag;
        }

        // PORTED_RVA: 0x5ba9b70
        public ColoredToggleGroupSetting(global::Assets.Core.Models.Sync.IntFlagModel allFlags, string term, global::UnityEngine.Color color)
        {
            _allFlags = allFlags;
            Term = term;
            Color = color;
            _settingsGroup = new global::System.Collections.Generic.List<global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting>();
        }

        // PORTED_RVA: 0x5ba9c58
        public void Toggle()
        {
            if (IsEnabled || IsDisabled)
            {
                _allFlags.Value ^= SettingFlag;
            }
            else
            {
                _allFlags.Value |= SettingFlag;
            }
            foreach (var setting in _settingsGroup)
            {
                setting.CallUpdate();
            }
        }

        // PORTED_RVA: 0x65db854
        public void Add<T>(T setting) where T : global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting
        {
            _settingsGroup.Add(setting);
            setting.Updated += CallUpdate;
        }

        // PORTED_RVA: 0x5ba9f40
        private int Sum(int source, global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting setting)
        {
            return setting.SettingFlag | source;
        }
    }
}
