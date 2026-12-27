// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionResourceSlotContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    public sealed class CompanionResourceSlotContainer : Button
    {
        [Serializable]
        public sealed class UxmlSerializedData : Button.UxmlSerializedData
        {
            // PORTED_RVA: 0x530e3e8
            public override object CreateInstance()
            {
                return new CompanionResourceSlotContainer();
            }

            // PORTED_RVA: 0x530e438
            public UxmlSerializedData()
            {
            }
        }

        // PORTED_RVA: 0x530e360
        // PORTED_RVA: 0x530e368
        public VisualElement Icon { get; private set; }
        // PORTED_RVA: 0x530e378
        // PORTED_RVA: 0x530e380
        public Label Count { get; private set; }

        // PORTED_RVA: 0x530866c
        public void Build()
        {
            Icon = this.Q("icon");
            Count = this.Q<Label>("count");
        }

        // PORTED_RVA: 0x530e390
        public CompanionResourceSlotContainer()
        {
        }
    }
}
