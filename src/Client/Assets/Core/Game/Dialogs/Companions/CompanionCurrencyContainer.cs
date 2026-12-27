// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionCurrencyContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    public sealed class CompanionCurrencyContainer : VisualElement
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x5300c44
            public override object CreateInstance()
            {
                return new CompanionCurrencyContainer();
            }

            // PORTED_RVA: 0x5300c94
            public UxmlSerializedData()
            {
            }
        }

        // PORTED_RVA: 0x5300ad0
        // PORTED_RVA: 0x5300ad8
        public VisualElement Icon { get; private set; }
        // PORTED_RVA: 0x5300ae8
        // PORTED_RVA: 0x5300af0
        public Label Count { get; private set; }

        // PORTED_RVA: 0x5300b00
        public void Build()
        {
            Icon = this.Q("icon");
            Count = this.Q<Label>("count");
        }

        // PORTED_RVA: 0x5300bec
        public CompanionCurrencyContainer()
        {
        }
    }
}
