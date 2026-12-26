// PORTED_CLASS: Assets.Core.Game.Start.LocationInfoView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Start
{
    public sealed class LocationInfoView : VisualElement
    {
        [Serializable]
        public new sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4811934
            public override object CreateInstance()
            {
                return new LocationInfoView();
            }

            // PORTED_RVA: 0x4811984
            public UxmlSerializedData()
            {
            }
        }

        private const float InactiveThreatOpacity = 0.5f;
        private VisualElement _image;
        private Label _nameLabel;
        private VisualElement _threatLevel;
        private Label _timeLabel;
        private Label _temperatureLabel;

        // PORTED_RVA: 0x48117dc
        public VisualElement Image => _image ??= this.Q<VisualElement>("location-image");

        // PORTED_RVA: 0x4811394
        public Label NameLabel => _nameLabel ??= this.Q<Label>("location-name");

        // PORTED_RVA: 0x4811888
        public VisualElement ThreatLevel => _threatLevel ??= this.Q<VisualElement>("threat-level");

        // PORTED_RVA: 0x4811440
        public Label TimeLabel => _timeLabel ??= this.Q<Label>("time-label");

        // PORTED_RVA: 0x48114ec
        public Label TemperatureLabel => _temperatureLabel ??= this.Q<Label>("temperature-label");

        // PORTED_RVA: 0x4811084
        public LocationInfoView()
        {
            pickingMode = PickingMode.Ignore;
        }

        // PORTED_RVA: 0x48110ec
        public void SetStats(ILocationStats stats)
        {
            NameLabel.text = stats.LocationName;
            TimeLabel.text = stats.Time;
            TemperatureLabel.text = stats.Temp;
            SetImage(stats.Image);
            SetDifficulty(stats.Difficulty);
        }

        // PORTED_RVA: 0x4811598
        public void SetImage(Sprite sprite)
        {
            Image.style.backgroundImage = new StyleBackground(sprite);
        }

        // PORTED_RVA: 0x48116a4
        public void SetDifficulty(int difficulty)
        {
            for (int i = 0; i < ThreatLevel.childCount; i++)
            {
                ThreatLevel[i].style.opacity = i < difficulty ? 1f : InactiveThreatOpacity;
            }
        }
    }
}
