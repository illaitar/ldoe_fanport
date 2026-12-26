// PORTED_CLASS: Assets.Core.Manager.Notifications.Scheduler.INotificationsScheduler
namespace Assets.Core.Manager.Notifications.Scheduler
{
    public interface INotificationsScheduler
    {
        global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, string>> TestNotifications { get; }
        global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> NotificationsPermissionGrantedAwaiter { get; }
        void Schedule(global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.Notifications.Notification> notifications);
        void UnScheduleAll();

        // PORTED_RVA: 0x58312e4
        public static int GetCode(string id)
        {
            return global::System.Math.Abs(id.ToLower().GetHashCode());
        }
    }
}
