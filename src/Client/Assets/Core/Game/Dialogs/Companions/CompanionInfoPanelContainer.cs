// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionInfoPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    public sealed class CompanionInfoPanelContainer : VisualElement
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x5306690
            public override object CreateInstance()
            {
                return new CompanionInfoPanelContainer();
            }

            // PORTED_RVA: 0x53066e0
            public UxmlSerializedData()
            {
            }
        }

        // PORTED_RVA: 0x53065c0
        // PORTED_RVA: 0x53065c8
        public Label Name { get; private set; }
        // PORTED_RVA: 0x53065d8
        // PORTED_RVA: 0x53065e0
        public VisualElement Stars { get; private set; }
        // PORTED_RVA: 0x53065f0
        // PORTED_RVA: 0x53065f8
        public Label Level { get; private set; }
        // PORTED_RVA: 0x5306608
        // PORTED_RVA: 0x5306610
        public Label Rank { get; private set; }
        // PORTED_RVA: 0x5306620
        // PORTED_RVA: 0x5306628
        public Button InfoButton { get; private set; }

        // PORTED_RVA: 0x53012ac
        public void Build()
        {
            Name = this.Q<Label>("name");
            Stars = this.Q("stars");
            Level = this.Q<Label>("level");
            Rank = this.Q<Label>("rank");
            InfoButton = this.Q<Button>("info-button");
        }

        // PORTED_RVA: 0x5306638
        public CompanionInfoPanelContainer()
        {
        }
    }
}
