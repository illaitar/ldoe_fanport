// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.GlobalMapEntityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class GlobalMapEntityReward : Reward
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x46f3f2c
        public IReward Reward => _reward;

        // PORTED_RVA: 0x46f3d58
        public GlobalMapEntityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x46f3df0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return _reward.Award(entity.Context.GlobalMap, arguments);
        }
    }
}
