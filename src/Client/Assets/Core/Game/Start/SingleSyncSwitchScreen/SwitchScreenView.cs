// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchScreenView
using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public sealed class SwitchScreenView : LoadingScreenRoot
    {
        [Serializable]
        public sealed new class UxmlSerializedData : LoadingScreenRoot.UxmlSerializedData
        {
            // PORTED_RVA: 0x48222e4
            public override object CreateInstance()
            {
                return new SwitchScreenView();
            }

            // PORTED_RVA: 0x4822338
            public UxmlSerializedData()
            {
            }
        }

        private LocationInfoView _singleLocation;
        private LocationInfoView _syncLocation;
        private PlayerParamsView _singleParams;
        private PlayerParamsView _syncParams;
        private VisualElement _singleBlocker;
        private VisualElement _syncBlocker;
        private VisualElement _characters;

        // PORTED_RVA: 0x481bb88
        public LocationInfoView SingleLocation => _singleLocation ??= this.Q<LocationInfoView>("single-location");

        // PORTED_RVA: 0x481c4c4
        public LocationInfoView SyncLocation => _syncLocation ??= this.Q<LocationInfoView>("sync-location");

        // PORTED_RVA: 0x481b724
        public PlayerParamsView SingleParams => _singleParams ??= this.Q<PlayerParamsView>("single-params");

        // PORTED_RVA: 0x481ba64
        public PlayerParamsView SyncParams => _syncParams ??= this.Q<PlayerParamsView>("sync-params");

        // PORTED_RVA: 0x481d3ec
        public VisualElement SingleBlocker => _singleBlocker ??= this.Q<VisualElement>("single-blocker");

        // PORTED_RVA: 0x481d498
        public VisualElement SyncBlocker => _syncBlocker ??= this.Q<VisualElement>("sync-blocker");

        // PORTED_RVA: 0x481d5d8
        public VisualElement Characters => _characters ??= this.Q<VisualElement>("characters");

        // PORTED_RVA: 0x48222dc
        public SwitchScreenView()
        {
        }
    }
}
