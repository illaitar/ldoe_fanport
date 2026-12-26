// PORTED_CLASS: Assets.Core.Manager.Notifications.FuelEmptyWorkbenchesNotificationDescription
using System.Linq;
using Extensions;

namespace Assets.Core.Manager.Notifications
{
    public class FuelEmptyWorkbenchesNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private const string KeyGroup = "workbenches";
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Manager.Notifications.FuelEmptyWorkbenchNotificationDescription> _notifications =
            new global::System.Collections.Generic.List<global::Assets.Core.Manager.Notifications.FuelEmptyWorkbenchNotificationDescription>();

        // PORTED_RVA: 0x582b2f0
        public FuelEmptyWorkbenchesNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            foreach (string workbenchId in descrNode.GetStringList(KeyGroup))
            {
                _notifications.Add(new global::Assets.Core.Manager.Notifications.FuelEmptyWorkbenchNotificationDescription(workbenchId, descrNode));
            }
        }

        // PORTED_RVA: 0x582b588
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            foreach (global::Assets.Core.Manager.Notifications.FuelEmptyWorkbenchNotificationDescription notification in _notifications)
            {
                if (notification.Check(gameManager))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x582b6dc
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            return 0L;
        }

        // PORTED_RVA: 0x582b6e4
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            global::Assets.Core.Manager.Notifications.FuelEmptyWorkbenchNotificationDescription notification = _notifications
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
