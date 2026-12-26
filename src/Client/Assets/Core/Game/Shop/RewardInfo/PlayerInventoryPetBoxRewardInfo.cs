// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.PlayerInventoryPetBoxRewardInfo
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
    public class PlayerInventoryPetBoxRewardInfo : RewardInfo<PlayerInventoryPetBoxReward>
    {
        // PORTED_RVA: 0x48ca7ac
        public PlayerInventoryPetBoxRewardInfo(GameManager manager, PlayerInventoryPetBoxReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48ca810
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            string stackId = _reward.StackId;
            InventoryStackView stackView = _manager.References.InventoryStackViews[stackId];
            SingleRewardInfo info = new SingleRewardInfo(stackView.Id, stackView.Sprite, 1.0, stackView.Name, stackView.Description);
            info.SetViewId(info.ViewId);
            info.SetInventoryStack(_manager.References.GetInventoryStack(stackId));
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            info.SetRank(SingleRewardBuilderHelper.CalculateRank(_manager, _reward.StackId));
            info.SetPreview3D(PreviewHelper.Get3dPreviewDescription(_manager.References, stackId));
            _rewardInfo.Add(info);
        }
    }
}
