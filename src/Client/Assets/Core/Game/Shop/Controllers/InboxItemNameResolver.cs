// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItemNameResolver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Game.Shop.Views.CumulativeBoxes;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Sync;
using I2.Loc;

namespace Assets.Core.Game.Shop.Controllers
{
    public static class InboxItemNameResolver
    {
        // PORTED_RVA: 0x492a81c
        public static string GetLocalizedName(GameManager manager, IInboxItemControllerDataProvider dataProvider)
        {
            string term = GetNameTerm(manager, dataProvider);
            if (!string.IsNullOrEmpty(term))
            {
                string translation = LocalizationManager.GetTermTranslation(term);
                if (translation != null)
                {
                    return translation;
                }
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x492a8d4
        private static string GetNameTerm(GameManager manager, IInboxItemControllerDataProvider dataProvider)
        {
            if (dataProvider == null)
            {
                return null;
            }

            if (dataProvider is InboxItemControllerDataProvider standardProvider)
            {
                return GetStandardItemNameTerm(manager, standardProvider);
            }

            if (dataProvider is SyncInboxItemControllerDataProvider)
            {
                return GetSyncInventoryItemNameTerm(manager, dataProvider.ItemId);
            }

            if (dataProvider is SyncGachaInboxItemControllerDataProvider)
            {
                return manager.References.SyncGachaViewDescriptions.TryGetValue(dataProvider.ItemId, out SyncGachaViewDescription gachaView)
                    ? gachaView.Name
                    : null;
            }

            if (dataProvider is SyncCumulativePackInboxItemControllerDataProvider)
            {
                return manager.References.SyncCumulativePackViewDescriptions.TryGetValue(dataProvider.ItemId, out SyncCumulativePackViewDescription packView)
                    ? packView.Name
                    : null;
            }

            if (dataProvider is SyncFreeInboxItemControllerDataProvider freeProvider)
            {
                string freeItemId = freeProvider.Item?.Description?.InventoryItemDescription?.Id;
                return freeItemId != null ? GetSyncInventoryItemNameTerm(manager, freeItemId) : null;
            }

            if (dataProvider is SyncRewardsBoxesControllerDataProvider)
            {
                return manager.References.SyncRewardsBoxesViewDescriptions.TryGetValue(dataProvider.ItemId, out SyncRewardsBoxesViewDescription boxView)
                    ? boxView.Name
                    : null;
            }

            return null;
        }

        // PORTED_RVA: 0x492ad74
        private static string GetStandardItemNameTerm(GameManager manager, InboxItemControllerDataProvider provider)
        {
            IShopInboxItem item = provider.Item;
            if (!manager.References.ShopInboxItemsDescription.Items.TryGetValue(item.Description.Id, out ShopInboxItemDescription itemDescription))
            {
                return null;
            }

            string stackId = itemDescription.StackId;
            switch (item.GroupDescription.Type)
            {
                case "pool_gacha":
                    return manager.References.ShopPoolGachasViewDescriptions.TryGetValue(stackId, out ShopPoolGachaViewDescription poolGachaView)
                        ? poolGachaView.Name
                        : null;
                case "dota_gacha":
                case "guaranteed_rewards_gacha":
                case "hybrid_guaranteed_rewards_gacha":
                case "shop_full_height_gacha":
                    return manager.References.ShopDotaGachasViewDescriptions.TryGetValue(stackId, out ShopDotaGachaViewDescription dotaGachaView)
                        ? dotaGachaView.Name
                        : null;
                case "simple_box":
                case "special_box":
                case "gift_box":
                case "gacha":
                    return manager.References.ShopGachasViewDescriptions.TryGetValue(stackId, out ShopGachaViewDescription gachaView)
                        ? gachaView.Name
                        : null;
                case "cumulative_box":
                    return manager.References.ShopCumulativeBoxesViewDescriptions.TryGetValue(stackId, out ShopCumulativeBoxViewDescription cumulativeBoxView)
                        ? cumulativeBoxView.Name
                        : null;
                case "deffered_set":
                    return manager.References.ShopDefferedSetsViewDescriptions.TryGetValue(stackId, out ShopDefferedSetViewDescription defferedSetView)
                        ? defferedSetView.Name
                        : null;
                case "content_note":
                    return manager.References.ContentViews.TryGetValue(stackId, out ContentView contentView)
                        ? contentView.Name
                        : null;
                case "sync_stack":
                    return manager.References.ServerResourceViewDescriptions.TryGetValue(stackId, out ServerResourceViewDescription serverResourceView)
                        ? serverResourceView.Name
                        : null;
                default:
                    return manager.References.InventoryStackViews.TryGetValue(stackId, out InventoryStackView stackView)
                        ? stackView.Name
                        : null;
            }
        }

        // PORTED_RVA: 0x492b444
        private static string GetSyncInventoryItemNameTerm(GameManager manager, string itemId)
        {
            return manager.References.SyncInventoryItemViewDescriptions.TryGetValue(itemId, out SyncInventoryItemViewDescription viewDescription)
                ? viewDescription.Name
                : null;
        }
    }
}
