// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.Description.CollectionStatusDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization.Description
{
    public abstract class CollectionStatusDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d77e40
        public IRequirement CompleteRequirement { get; }

        // PORTED_RVA: 0x5d77e48
        public IReward CompleteReward { get; }

        // PORTED_RVA: 0x5d77e50
        public IReward IncompleteReward { get; }

        // PORTED_RVA: 0x5d77d08
        protected CollectionStatusDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CompleteRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("complete_requirement"));
            CompleteReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("complete_reward"));
            IncompleteReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("incomplete_reward"));
        }
    }
}
