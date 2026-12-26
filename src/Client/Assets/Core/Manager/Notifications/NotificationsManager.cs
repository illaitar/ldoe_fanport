// PORTED_CLASS: Assets.Core.Manager.Notifications.NotificationsManager
#pragma warning disable 0169

namespace Assets.Core.Manager.Notifications
{
    public sealed class NotificationsManager : global::Assets.Core.Manager.Notifications.INotificationsManager
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Manager.RequestManager _requestManager;
        private readonly global::Client.Models.References.References _references;
        private readonly global::Assets.Core.Manager.IGameManagerContext _context;
        private readonly global::Assets.Core.Manager.Notifications.Firebase.IFirebaseNotificationHandler _firebaseNotificationHandler;
        private readonly global::Assets.Core.Manager.Notifications.Scheduler.INotificationsScheduler _notificationsScheduler;

        // PORTED_RVA: 0x5828308
        // PORTED_RVA: 0x5828424
        public event global::System.Action OnReceivedToken
        {
            add
            {
                _firebaseNotificationHandler.ReceiveFcmToken -= value;
                _firebaseNotificationHandler.ReceiveFcmToken += value;
            }
            remove => _firebaseNotificationHandler.ReceiveFcmToken -= value;
        }

        // PORTED_RVA: 0x5828268
        public string FcmToken => _firebaseNotificationHandler.FcmToken;

        // PORTED_RVA: 0x58284d0
        // PORTED_RVA: 0x58284d8
        public bool Enabled { get; private set; }

        // PORTED_RVA: 0x58284e0
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, string>> TestNotifications => _notificationsScheduler.TestNotifications;

        // PORTED_RVA: 0x5828580
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> NotificationsPermissionGrantedAwaiter => _notificationsScheduler.NotificationsPermissionGrantedAwaiter;

        // PORTED_RVA: 0x5828624
        public NotificationsManager(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.IGameManagerContext context, global::Assets.Core.Manager.Notifications.Scheduler.INotificationsScheduler scheduler, global::Assets.Core.Manager.Notifications.Firebase.IFirebaseNotificationHandler firebaseHandler)
        {
            _manager = manager;
            _context = context;
            _references = context.References;
            _firebaseNotificationHandler = firebaseHandler;
            _notificationsScheduler = scheduler;
            SetEnable(global::Utils.LdoePlayerPrefs.GetInt("notifications_enabled", 0) != 0);
        }

        // PORTED_RVA: 0x58288a8
        public bool CheckNotificationCategoryEnabled(string id)
        {
            string saveId = GetNotificationCategoryEnabledSaveId(id);
            if (global::Utils.LdoePlayerPrefs.HasKey(saveId))
            {
                return global::Utils.LdoePlayerPrefs.GetInt(saveId, 0) == 1;
            }

            return _references.Notifications[id].IsDefaultEnabled;
        }

        // PORTED_RVA: 0x5828a50
        public void SetNotificationCategoryEnabled(string id, bool value)
        {
            global::Utils.LdoePlayerPrefs.SetInt(GetNotificationCategoryEnabledSaveId(id), value ? 1 : 0);
            global::Utils.LdoePlayerPrefs.Save();
            if (!Enabled && value)
            {
                SetEnable(true);
            }
        }

        // PORTED_RVA: 0x5828a04
        private static string GetNotificationCategoryEnabledSaveId(string id)
        {
            return id + "_notification_enabled";
        }

        // PORTED_RVA: 0x582879c
        public void SetEnable(bool value)
        {
            Enabled = value;
            global::Utils.LdoePlayerPrefs.SetInt("notifications_enabled", value ? 1 : 0);
            global::Utils.LdoePlayerPrefs.Save();
            _notificationsScheduler.UnScheduleAll();
        }

        // PORTED_RVA: 0x5828afc
        public void OnApplicationPause(bool paused)
        {
            if (!Enabled)
            {
                return;
            }

            if (!paused)
            {
                _notificationsScheduler.UnScheduleAll();
                return;
            }

            global::System.Collections.Generic.List<global::Assets.Core.Manager.Notifications.Notification> notifications = new global::System.Collections.Generic.List<global::Assets.Core.Manager.Notifications.Notification>();
            foreach (global::Assets.Core.Manager.Notifications.INotificationDescription description in _references.Notifications.Values)
            {
                if (!description.Check(_manager))
                {
                    continue;
                }

                global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> built = description.BuildNotifications(_manager);
                if (!built.IsRight)
                {
                    continue;
                }

                foreach (global::Assets.Core.Manager.Notifications.Notification notification in built.AsRight)
                {
                    if (CheckNotificationCategoryEnabled(notification.Category))
                    {
                        notifications.Add(notification);
                    }
                }
            }

            _notificationsScheduler.Schedule(notifications);
        }

        // PORTED_RVA: 0x5829310
        public void ClearAll()
        {
            _notificationsScheduler.UnScheduleAll();
        }
    }
}
