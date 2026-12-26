// PORTED_CLASS: Assets.Core.Game.Start.LocationScreenView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Dialogs;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Start
{
    public sealed class LocationScreenView : LoadingScreenRoot
    {
        [Serializable]
        public new sealed class UxmlSerializedData : LoadingScreenRoot.UxmlSerializedData
        {
            // PORTED_RVA: 0x4814384
            public override object CreateInstance()
            {
                return new LocationScreenView();
            }

            // PORTED_RVA: 0x48143d4
            public UxmlSerializedData()
            {
            }
        }

        private LocationInfoView _locationInfo;
        private VisualElement _locationParameters;
        private VisualElement _dayNightIcon;
        private VisualElement _locationEffects;
        private PlayerParamsView _playerParams;
        private VisualElement _tipImagePanel;
        private VisualElement _tipImage;
        private LocalizedLabel _tipTitle;
        private LocalizedLabel _tipText;

        // PORTED_RVA: 0x4813314
        public LocationInfoView LocationInfo => _locationInfo ??= this.Q<LocationInfoView>("location-info");

        // PORTED_RVA: 0x4811dc0
        public VisualElement LocationParameters => _locationParameters ??= this.Q<VisualElement>("location-parameters");

        // PORTED_RVA: 0x4813d98
        public VisualElement DayNightIcon => _dayNightIcon ??= this.Q<VisualElement>("day-night-icon");

        // PORTED_RVA: 0x4813cec
        public VisualElement LocationEffects => _locationEffects ??= this.Q<VisualElement>("location-effects");

        // PORTED_RVA: 0x4811e6c
        public PlayerParamsView PlayerParams => _playerParams ??= this.Q<PlayerParamsView>("player-params");

        // PORTED_RVA: 0x4814218
        public VisualElement TipImagePanel => _tipImagePanel ??= this.Q<VisualElement>("tip-image-panel");

        // PORTED_RVA: 0x48142c4
        public VisualElement TipImage => _tipImage ??= this.Q<VisualElement>("tip-image");

        // PORTED_RVA: 0x48140c0
        public LocalizedLabel TipTitle => _tipTitle ??= this.Q<LocalizedLabel>("tip-title");

        // PORTED_RVA: 0x481416c
        public LocalizedLabel TipText => _tipText ??= this.Q<LocalizedLabel>("tip-text");

        // PORTED_RVA: 0x4814380
        public LocationScreenView()
        {
        }
    }
}
