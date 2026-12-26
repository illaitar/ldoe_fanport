// PORTED_CLASS: Client.Helpers.OfferHelper
namespace Client.Helpers
{
    public static class OfferHelper
    {
        // PORTED_RVA: 0x4eba398
        public static bool ThereIsAvailableShopPack(global::Assets.Core.Manager.GameManager manager, string shopPackId)
        {
            return ThereIsAvailableShopPack(manager.References, manager.Player, manager.EntityContext.Arguments, shopPackId);
        }

        // PORTED_RVA: 0x4eba408
        public static bool ThereIsAvailableShopPack(global::Client.Models.References.References references, global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Arguments.IArguments arguments, string shopPackId)
        {
            if (references.ShopPacks.TryGetValue(shopPackId, out global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescriptionBase packBase)
                && packBase is global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescription packDescription)
            {
                global::Assets.Core.Game.Shop.Views.Payment.PaymentDescription actualPayment = packDescription.PaymentDescription.GetActualPaymentDescription(player);
                if (actualPayment is global::Assets.Core.Game.Shop.Views.Payment.OfferPaymentDescription offerPayment)
                {
                    return offerPayment.Requirement.Check(player, arguments);
                }

                return true;
            }

            return false;
        }
    }
}
