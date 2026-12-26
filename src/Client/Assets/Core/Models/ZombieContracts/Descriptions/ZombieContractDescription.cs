// PORTED_CLASS: Assets.Core.Models.ZombieContracts.Descriptions.ZombieContractDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.ZombieContracts.Descriptions
{
    public abstract class ZombieContractDescription : global::Assets.Core.Models.Description.Description
    {
        public int Time { get; }
        public int Difficulty { get; }
        public IReward StartReward { get; }
        public IReward CancelReward { get; }
        public IReward CompleteReward { get; }
        public IRequirement Requirement { get; }
        public IRequirement CompleteRequirement { get; }

        // PORTED_RVA: 0x5b70b34
        protected ZombieContractDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_reward"));
            CancelReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("cancel_reward"));
            CompleteReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("complete_reward"));
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            CompleteRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("complete_requirement"));
            Time = descrNode.GetInt("time", 0);
            Difficulty = descrNode.GetInt("difficulty", 0);
        }
    }
}
