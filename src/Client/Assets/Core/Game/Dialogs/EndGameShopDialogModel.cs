// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopDialogModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Store.EndGame;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopDialogModel : DialogModel
    {
        public const string DialogId = "end_game_shop_dialog";
        public const string ShopId = "end_game_shop";

        // PORTED_RVA: 0x4d63a6c
        public EndGameShop Shop { get; }

        // PORTED_RVA: 0x4d63a74
        public EndGameShopDescription ShopDescription { get; }

        // PORTED_RVA: 0x4d63a7c
        public EndGameShopNewItemsTracker NewItems { get; }

        // PORTED_RVA: 0x4d63a84
        public Selection<EndGameShopCategoryDescription> CategorySelection { get; } = new Selection<EndGameShopCategoryDescription>();

        // PORTED_RVA: 0x4d63a8c
        public EndGameShopDialogModel(OverlayDialogDescription description, EndGameShop shop, EndGameShopDescription shopDescription)
            : base(description)
        {
            Shop = shop;
            ShopDescription = shopDescription;
            NewItems = new EndGameShopNewItemsTracker(ShopId, shopDescription.Version);
        }
    }
}
