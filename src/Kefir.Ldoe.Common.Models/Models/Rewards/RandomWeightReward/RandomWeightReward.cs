// PORTED_CLASS: Models.Rewards.RandomWeightReward.RandomWeightReward
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.DescriptionReader;
using Models.RewardResult;

namespace Models.Rewards.RandomWeightReward
{
    public class RandomWeightReward : SyncReward
    {
        private readonly IList<IWeightReward> _rewards = new List<IWeightReward>();

        // PORTED_RVA: 0x8ad9240
        public RandomWeightReward(IDescriptionReader reader)
            : base(reader)
        {
            foreach (IDescriptionReader node in reader.TryGetNode("rewards").TryAsNodeList())
            {
                _rewards.Add(new WeightReward(node));
            }
        }

        // PORTED_RVA: 0x8af2a74
        public override IRewardResult Award(IEntityContext context)
        {
            IWeightReward reward = CalculateRandomReward(context);
            if (reward == null)
            {
                throw new Exception("RandomWeightReward cannot be null");
            }
            return reward.Reward.Award(context);
        }

        // PORTED_RVA: 0x8af2be8
        private IWeightReward CalculateRandomReward(IEntityContext context)
        {
            List<IWeightReward> available = new List<IWeightReward>();
            float totalWeight = 0f;
            foreach (IWeightReward item in _rewards)
            {
                if (item.Requirement.Check(context))
                {
                    available.Add(item);
                    totalWeight += item.Weight.Get(context);
                }
            }
            double roll = context.Random.NextDouble();
            int count = available.Count;
            if (count < 1)
            {
                return null;
            }
            float acc = 0f;
            for (int i = 0; i < count; i++)
            {
                IWeightReward item = available[i];
                float weight = item.Weight.Get(context);
                if (i == count - 1)
                {
                    return item;
                }
                acc += weight;
                if (acc / totalWeight >= roll)
                {
                    return item;
                }
            }
            return null;
        }
    }
}
