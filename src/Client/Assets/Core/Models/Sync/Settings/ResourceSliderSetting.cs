// PORTED_CLASS: Assets.Core.Models.Sync.Settings.ResourceSliderSetting
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public sealed class ResourceSliderSetting : global::Assets.Core.Models.Sync.Settings.Setting
    {
        private readonly string _setting;

        public float Min
        {
            // PORTED_RVA: 0x5baa5b4
            get;
        }

        public float Max
        {
            // PORTED_RVA: 0x5baa5bc
            get;
        }

        public float Step
        {
            // PORTED_RVA: 0x5baa5c4
            get;
        }

        public bool IsPercent
        {
            // PORTED_RVA: 0x5baa5cc
            get;
        }

        public string Term
        {
            // PORTED_RVA: 0x5baa5d4
            get;
        }

        public float Amount
        {
            // PORTED_RVA: 0x5baa5dc
            get => global::Utils.LdoePlayerPrefs.GetFloat(_setting);
            // PORTED_RVA: 0x5baa63c
            set
            {
                global::Utils.LdoePlayerPrefs.SetFloat(_setting, value);
                global::Utils.LdoePlayerPrefs.Save();
            }
        }

        public override global::Assets.Core.Models.Sync.Settings.Setting.SettingType Type
        {
            // PORTED_RVA: 0x5baa6b0
            get => global::Assets.Core.Models.Sync.Settings.Setting.SettingType.ResourceSlider;
        }

        // PORTED_RVA: 0x5baa49c
        public ResourceSliderSetting(string setting, float min, float max, float step, float defaultAmount, string term, bool isPercent = false)
        {
            _setting = setting;
            Min = min;
            Max = max;
            Step = step;
            IsPercent = isPercent;
            Term = term;
            if (!global::Utils.LdoePlayerPrefs.HasKey(_setting))
            {
                global::Utils.LdoePlayerPrefs.SetFloat(_setting, defaultAmount);
            }
        }
    }
}
