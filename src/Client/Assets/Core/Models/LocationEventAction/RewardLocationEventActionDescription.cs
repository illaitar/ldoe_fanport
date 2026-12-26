// PORTED_CLASS: Assets.Core.Models.LocationEventAction.RewardLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public abstract class RewardLocationEventActionDescription : LocationEventActionDescription
    {
        protected readonly IReward _reward;

        // PORTED_RVA: 0x5cde970
        protected RewardLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> node = descrNode.GetNode("reward");
            _reward = FactoryManager.Factory.Build<IReward>(node.GetString("type", ""), new object[] { node });
        }
    }
}
