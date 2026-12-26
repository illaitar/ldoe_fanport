// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.CreateKittenBoxInboxRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class CreateKittenBoxInboxRewardInfo : RewardInfo<CreateKittenBoxInboxReward>
    {
        // PORTED_RVA: 0x48c5244
        public CreateKittenBoxInboxRewardInfo(GameManager manager, CreateKittenBoxInboxReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48c52a8
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            InventoryStackView stackView = _manager.References.InventoryStackViews[_reward.StackId];
            KittenBoxInventoryStackDescription stackDesc = _manager.References.InventoryStacks.Get<KittenBoxInventoryStackDescription>(_reward.StackId);
            string generationDataKey = string.IsNullOrEmpty(_reward.GenerationDataKey)
                ? stackDesc.GenerationDataKey
                : _reward.GenerationDataKey;
            double amount = _reward.Amount.Generate(_manager.Player);
            SingleRewardInfo info = new SingleRewardInfo(stackView.Id, stackView.Sprite, amount, stackView.Name, stackView.Description, null, true);
            info.SetAnalyticsId(_reward.StackId + "_" + generationDataKey);
            info.SetPreview3D(PreviewHelper.Get3dPreviewDescription(_manager.References, _reward.StackId));
            info.SetCatRank(CatsHelper.FormatRankRange(_manager.References.CatsDescription, generationDataKey, _manager.Player));
            info.SetViewId(_reward.ViewId);
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            _rewardInfo.Add(info);
        }
    }
}
