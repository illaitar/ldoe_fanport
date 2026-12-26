// PORTED_CLASS: Assets.Core.Manager.Notifications.ChallengesNotificationDescription
namespace Assets.Core.Manager.Notifications
{
    public class ChallengesNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private const string Category = "challenges";
        private double _ts;
        private string _name;

        // PORTED_RVA: 0x5829970
        public ChallengesNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58299dc
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            global::Assets.Core.Models.Challenges.SingleChallenges challenges = gameManager.Player.SingleChallenges;
            if (challenges.State == global::Assets.Core.Models.Challenges.SingleChallengesStates.Process && challenges.Challenge.PlayerPlace == 0)
            {
                _ts = challenges.Challenge.GetRatingDownTs(out _name);
                return _ts > 0d;
            }

            return false;
        }

        // PORTED_RVA: 0x5829a48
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

        // PORTED_RVA: 0x5829c0c
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            return (long)global::System.TimeSpan.FromSeconds(_ts - gameManager.Player.TimeNow).TotalMilliseconds;
        }
    }
}
