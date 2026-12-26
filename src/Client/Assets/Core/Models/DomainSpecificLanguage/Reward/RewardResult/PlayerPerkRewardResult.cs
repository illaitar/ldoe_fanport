// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.PlayerPerkRewardResult
using Assets.Core.Models.PlayerPerks;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class PlayerPerkRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b744
        // PORTED_RVA: 0x473b74c
        public PlayerPerk PlayerPerk { get; private set; }

        // PORTED_RVA: 0x47360a4
        public PlayerPerkRewardResult(string type, PlayerPerk perk)
            : base(type)
        {
            PlayerPerk = perk;
        }
    }
}
