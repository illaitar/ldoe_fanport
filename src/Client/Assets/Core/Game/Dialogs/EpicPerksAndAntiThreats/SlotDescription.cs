// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.SlotDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class SlotDescription : Description
    {
        // PORTED_RVA: 0x51f0878
        public IRequirement AccessRequirement { get; }

        // PORTED_RVA: 0x51eeaa0
        public SlotDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            AccessRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
        }
    }
}
