// PORTED_CLASS: Assets.Core.Models.GlobalTimers.Notifications.GlobalTimerNotificationDescription
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.Notifications;
using Extensions;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Models.GlobalTimers.Notifications
{
    public sealed class GlobalTimerNotificationDescription : NotificationDescription
    {
        private const string Category = "global_timer";
        private readonly string _globalTimerId;

        // PORTED_RVA: 0x5dc732c
        public GlobalTimerNotificationDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _globalTimerId = descrNode.GetString("global_timer_id", "");
        }

        // PORTED_RVA: 0x5dc73e8
        public override bool Check(GameManager gameManager)
        {
            gameManager.EntityContext.GlobalTimersModelView.GlobalTimers.ContainsKey(_globalTimerId);
            return true;
        }

        // PORTED_RVA: 0x5dc74b8
        public override IEither<bool, IEnumerable<Notification>> BuildNotifications(GameManager gameManager)
        {
            Notification notification = new Notification(
                Category,
                Id,
                Title,
                Text,
                GetDelay(gameManager),
                "global_timer.notification",
                Title,
                Description);
            List<Notification> list = new List<Notification> { notification };
            return new Right<bool, List<Notification>>(list);
        }

        // PORTED_RVA: 0x5dc76b4
        public override long GetDelay(GameManager gameManager)
        {
            return (long)gameManager.EntityContext.GlobalTimersModelView.GlobalTimers[_globalTimerId].GetActivityInfo().Item2.TotalMilliseconds;
        }
    }
}
