// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ReplaceableReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ReplaceableReward : Reward
    {
        private readonly IRequirement _requirement;
        private readonly IReward _mainReward;
        private readonly IReward _substituteReward;

        // PORTED_RVA: 0x471686c
        public IReward MainReward => _mainReward;

        // PORTED_RVA: 0x4716874
        public ReplaceableReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            _mainReward = BuildTypedDescription<IReward>(descrNode.GetNode("main_reward"));
            _substituteReward = BuildTypedDescription<IReward>(descrNode.GetNode("substitute_reward"));
        }

        // PORTED_RVA: 0x47169b8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (_requirement.Check(entity, arguments))
            {
                return _mainReward.Award(entity, arguments);
            }

            IRewardResult result = _substituteReward.Award(entity, arguments);
            return new ReplaceableRewardResult(Type, _mainReward, result);
        }
    }
}
