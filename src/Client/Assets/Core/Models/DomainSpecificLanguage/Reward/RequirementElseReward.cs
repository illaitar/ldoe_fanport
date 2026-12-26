// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RequirementElseReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RequirementElseReward : Reward
    {
        private readonly IRequirement _requirement;
        private readonly IReward _reward;
        private readonly IReward _elseReward;

        // PORTED_RVA: 0x47171fc
        public IRequirement Requirement => _requirement;

        // PORTED_RVA: 0x4717204
        public IReward Reward => _reward;

        // PORTED_RVA: 0x471720c
        public IReward ElseReward => _elseReward;

        // PORTED_RVA: 0x4716db8
        public RequirementElseReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            _elseReward = BuildTypedDescription<IReward>(descrNode.GetNode("else_reward"));
        }

        // PORTED_RVA: 0x4716efc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(entity, arguments)
                ? _reward.Award(entity, arguments)
                : _elseReward.Award(entity, arguments);
        }

        // PORTED_RVA: 0x471707c
        protected override IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(entity, arguments)
                ? _reward.AwardAsync(entity, arguments)
                : _elseReward.AwardAsync(entity, arguments);
        }
    }
}
