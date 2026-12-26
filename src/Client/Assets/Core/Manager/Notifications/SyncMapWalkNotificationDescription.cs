// PORTED_CLASS: Assets.Core.Manager.Notifications.SyncMapWalkNotificationDescription
namespace Assets.Core.Manager.Notifications
{
    public class SyncMapWalkNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private const string Category = "map_walk";

        // PORTED_RVA: 0x5830320
        public SyncMapWalkNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5830390
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            return gameManager.SyncGameManager.Models.GlobalMapRoadsModel.PlayerRoad.TimeLeft > 0L;
        }

        // PORTED_RVA: 0x5830544
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            if (!Check(gameManager))
            {
                return _leftNotificationBuild;
            }

            global::Assets.Core.Manager.Notifications.Notification[] notifications = new global::Assets.Core.Manager.Notifications.Notification[]
            {
                new global::Assets.Core.Manager.Notifications.Notification(Category, Id, Title, Text, GetDelay(gameManager), "sync_location.reach", Title, Description)
            };
            return new global::Framework.Legacy.Core.Either.Right<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>>(notifications);
        }

        // PORTED_RVA: 0x58306f4
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            long timeLeft = gameManager.SyncGameManager.Models.GlobalMapRoadsModel.PlayerRoad.TimeLeft;
            return (long)global::System.TimeSpan.FromMilliseconds(timeLeft).TotalMilliseconds;
        }
    }
}
