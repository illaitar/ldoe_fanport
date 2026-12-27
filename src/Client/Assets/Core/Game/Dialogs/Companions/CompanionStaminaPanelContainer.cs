// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionStaminaPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    public sealed class CompanionStaminaPanelContainer : VisualElement
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x5312f7c
            public override object CreateInstance()
            {
                return new CompanionStaminaPanelContainer();
            }

            // PORTED_RVA: 0x5312fcc
            public UxmlSerializedData()
            {
            }
        }

        // PORTED_RVA: 0x5312e94
        // PORTED_RVA: 0x5312e9c
        public Label Value { get; private set; }
        // PORTED_RVA: 0x5312eac
        // PORTED_RVA: 0x5312eb4
        public VisualElement Fill { get; private set; }
        // PORTED_RVA: 0x5312ec4
        // PORTED_RVA: 0x5312ecc
        public VisualElement RestoreHolder { get; private set; }
        // PORTED_RVA: 0x5312edc
        // PORTED_RVA: 0x5312ee4
        public Button RestoreButton { get; private set; }
        // PORTED_RVA: 0x5312ef4
        // PORTED_RVA: 0x5312efc
        public Label Cost { get; private set; }
        // PORTED_RVA: 0x5312f0c
        // PORTED_RVA: 0x5312f14
        public VisualElement CostIcon { get; private set; }

        // PORTED_RVA: 0x5301680
        public void Build()
        {
            Value = this.Q<Label>("value");
            Fill = this.Q("fill");
            RestoreHolder = this.Q("restore-holder");
            RestoreButton = this.Q<Button>("button-restore");
            Cost = this.Q<Label>("cost");
            CostIcon = this.Q("cost-icon");
        }

        // PORTED_RVA: 0x5312f24
        public CompanionStaminaPanelContainer()
        {
        }
    }
}
