// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.DurabilityStackRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class DurabilityStackRewardInfo : RewardInfo<DurabilityInventoryStackReward>
    {
        // PORTED_RVA: 0x48c6ae0
        public DurabilityStackRewardInfo(GameManager manager, DurabilityInventoryStackReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48c6b44
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            InventoryStackView stackView = _manager.References.InventoryStackViews[_reward.Stack];
            SingleRewardInfo info = new SingleRewardInfo(stackView.Id, stackView.Sprite, 1.0, stackView.Name, stackView.Description);
            info.SetInventoryStack(_reward.CreateStack(_manager.Player));
            info.SetViewId(_reward.ViewId);
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            info.SetPreview3D(PreviewHelper.Get3dPreviewDescription(_manager.References, _reward.Stack));
            _rewardInfo.Add(info);
        }
    }
}
