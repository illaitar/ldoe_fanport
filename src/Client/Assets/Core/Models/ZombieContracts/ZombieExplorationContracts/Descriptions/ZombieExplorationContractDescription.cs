// PORTED_CLASS: Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions.ZombieExplorationContractDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.ZombieContracts.Descriptions;
using Extensions;

namespace Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions
{
    public class ZombieExplorationContractDescription : ZombieContractDescription
    {
        public string RecipeId { get; }
        public IReward ExplorationReward { get; }
        public IReward ExplorationFailReward { get; }

        // PORTED_RVA: 0x5b70a04
        public ZombieExplorationContractDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RecipeId = descrNode.GetString("recipe_id", "");
            ExplorationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("exploration_reward"));
            ExplorationFailReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("exploration_fail_reward"));
        }
    }
}
