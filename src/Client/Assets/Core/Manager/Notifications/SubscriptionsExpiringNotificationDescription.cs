// PORTED_CLASS: Assets.Core.Manager.Notifications.SubscriptionsExpiringNotificationDescription
#pragma warning disable 0169
using System.Linq;
using Extensions;

namespace Assets.Core.Manager.Notifications
{
    public class SubscriptionsExpiringNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private readonly long _intervalBeforeRewardExpire;
        private readonly long _bigIntervalBeforeSubscriptionExpire;
        private readonly long _smallIntervalBeforeSubscriptionExpire;
        private const string Category = "subscriptions_expiring";

        // PORTED_RVA: 0x582e950
        public SubscriptionsExpiringNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _bigIntervalBeforeSubscriptionExpire = descrNode.GetLong("big_interval_before_subscription_expire", 0L);
            _smallIntervalBeforeSubscriptionExpire = descrNode.GetLong("small_interval_before_subscription_expire", 0L);
        }

        // PORTED_RVA: 0x582ea1c
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            return gameManager.Player.SubscriptionsModel.Subscriptions.Values.Any(
                subscription => subscription.ExpireTs - gameManager.TsNow.NowMilliseconds > _smallIntervalBeforeSubscriptionExpire);
        }

        // PORTED_RVA: 0x582ebb0
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            if (!Check(gameManager))
            {
                return _leftNotificationBuild;
            }

            global::System.Collections.Generic.List<global::Assets.Core.Manager.Notifications.Notification> notifications = new global::System.Collections.Generic.List<global::Assets.Core.Manager.Notifications.Notification>();
            global::System.Collections.Generic.HashSet<long> usedDelays = new global::System.Collections.Generic.HashSet<long>();
            foreach (global::Assets.Core.Models.Subscriptions.IClientSubscriptionItem subscription in gameManager.Player.SubscriptionsModel.Subscriptions.Values)
            {
                long smallDelay = GetSmallDelay(gameManager, subscription.Description.Id);
                long bigDelay = GetBigDelay(gameManager, subscription.Description.Id);
                if (!usedDelays.Contains(smallDelay) && subscription.ExpireTs - gameManager.TsNow.NowMilliseconds > _smallIntervalBeforeSubscriptionExpire)
                {
                    usedDelays.Add(smallDelay);
                    notifications.Add(new global::Assets.Core.Manager.Notifications.Notification(
                        Category,
                        subscription.Description.Id + "_small_interval",
                        Title,
                        Text,
                        smallDelay,
                        "subscriptions.expiring",
                        "subscriptions_window_shop_name",
                        Description));
                }

                if (!usedDelays.Contains(bigDelay) && subscription.ExpireTs - gameManager.TsNow.NowMilliseconds > _bigIntervalBeforeSubscriptionExpire)
                {
                    usedDelays.Add(bigDelay);
                    notifications.Add(new global::Assets.Core.Manager.Notifications.Notification(
                        Category,
                        subscription.Description.Id + "_big_interval",
                        Title,
                        Text,
                        bigDelay,
                        "subscriptions.expiring",
                        "subscriptions_window_shop_name",
                        Description));
                }
            }

            return new global::Framework.Legacy.Core.Either.Right<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>>(notifications);
        }

        // PORTED_RVA: 0x582f958
        private long GetBigDelay(global::Assets.Core.Manager.GameManager gameManager, string id)
        {
            long expireTs = gameManager.Player.SubscriptionsModel.Subscriptions[id].ExpireTs;
            long nowMs = gameManager.Player.TsNow.NowMilliseconds;
            return (long)global::System.TimeSpan.FromMilliseconds(expireTs - _bigIntervalBeforeSubscriptionExpire - nowMs).TotalMilliseconds;
        }

        // PORTED_RVA: 0x582f70c
        private long GetSmallDelay(global::Assets.Core.Manager.GameManager gameManager, string id)
        {
            long expireTs = gameManager.Player.SubscriptionsModel.Subscriptions[id].ExpireTs;
            long nowMs = gameManager.Player.TsNow.NowMilliseconds;
            return (long)global::System.TimeSpan.FromMilliseconds(expireTs - _smallIntervalBeforeSubscriptionExpire - nowMs).TotalMilliseconds;
        }

        // PORTED_RVA: 0x582fba4
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            return 0L;
        }
    }
}
