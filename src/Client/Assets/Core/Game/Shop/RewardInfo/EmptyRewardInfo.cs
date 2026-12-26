// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.EmptyRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class EmptyRewardInfo : RewardInfo<Reward>
    {
        public static readonly IReadOnlyList<string> RewardTypes;

        // PORTED_RVA: 0x48c6ebc
        static EmptyRewardInfo()
        {
            RewardTypes = new string[]
            {
                "default_variant",
                "",
                "empty",
                "set_resource",
                "dota_gacha_drop_rewards_history",
                "analytics",
                "player_prefs_float",
                "set_bool_flag",
                "non_repeating_weight"
            };
        }

        // PORTED_RVA: 0x48c6dd0
        public EmptyRewardInfo()
            : base(null, new EmptyReward(EmptyRaw.Default))
        {
        }

        // PORTED_RVA: 0x48c6eb8
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
        }
    }
}
