// PORTED_CLASS: Assets.Core.Models.Avatar.View.HiddenIconCharacterExtensionControllerDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public class HiddenIconCharacterExtensionControllerDescription : ExtensionControllerDescription
    {
        // PORTED_RVA: 0x5f40ebc
        public IRequirement MoveControlRequirement { get; }

        // PORTED_RVA: 0x5f40ec4
        public HiddenIconCharacterExtensionControllerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MoveControlRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("move_control_requirement"));
        }
    }
}
