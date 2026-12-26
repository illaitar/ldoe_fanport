// PORTED_CLASS: Assets.Core.Models.Avatar.View.HiddenCharacterExtensionControllerDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public class HiddenCharacterExtensionControllerDescription : ExtensionControllerDescription
    {
        // PORTED_RVA: 0x5f40e14
        public IRequirement MoveControlRequirement { get; }

        // PORTED_RVA: 0x5f40e1c
        public HiddenCharacterExtensionControllerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MoveControlRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("move_control_requirement"));
        }
    }
}
