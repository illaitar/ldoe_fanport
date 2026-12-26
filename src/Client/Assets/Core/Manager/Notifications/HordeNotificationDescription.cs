// PORTED_CLASS: Assets.Core.Manager.Notifications.HordeNotificationDescription
namespace Assets.Core.Manager.Notifications
{
    public class HordeNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private const string Category = "horde_siege";
        private const string MapKey = "horde";
        private const string TrapKey = "furniture_wiretrap";

        // PORTED_RVA: 0x582b984
        public HordeNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x582b9f4
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            global::Assets.Core.Models.Users.LocationModel home = gameManager.LocationsManager.GetLocation("home", 0);
            if (home == null)
            {
                return false;
            }

            int count = home.BuilderModel.Furnitures.CountFurniture(gameManager.References.BuilderFurnitures[TrapKey]);
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.IGlobalMapEvent hordeEvent = gameManager.Player.GlobalMapMovement.Events[MapKey];
            return count > 0 && hordeEvent.Ts > gameManager.Player.TimeNow;
        }

        // PORTED_RVA: 0x582bd04
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            if (!Check(gameManager))
            {
                return _leftNotificationBuild;
            }

            global::Assets.Core.Manager.Notifications.Notification[] notifications = new global::Assets.Core.Manager.Notifications.Notification[]
            {
                new global::Assets.Core.Manager.Notifications.Notification(Category, Id, Title, Text, GetDelay(gameManager), "base.horde", "android_ntf_channels_horde_category", Description)
            };
            return new global::Framework.Legacy.Core.Either.Right<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>>(notifications);
        }

        // PORTED_RVA: 0x582bec8
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            double ts = gameManager.Player.GlobalMapMovement.Events[MapKey].Ts;
            return (long)global::System.TimeSpan.FromSeconds(ts - gameManager.Player.TimeNow).TotalMilliseconds;
        }
    }
}
