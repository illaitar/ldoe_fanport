// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.SyncShopInboxRewardResultInfo
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Sync;
using Models.Model.InventoryItem;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class SyncShopInboxRewardResultInfo : RewardResultInfo<SyncShopInboxRewardResult>
    {
        // PORTED_RVA: 0x48c2a00
        public SyncShopInboxRewardResultInfo(GameManager manager, SyncShopInboxRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c2a60
        protected override void BuildRewardResultInfo()
        {
            IInventoryItemDescription itemDescription = _manager.SyncGameManager.UserEntityContext.References
                .Get<IInventoryItemDescription>("inventory_items")[_rewardResult.ItemId];
            SyncInventoryItemViewDescription view = _manager.References.SyncInventoryItemViewDescriptions[itemDescription.Id];
            _rewardResultInfo.Add(new SingleRewardResultInfo(
                itemDescription.Id,
                view.Icon,
                _rewardResult.Amount,
                view.Name,
                view.Description));
        }
    }
}
