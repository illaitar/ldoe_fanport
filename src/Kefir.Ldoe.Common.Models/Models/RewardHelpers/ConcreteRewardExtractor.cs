// PORTED_CLASS: Models.RewardHelpers.ConcreteRewardExtractor
using System.Collections.Generic;
using Models.Rewards;

namespace Models.RewardHelpers
{
    public struct ConcreteRewardExtractor
    {
        // PORTED_RVA: 0x65e1574
        // PORTED_RVA: 0x753da10
        // PORTED_RVA: 0x753da44
        // PORTED_RVA: 0x753db20
        // PORTED_RVA: 0x753e298
        // PORTED_RVA: 0x753e348
        // PORTED_RVA: 0x753e398
        // PORTED_RVA: 0x753e448
        // PORTED_RVA: 0x753e450
        // PORTED_RVA: 0x753e484
        // PORTED_RVA: 0x753e48c
        // PORTED_RVA: 0x753e52c
        public IEnumerable<TSyncReward> Extract<TSyncReward>(ISyncReward reward) where TSyncReward : ISyncReward
        {
            if (reward is TSyncReward concrete)
            {
                yield return concrete;
                yield break;
            }
            if (reward is IWrappedReward wrapped)
            {
                foreach (TSyncReward item in Extract<TSyncReward>(wrapped.Reward))
                {
                    yield return item;
                }
                yield break;
            }
            if (reward is CompositeReward composite)
            {
                foreach (ISyncReward child in composite.Rewards)
                {
                    foreach (TSyncReward item in Extract<TSyncReward>(child))
                    {
                        yield return item;
                    }
                }
            }
        }
    }
}
