// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.VirtualRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.VirtualRewards;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public sealed class VirtualRewardInfo : RewardInfo<VirtualReward>
    {
        // PORTED_RVA: 0x48f09c4
        public VirtualRewardInfo(GameManager manager, VirtualReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48f0a28
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            VirtualRewardViewDescription desc = _manager.References.VirtualRewardViews[_reward.Id];
            SingleRewardInfo info = new SingleRewardInfo(desc.Id, desc.Icon, 0.0, desc.Name, desc.Description, null, false);
            info.SetViewId(_reward.ViewId);
            info.SetGlow(_reward.AdditionalData.GetBool("is_glow", false));
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            info.SetAdditionalData(_reward.AdditionalData);
            _rewardInfo.Add(info);
        }
    }
}
