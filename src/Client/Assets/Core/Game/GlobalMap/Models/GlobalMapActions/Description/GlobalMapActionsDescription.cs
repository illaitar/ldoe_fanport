// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.GlobalMapActionsDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description
{
    public class GlobalMapActionsDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x484e828
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.IGlobalMapActionDescription> Actions { get; }

        // PORTED_RVA: 0x484e830
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement WorkRequirement { get; }

        // PORTED_RVA: 0x484e838
        public GlobalMapActionsDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Actions = CreateTypedDescriptions<global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.IGlobalMapActionDescription>(descrNode.GetNode("actions"));
            WorkRequirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.TryGetNode("work_requirement"));
        }
    }
}
