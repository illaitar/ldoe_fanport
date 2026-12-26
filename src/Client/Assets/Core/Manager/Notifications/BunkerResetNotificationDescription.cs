// PORTED_CLASS: Assets.Core.Manager.Notifications.BunkerResetNotificationDescription
namespace Assets.Core.Manager.Notifications
{
    public class BunkerResetNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private const string Category = "bunker";

        // PORTED_RVA: 0x58293b4
        public BunkerResetNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5829420
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            foreach (global::Assets.Core.Models.CodeLocations.CodeLocation location in gameManager.Player.GlobalMapMovement.CodeLocationsCollection.Dictionary.Values)
            {
                if (location.CheckUnlocked())
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x582959c
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            if (!Check(gameManager))
            {
                return _leftNotificationBuild;
            }

            global::Assets.Core.Manager.Notifications.Notification[] notifications = new global::Assets.Core.Manager.Notifications.Notification[]
            {
                new global::Assets.Core.Manager.Notifications.Notification(Category, Id, Title, Text, GetDelay(gameManager), "bunker.reset", "android_ntf_channels_bunker_reset_category", Description)
            };
            return new global::Framework.Legacy.Core.Either.Right<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>>(notifications);
        }

        // PORTED_RVA: 0x5829760
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            double minTime = double.PositiveInfinity;
            foreach (global::Assets.Core.Models.CodeLocations.CodeLocation location in gameManager.Player.GlobalMapMovement.CodeLocationsCollection.Dictionary.Values)
            {
                double unlockedTime = location.GetUnlockedTime();
                if (unlockedTime < minTime)
                {
                    minTime = unlockedTime;
                }
            }

            return (long)global::System.TimeSpan.FromSeconds(minTime - gameManager.Player.TimeNow).TotalMilliseconds;
        }
    }
}
