// PORTED_CLASS: Assets.Core.Sync.SingleAdapters.BoolFlagAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Sync.SingleAdapters
{
    public class BoolFlagAdapter : global::LdoeClient.Models.SingleAdapters.IBoolFlagAdapter
    {
        private readonly global::Assets.Core.Models.BoolFlags.BoolFlag _boolFlag;

        // PORTED_RVA: 0x54f77b0
        // PORTED_RVA: 0x54f784c
        public event global::System.Action Changed;

        public bool IsActive
        {
            // PORTED_RVA: 0x54f7934
            get => _boolFlag.IsActive;
        }

        // PORTED_RVA: 0x54f78e8
        public BoolFlagAdapter(global::Assets.Core.Models.BoolFlags.BoolFlag boolFlag)
        {
            _boolFlag = boolFlag;
        }

        // PORTED_RVA: 0x54f7918
        private void OnChanged() => Changed?.Invoke();

        // PORTED_RVA: 0x54f794c
        public void AddListeners() => _boolFlag.Changed += OnChanged;

        // PORTED_RVA: 0x54f79dc
        public void RemoveListeners() => _boolFlag.Changed -= OnChanged;
    }
}
