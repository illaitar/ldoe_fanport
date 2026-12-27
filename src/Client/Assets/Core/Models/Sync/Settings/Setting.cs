// PORTED_CLASS: Assets.Core.Models.Sync.Settings.Setting
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public abstract class Setting
    {
        public enum SettingType : byte
        {
            ResourceSlider = 0,
            IntFlag = 1,
            BoolFlag = 2,
            Label = 3,
            ColoredIntFlag = 4,
            ColoredGroupFlag = 5,
        }

        public abstract global::Assets.Core.Models.Sync.Settings.Setting.SettingType Type { get; }

        // PORTED_RVA: 0x5ba9b58
        protected Setting()
        {
        }

        // PORTED_RVA: 0x5baa6b8
        protected void SavePlayer()
        {
            global::Assets.Core.Manager.CryptoManager.LastChangeTs++;
            global::Assets.Core.Manager.CryptoManager.SetDirty();
        }
    }
}
