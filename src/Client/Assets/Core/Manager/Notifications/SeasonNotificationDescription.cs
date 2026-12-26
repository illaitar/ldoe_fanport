// PORTED_CLASS: Assets.Core.Manager.Notifications.SeasonNotificationDescription
using Extensions;

namespace Assets.Core.Manager.Notifications
{
    public class SeasonNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private readonly string _requirementId;
        private readonly string _notificationEndTsAmountId;

        // PORTED_RVA: 0x582c4f8
        public SeasonNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _requirementId = descrNode.GetString("requirement", "");
            _notificationEndTsAmountId = descrNode.GetString("end_ts_amount", "");
        }

        // PORTED_RVA: 0x582c5f4
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            return gameManager.References.Requirements[_requirementId].Requirement.Check(gameManager.Player, null);
        }

        // PORTED_RVA: 0x582c760
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            global::Assets.Core.Manager.Notifications.Notification[] notifications = new global::Assets.Core.Manager.Notifications.Notification[]
            {
                new global::Assets.Core.Manager.Notifications.Notification("season_notifications", Id, Title, Text, GetDelay(gameManager), "seasons.notification", Title, Description)
            };
            return new global::Framework.Legacy.Core.Either.Right<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>>(notifications);
        }

        // PORTED_RVA: 0x582c8c8
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            double endTs = gameManager.References.Amounts[_notificationEndTsAmountId].Amount.Generate(gameManager.Player, null);
            double remaining = global::System.Math.Max(endTs - gameManager.Player.TimeNow, 0d);
            return (long)global::System.TimeSpan.FromSeconds(remaining).TotalMilliseconds;
        }
    }
}
