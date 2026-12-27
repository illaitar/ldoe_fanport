// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionStatContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    public sealed class CompanionStatContainer : VisualElement
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x53130dc
            public override object CreateInstance()
            {
                return new CompanionStatContainer();
            }

            // PORTED_RVA: 0x531312c
            public UxmlSerializedData()
            {
            }
        }

        // PORTED_RVA: 0x5313054
        // PORTED_RVA: 0x531305c
        public LocalizedLabel Title { get; private set; }
        // PORTED_RVA: 0x531306c
        // PORTED_RVA: 0x5313074
        public Label Value { get; private set; }

        // PORTED_RVA: 0x53014e8
        public void Build()
        {
            Title = this.Q<LocalizedLabel>("title");
            Value = this.Q<Label>("value");
        }

        // PORTED_RVA: 0x5313084
        public CompanionStatContainer()
        {
        }
    }
}
