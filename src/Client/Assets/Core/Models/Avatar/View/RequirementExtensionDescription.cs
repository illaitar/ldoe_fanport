// PORTED_CLASS: Assets.Core.Models.Avatar.View.RequirementExtensionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public class RequirementExtensionDescription : ExtensionControllerDescription
    {
        // PORTED_RVA: 0x5f417a0
        public string ComponentOnPrefabId { get; }

        // PORTED_RVA: 0x5f417a8
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5f41258
        public RequirementExtensionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ComponentOnPrefabId = descrNode.GetString("component_on_prefab_id", string.Empty);
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }
    }
}
