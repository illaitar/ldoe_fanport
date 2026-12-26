// PORTED_CLASS: Assets.Core.Models.Cats.CatRewardChance
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Cats
{
    public class CatRewardChance
    {
        public readonly string RewardId;
        public readonly int Weight;

        // PORTED_RVA: 0x5e62908
        public CatRewardChance(IDictionary<string, object> node)
        {
            RewardId = node.GetString("reward_id", "");
            Weight = node.GetInt("weight", 0);
        }
    }
}
