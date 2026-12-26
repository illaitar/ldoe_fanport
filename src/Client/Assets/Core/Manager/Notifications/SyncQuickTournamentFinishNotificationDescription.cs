// PORTED_CLASS: Assets.Core.Manager.Notifications.SyncQuickTournamentFinishNotificationDescription
namespace Assets.Core.Manager.Notifications
{
    public class SyncQuickTournamentFinishNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private const string Category = "challenges";

        // PORTED_RVA: 0x5830904
        public SyncQuickTournamentFinishNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5830974
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            long restartTs = gameManager.SyncGameManager.Models.RestartTimeModel.RestartTs;
            long tournamentEndTs = gameManager.SyncGameManager.Models.QuickRatingModel.TournamentEndTs;
            long duration = gameManager.SyncGameManager.UserEntityContext.References.Get<global::Models.Model.QuickRatingDescription.IQuickRatingDescription>("quick_ratings")["0"].Duration;
            if (!gameManager.SyncGameManager.Models.QuickRatingModel.IsPlayStage)
            {
                return false;
            }

            return tournamentEndTs <= restartTs || restartTs <= tournamentEndTs - duration;
        }

        // PORTED_RVA: 0x5830ee4
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            if (!Check(gameManager))
            {
                return _leftNotificationBuild;
            }

            global::Assets.Core.Manager.Notifications.Notification[] notifications = new global::Assets.Core.Manager.Notifications.Notification[]
            {
                new global::Assets.Core.Manager.Notifications.Notification(Category, Id, Title, Text, GetDelay(gameManager), "location.reach", "android_ntf_channels_challenges_category", Description)
            };
            return new global::Framework.Legacy.Core.Either.Right<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>>(notifications);
        }

        // PORTED_RVA: 0x58310a8
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            double now = gameManager.SyncGameManager.UserNow.Get;
            long tournamentEndTs = gameManager.SyncGameManager.Models.QuickRatingModel.TournamentEndTs;
            return (long)global::System.TimeSpan.FromMilliseconds(tournamentEndTs - now).TotalMilliseconds;
        }
    }
}
