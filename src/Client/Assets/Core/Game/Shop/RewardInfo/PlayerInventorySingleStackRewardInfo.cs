// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.PlayerInventorySingleStackRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.PlayerInventories;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class PlayerInventorySingleStackRewardInfo : RewardInfo<PlayerInventorySingleStackReward>
    {
        // PORTED_RVA: 0x48caa8c
        public PlayerInventorySingleStackRewardInfo(GameManager manager, PlayerInventorySingleStackReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48caaf0
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            string stackId = _reward.Stack;
            InventoryStackView stackView = _manager.References.InventoryStackViews[stackId];
            SingleRewardInfo info = new SingleRewardInfo(stackView.Id, stackView.Sprite, 1.0, stackView.Name, stackView.Description);
            info.SetInventoryStack(_manager.References.GetInventoryStack(stackId));
            info.SetViewId(info.ViewId);
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            info.SetRank(SingleRewardBuilderHelper.CalculateRank(_manager, _reward.Stack));
            info.SetPreview3D(PreviewHelper.Get3dPreviewDescription(_manager.References, stackId));
            _rewardInfo.Add(info);
        }
    }
}
