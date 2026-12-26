// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackReputationDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class InventoryStackReputationDescription
    {
        // PORTED_RVA: 0x5d7e408
        public string Id { get; }

        // PORTED_RVA: 0x5d7e410
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5d7e240
        public InventoryStackReputationDescription(IDictionary<string, object> descrNode)
        {
            Id = descrNode.GetString("id", "");
            IDictionary<string, object> reqNode = descrNode.TryGetNode("requirement");
            Requirement = FactoryManager.Instance.Build<IRequirement>(reqNode.GetString("type", ""), reqNode);
        }
    }
}
