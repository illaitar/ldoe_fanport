// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionCardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    public sealed class CompanionCardContainer : Button
    {
        [Serializable]
        public sealed class UxmlSerializedData : Button.UxmlSerializedData
        {
            // PORTED_RVA: 0x52ff0ec
            public override object CreateInstance()
            {
                return new CompanionCardContainer();
            }

            // PORTED_RVA: 0x52ff13c
            public UxmlSerializedData()
            {
            }
        }

        // PORTED_RVA: 0x52fedd0
        // PORTED_RVA: 0x52fedd8
        public VisualElement Portrait { get; private set; }
        // PORTED_RVA: 0x52fede8
        // PORTED_RVA: 0x52fedf0
        public Label Level { get; private set; }
        // PORTED_RVA: 0x52fee00
        // PORTED_RVA: 0x52fee08
        public Label Name { get; private set; }
        // PORTED_RVA: 0x52fee18
        // PORTED_RVA: 0x52fee20
        public VisualElement EnergyFill { get; private set; }
        // PORTED_RVA: 0x52fee30
        // PORTED_RVA: 0x52fee38
        public VisualElement Buff { get; private set; }
        // PORTED_RVA: 0x52fee48
        // PORTED_RVA: 0x52fee50
        public VisualElement BuffIcon { get; private set; }
        // PORTED_RVA: 0x52fee60
        // PORTED_RVA: 0x52fee68
        public VisualElement FireBuff { get; private set; }

        // PORTED_RVA: 0x52fee78
        public void Build()
        {
            Portrait = this.Q("portrait");
            Level = this.Q<Label>("level");
            Name = this.Q<Label>("name");
            EnergyFill = this.Q("fill");
            Buff = this.Q("buff");
            BuffIcon = this.Q("buff-icon");
            FireBuff = this.Q("fire-buff");
        }

        // PORTED_RVA: 0x52ff094
        public CompanionCardContainer()
        {
        }
    }
}
