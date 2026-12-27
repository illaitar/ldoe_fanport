// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionSkillSlotContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    public sealed class CompanionSkillSlotContainer : Button
    {
        [Serializable]
        public sealed class UxmlSerializedData : Button.UxmlSerializedData
        {
            // PORTED_RVA: 0x5310794
            public override object CreateInstance()
            {
                return new CompanionSkillSlotContainer();
            }

            // PORTED_RVA: 0x53107e4
            public UxmlSerializedData()
            {
            }
        }

        // PORTED_RVA: 0x531068c
        // PORTED_RVA: 0x5310694
        public VisualElement Icon { get; private set; }

        // PORTED_RVA: 0x53106a4
        public void Build()
        {
            Icon = this.Q("icon");
        }

        // PORTED_RVA: 0x531073c
        public CompanionSkillSlotContainer()
        {
        }
    }
}
