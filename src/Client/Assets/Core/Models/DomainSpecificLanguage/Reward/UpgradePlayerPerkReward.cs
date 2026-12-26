// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.UpgradePlayerPerkReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerPerks;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class UpgradePlayerPerkReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _perk;

        // PORTED_RVA: 0x4735edc
        public UpgradePlayerPerkReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _perk = descrNode.GetString("perk", string.Empty);
        }

        // PORTED_RVA: 0x4735f6c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            PlayerPerk perk = entity.Get<PlayerPerks.PlayerPerks>("perks")[_perk];
            perk.Upgrade(entity);
            return new PlayerPerkRewardResult(Type, perk);
        }
    }
}
