// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SwitchReward
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SwitchReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly List<RequirementRewardPair> _cases;

        // PORTED_RVA: 0x473151c
        public SwitchReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _cases = descrNode.GetNodeList("cases").Select(raw => new RequirementRewardPair(raw)).ToList();
        }

        // PORTED_RVA: 0x4731694
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            foreach (RequirementRewardPair pair in _cases)
            {
                if (pair.Requirement.Check(entity, arguments))
                {
                    return pair.Reward.Award(entity, arguments);
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}
