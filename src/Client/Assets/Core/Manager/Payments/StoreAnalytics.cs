// PORTED_CLASS: Assets.Core.Manager.Payments.StoreAnalytics
namespace Assets.Core.Manager.Payments
{
    public class StoreAnalytics : IStoreAnalytics
    {
        private const string Category = "market_2";

        private readonly GameManager _gameManager;

        // PORTED_RVA: 0x580892c
        public StoreAnalytics(GameManager gameManager)
        {
            _gameManager = gameManager;
        }

        // PORTED_RVA: 0x580895c
        public void Log(string action, string label, string productId, int value = 1)
        {
            if (PlatformRewardAnalytics.GetRewardId(_gameManager, productId) == null)
            {
                _gameManager.AnalyticsManager.CustomTrack(true, true, Category, action, label, value, productId, null);
            }
        }

        // PORTED_RVA: 0x5808a0c
        public void LogError(string label, string productId)
        {
            string rewardId = PlatformRewardAnalytics.GetRewardId(_gameManager, productId);
            if (rewardId == null)
            {
                _gameManager.AnalyticsManager.CustomTrack(true, true, Category, "error", label, 1, productId, null);
                return;
            }
            _gameManager.AnalyticsManager.CustomTrack(true, true, "platform_reward", "send_error", rewardId, 1, label, null);
        }
    }
}
