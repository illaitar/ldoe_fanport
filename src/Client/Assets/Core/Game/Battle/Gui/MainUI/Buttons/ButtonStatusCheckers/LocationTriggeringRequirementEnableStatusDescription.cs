// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.LocationTriggeringRequirementEnableStatusDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class LocationTriggeringRequirementEnableStatusDescription : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableButtonStatusDescription
    {
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement Requirement
        {
            // PORTED_RVA: 0x4d1ae1c
            get;
        }

        // PORTED_RVA: 0x4d1ae24
        public LocationTriggeringRequirementEnableStatusDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Requirement = global::Assets.Core.Models.Description.Description.BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }
    }
}
