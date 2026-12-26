// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SingleInventoryStackRewardInfo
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
    public class SingleInventoryStackRewardInfo : RewardInfo<SingleInventoryStackReward>
    {
        // PORTED_RVA: 0x48d2f2c
        public SingleInventoryStackRewardInfo(GameManager manager, SingleInventoryStackReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48d2f90
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            InventoryStackView stackView = _manager.References.InventoryStackViews[_reward.Stack];
            double amount = _reward.Amount.Generate(_manager.Player, _manager.Player.Context.Arguments);
            SingleRewardInfo info = new SingleRewardInfo(stackView.Id, stackView.Sprite, amount, stackView.Name, stackView.Description);
            info.SetInventoryStack(_manager.References.GetInventoryStack(_reward.Stack));
            info.SetViewId(_reward.ViewId);
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            info.SetRank(SingleRewardBuilderHelper.CalculateRank(_manager, _reward.Stack));
            info.SetPreview3D(PreviewHelper.Get3dPreviewDescription(_manager.References, _reward.Stack));
            _rewardInfo.Add(info);
        }
    }
}
