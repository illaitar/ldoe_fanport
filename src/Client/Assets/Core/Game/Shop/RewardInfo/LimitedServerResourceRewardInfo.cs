// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.LimitedServerResourceRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class LimitedServerResourceRewardInfo : RewardInfo<LimitedServerResourceReward>
    {
        // PORTED_RVA: 0x48c8fdc
        public LimitedServerResourceRewardInfo(GameManager manager, LimitedServerResourceReward reward, IArguments arguments = default)
            : base(manager, reward, arguments)
        {
        }

        // PORTED_RVA: 0x48c904c
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            ServerResourceViewDescription desc = _manager.References.ServerResourceViewDescriptions[_reward.ResourceId];
            double amount = _reward.Amount.Generate(_manager.Player, innerArguments);
            SingleRewardInfo info = new SingleRewardInfo(desc.Id, desc.Icon, amount, desc.Name, desc.Description, desc.Material, true, desc.AmountFormatter);
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            _rewardInfo.Add(info);
        }
    }
}
