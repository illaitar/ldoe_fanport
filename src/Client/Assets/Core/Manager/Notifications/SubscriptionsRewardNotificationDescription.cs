// PORTED_CLASS: Assets.Core.Manager.Notifications.SubscriptionsRewardNotificationDescription
using Extensions;

namespace Assets.Core.Manager.Notifications
{
    public class SubscriptionsRewardNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private readonly long _intervalBeforeRewardExpire;
        private const string Category = "subscriptions_reward";

        // PORTED_RVA: 0x582fcfc
        public SubscriptionsRewardNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _intervalBeforeRewardExpire = descrNode.GetLong("interval_before_reward_expire", 0L);
        }

        // PORTED_RVA: 0x582fd9c
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            global::Assets.Core.Models.Subscriptions.SubscriptionsModel subscriptions = gameManager.Player.SubscriptionsModel;
            global::System.TimeSpan remaining = gameManager.EntityContext.GlobalTimersModelView.GlobalTimers[subscriptions.Description.GlobalTimerId].GetActivityInfo().Item2;
            return subscriptions.GetAvailableToClaimCount() > 0 && remaining.TotalMilliseconds > _intervalBeforeRewardExpire;
        }

        // PORTED_RVA: 0x582ff8c
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            if (!Check(gameManager))
            {
                return _leftNotificationBuild;
            }

            global::Assets.Core.Manager.Notifications.Notification[] notifications = new global::Assets.Core.Manager.Notifications.Notification[]
            {
                new global::Assets.Core.Manager.Notifications.Notification(Category, Id, Title, Text, GetDelay(gameManager), "subscriptions.rewards", "subscriptions_window_shop_name", Description)
            };
            return new global::Framework.Legacy.Core.Either.Right<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>>(notifications);
        }

        // PORTED_RVA: 0x5830150
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            string timerId = gameManager.Player.SubscriptionsModel.Description.GlobalTimerId;
            global::System.TimeSpan remaining = gameManager.EntityContext.GlobalTimersModelView.GlobalTimers[timerId].GetActivityInfo().Item2;
            return (long)remaining.TotalMilliseconds - _intervalBeforeRewardExpire;
        }
    }
}
