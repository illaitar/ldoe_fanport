// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PandoraBoxRandomReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PandoraBoxRandomReward : Reward
    {
        private readonly string _random;
        private readonly IList<IWeightReward> _rewards = new List<IWeightReward>();

        // PORTED_RVA: 0x470863c
        public IList<IWeightReward> Rewards => _rewards;

        // PORTED_RVA: 0x470786c
        public PandoraBoxRandomReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _random = descrNode.GetString("random", "");
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("rewards"))
            {
                _rewards.Add(new WeightReward.WeightReward(node));
            }
        }

        // PORTED_RVA: 0x4707c94
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            List<IWeightReward> validRewards = new List<IWeightReward>();
            float totalWeight = 0f;
            foreach (IWeightReward weightReward in _rewards)
            {
                if (weightReward.Requirement.Check(entity, arguments))
                {
                    validRewards.Add(weightReward);
                    totalWeight += (float)weightReward.Weight.Generate(entity, arguments);
                }
            }

            float roll = entity.Context.Player.RandomModels[_random].FromRange(0f, 1f);
            float acc = 0f;
            for (int i = 0; i < validRewards.Count; i++)
            {
                IWeightReward weightReward = validRewards[i];
                acc += (float)weightReward.Weight.Generate(entity, arguments);
                if (i == validRewards.Count - 1 || roll <= acc / totalWeight)
                {
                    return weightReward.Reward.Award(entity, arguments);
                }
            }

            return EmptyRewardResult.Instance;
        }
    }
}
