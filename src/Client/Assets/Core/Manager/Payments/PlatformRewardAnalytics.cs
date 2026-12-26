// PORTED_CLASS: Assets.Core.Manager.Payments.PlatformRewardAnalytics
using System.Linq;
using Assets.Core.Models.Actions;
using Models.Model.Transaction;

namespace Assets.Core.Manager.Payments
{
    public static class PlatformRewardAnalytics
    {
        // PORTED_RVA: 0x5807b70
        // PORTED_RVA: 0x5807db4
        // PORTED_RVA: 0x5807e4c
        public static string GetRewardId(GameManager manager, string productOrActionId)
        {
            if (manager == null)
            {
                return null;
            }
            if (manager.Context == null || manager.Context.References == null)
            {
                return null;
            }
            if (string.IsNullOrEmpty(productOrActionId))
            {
                return null;
            }
            if (manager.References.ShopActionDescriptions.TryGetValue(productOrActionId, out global::Assets.Core.Models.Actions.ShopActionDescription shopAction)
                && shopAction.IsGooglePlayReward)
            {
                return shopAction.Id;
            }
            IStoreProductDescription storeProduct = manager.References.StoreProducts.FirstOrDefault(item => item.Id == productOrActionId);
            if (storeProduct == null)
            {
                return null;
            }
            if (manager.References.ShopActionDescriptions.TryGetValue(storeProduct.DefaultShopActionId, out shopAction)
                && shopAction.IsGooglePlayReward)
            {
                return shopAction.Id;
            }
            return null;
        }

        // PORTED_RVA: 0x5807dbc
        public static void Send(GameManager manager, string action, string rewardId, string error = "")
        {
            manager.AnalyticsManager.CustomTrack(true, true, "platform_reward", action, rewardId, 1, error, null);
        }
    }
}
