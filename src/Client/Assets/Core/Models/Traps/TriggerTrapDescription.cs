// PORTED_CLASS: Assets.Core.Models.Traps.TriggerTrapDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Traps
{
    public class TriggerTrapDescription : TrapDescription
    {
        public IReward TargetEnterReward { get; private set; }
        public IRequirement TargetExitRequirement { get; private set; }
        public IReward TargetExitReward { get; private set; }

        // PORTED_RVA: 0x5b80e44
        public TriggerTrapDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            TargetEnterReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("target_enter_reward"));
            TargetExitRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("target_exit_requirement"));
            TargetExitReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("target_exit_reward"));
        }
    }
}
