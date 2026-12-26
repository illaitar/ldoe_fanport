// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RequirementReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RequirementReward : Reward
    {
        private readonly IRequirement _requirement;
        private readonly IReward _reward;

        // PORTED_RVA: 0x4717214
        public IRequirement Requirement => _requirement;

        // PORTED_RVA: 0x471721c
        public IReward Reward => _reward;

        // PORTED_RVA: 0x4717224
        public RequirementReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x471731c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (!_requirement.Check(entity, arguments))
            {
                return new EmptyRewardResult(Type);
            }

            return _reward.Award(entity, arguments);
        }

        // PORTED_RVA: 0x47174a8
        protected override IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            if (!_requirement.Check(entity, arguments))
            {
                return CompletedAwaiter.Of<IRewardResult>(EmptyRewardResult.Instance);
            }

            return _reward.AwardAsync(entity, arguments);
        }

        // PORTED_RVA: 0x471763c
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            return ((Reward)_reward).Validate(references, logFunc, args);
        }
    }
}
