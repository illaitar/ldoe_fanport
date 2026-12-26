// PORTED_CLASS: Assets.Core.Manager.Notifications.SeasonNotificationsDescription
using System.Linq;
using Extensions;

namespace Assets.Core.Manager.Notifications
{
    public class SeasonNotificationsDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private const string KeyGroup = "notifications";
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Manager.Notifications.SeasonNotificationDescription> _notifications =
            new global::System.Collections.Generic.List<global::Assets.Core.Manager.Notifications.SeasonNotificationDescription>();

        // PORTED_RVA: 0x582cafc
        public SeasonNotificationsDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            global::System.Collections.Generic.IDictionary<string, object> notificationsNode = descrNode.GetNode(KeyGroup);
            foreach (string key in notificationsNode.Keys)
            {
                _notifications.Add(new global::Assets.Core.Manager.Notifications.SeasonNotificationDescription(key, notificationsNode.GetNode(key)));
            }
        }

        // PORTED_RVA: 0x582cf9c
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            foreach (global::Assets.Core.Manager.Notifications.SeasonNotificationDescription notification in _notifications)
            {
                if (notification.Check(gameManager))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x582d0f0
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            return 0L;
        }

        // PORTED_RVA: 0x582d0f8
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            global::Assets.Core.Manager.Notifications.SeasonNotificationDescription notification = _notifications
                .Where(fuelNotification => fuelNotification.Check(gameManager))
                .OrderBy(x => x.GetDelay(gameManager))
                .FirstOrDefault();
            if (notification != null)
            {
                global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> result = notification.BuildNotifications(gameManager);
                if (result.IsRight)
                {
                    return result;
                }
            }

            return _leftNotificationBuild;
        }
    }
}
