// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopCardInfoDialogModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopCardInfoDialogModel : DialogModel
    {
        public const string DialogId = "end_game_shop_card_info";
        public const string SlotParam = "slot_model";
        public const string PaymentParam = "payment";

        // PORTED_RVA: 0x4d5745c
        public EndGameShopItem Slot { get; }

        // PORTED_RVA: 0x4d57464
        public IPayment Payment { get; }

        // PORTED_RVA: 0x4d5746c
        public EndGameShop Shop { get; }

        // PORTED_RVA: 0x4d57474
        public EndGameShopDescription ShopDescription { get; }

        // PORTED_RVA: 0x4d5747c
        public EndGameShopCardInfoDialogModel(OverlayDialogDescription description, EndGameShopItem slot, IPayment payment, EndGameShop shop, EndGameShopDescription shopDescription)
            : base(description)
        {
            Slot = slot;
            Payment = payment;
            Shop = shop;
            ShopDescription = shopDescription;
        }
    }
}
