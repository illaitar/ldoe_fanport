// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.StaticResourceRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class StaticResourceRewardInfo : RewardInfo<StaticResourceReward>
    {
        // PORTED_RVA: 0x48d54f0
        public StaticResourceRewardInfo(GameManager manager, StaticResourceReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48d5554
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            if (!_manager.References.ResourceViewDescriptions.ContainsKey(_reward.ResourceId))
            {
                return;
            }

            ResourceViewDescription desc = _manager.References.ResourceViewDescriptions[_reward.ResourceId];
            SingleRewardInfo info = new SingleRewardInfo(desc.Id, desc.Icon, _reward.Amount, desc.Name, desc.Description, desc.Material, true, desc.AmountFormatter);
            info.SetViewId(_reward.ViewId);
            info.SetGlow(_reward.AdditionalData.GetBool("is_glow", false));
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            info.SetAdditionalData(_reward.AdditionalData);
            _rewardInfo.Add(info);
        }
    }
}
