// PORTED_CLASS: Assets.Core.Models.Sync.Settings.BoolFlagBlobSetting
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public sealed class BoolFlagBlobSetting : global::Assets.Core.Models.Sync.Settings.BoolFlagSetting
    {
        private readonly global::Assets.Core.Models.BoolFlags.BoolFlag _boolFlag;

        public override bool IsActive
        {
            // PORTED_RVA: 0x5ba9924
            get => _boolFlag.IsActive;
            // PORTED_RVA: 0x5ba993c
            set => _boolFlag.SetActive(value);
        }

        // PORTED_RVA: 0x5ba98b0
        public BoolFlagBlobSetting(global::Assets.Core.Models.BoolFlags.BoolFlag flag, string term) : base(term)
        {
            _boolFlag = flag;
        }
    }
}
