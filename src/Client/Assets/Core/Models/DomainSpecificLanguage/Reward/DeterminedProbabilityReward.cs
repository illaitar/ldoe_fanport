// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DeterminedProbabilityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DeterminedProbabilityReward : ProbabilityReward
    {
        private readonly string _random;

        // PORTED_RVA: 0x46e547c
        public DeterminedProbabilityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _random = descrNode.GetString("random", "determined_probability_reward");
        }

        // PORTED_RVA: 0x46e550c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IRandomModel random = entity.Context.Player.RandomModels[_random];
            if (_probability.Generate(entity, arguments) < random.FromRange(0f, 1f))
            {
                return new EmptyRewardResult(Type);
            }
            return _reward.Award(entity, arguments);
        }
    }
}
