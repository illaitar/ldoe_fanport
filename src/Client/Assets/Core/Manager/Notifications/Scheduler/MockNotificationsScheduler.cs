// PORTED_CLASS: Assets.Core.Manager.Notifications.Scheduler.MockNotificationsScheduler
namespace Assets.Core.Manager.Notifications.Scheduler
{
    public class MockNotificationsScheduler : global::Assets.Core.Manager.Notifications.Scheduler.INotificationsScheduler
    {
        // PORTED_RVA: 0x58327b0
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, string>> TestNotifications { get; } =
            new global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, string>>();

        // PORTED_RVA: 0x58327b8
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> NotificationsPermissionGrantedAwaiter { get; } = StartAuthorization();

        // PORTED_RVA: 0x58327c0
        private static async global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> StartAuthorization()
        {
            await global::System.Threading.Tasks.Task.Delay(200);
            return true;
        }

        // PORTED_RVA: 0x5832874
        public void Schedule(global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.Notifications.Notification> notifications)
        {
            foreach (global::Assets.Core.Manager.Notifications.Notification notification in notifications)
            {
                Schedule(notification);
            }
        }

        // PORTED_RVA: 0x5832b40
        private void Schedule(global::Assets.Core.Manager.Notifications.Notification notification)
        {
            global::System.Collections.Generic.Dictionary<string, string> entry = new global::System.Collections.Generic.Dictionary<string, string>();
            global::System.DateTime fireTime = global::System.DateTime.Now.AddMilliseconds(notification.Delay);
            entry.Add("id", notification.Id);
            entry.Add("hashId", global::Assets.Core.Manager.Notifications.Scheduler.INotificationsScheduler.GetCode(notification.Id).ToString());
            entry.Add("time", fireTime.ToString(global::System.Globalization.CultureInfo.InvariantCulture));
            entry.Add("title", notification.Title);
            entry.Add("message", notification.Text);
            TestNotifications.Add(entry);
        }

        // PORTED_RVA: 0x5832dcc
        public void UnScheduleAll()
        {
            TestNotifications.Clear();
        }

        // PORTED_RVA: 0x5832e3c
        public MockNotificationsScheduler()
        {
        }
    }
}
