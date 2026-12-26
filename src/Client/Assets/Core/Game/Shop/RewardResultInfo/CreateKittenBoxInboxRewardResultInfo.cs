// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.CreateKittenBoxInboxRewardResultInfo
using Assets.Core.Manager;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class CreateKittenBoxInboxRewardResultInfo : RewardResultInfo<CreateKittenBoxInboxRewardResult>
    {
        // PORTED_RVA: 0x48bfab8
        public CreateKittenBoxInboxRewardResultInfo(GameManager manager, CreateKittenBoxInboxRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48bfb18
        protected override void BuildRewardResultInfo()
        {
            string stackId = _rewardResult.Reward.StackId;
            InventoryStackView view = _manager.References.InventoryStackViews[stackId];
            KittenBoxInventoryStackDescription stackDescription = _manager.References.InventoryStacks.Get<KittenBoxInventoryStackDescription>(stackId);
            string generationDataKey = string.IsNullOrEmpty(_rewardResult.Reward.GenerationDataKey)
                ? stackDescription.GenerationDataKey
                : _rewardResult.Reward.GenerationDataKey;
            double amount = _rewardResult.Reward.Amount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            SingleRewardResultInfo resultInfo = new SingleRewardResultInfo(view.Id, view.Sprite, amount, view.Name, view.Description);
            resultInfo.SetInventoryStack(_manager.References.GetInventoryStack(stackId));
            resultInfo.SetCatRank(CatsHelper.FormatRankRange(_manager.References.CatsDescription, generationDataKey, _manager.Player));
            _rewardResultInfo.Add(resultInfo);
        }
    }
}
