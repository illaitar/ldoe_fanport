// PORTED_CLASS: Assets.Core.Game.SyncRewardInfo.InventoryItemSyncRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Sync;
using Models.Model.InventoryItem;
using Models.Rewards;

namespace Assets.Core.Game.SyncRewardInfo
{
    public class InventoryItemSyncRewardInfo : SyncRewardInfo<InventoryItemReward>
    {
        // PORTED_RVA: 0x480b1c0
        public InventoryItemSyncRewardInfo(global::Assets.Core.Models.Entity.EntityContext context, InventoryItemReward reward, IArguments innerArguments = default)
            : base(context, reward, innerArguments ?? context.Arguments)
        {
        }

        // PORTED_RVA: 0x480b230
        public override IEnumerable<IRewardResult> GetRewardResults()
        {
            yield return new SyncShopInboxRewardResult(_reward.ItemId, _reward.Amount);
        }

        // PORTED_RVA: 0x480b2e4
        protected override IEnumerable<SingleRewardInfo> BuildRewardInfo()
        {
            IInventoryItemDescription itemDescription = _context.SyncContext.SyncGameManager.UserEntityContext.References
                .Get<IInventoryItemDescription>("inventory_items")[_reward.ItemId];
            SyncInventoryItemViewDescription view = _context.References.SyncInventoryItemViewDescriptions[itemDescription.Id];
            SingleRewardInfo info = new SingleRewardInfo(
                itemDescription.Id,
                view.Icon,
                _reward.Amount,
                view.Name,
                view.Description);
            info.SetHasPerk(itemDescription.Stats.IsAnyAdditionalSpellExists);
            info.SetSync(true);
            yield return info;
        }
    }
}
