namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class InitNotificationsStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "init_notifications_step";
        public override string StepDescription => "Инициализируем системные нотификации";

        public InitNotificationsStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            NotificationsManagerInit();
            CallCompleted();
        }

        private void NotificationsManagerInit()
        {
            global::Assets.Core.Manager.Notifications.Firebase.IFirebaseNotificationHandler firebaseHandler = CreateFirebaseNotificationHandler();
            global::Assets.Core.Manager.Notifications.Scheduler.INotificationsScheduler scheduler = CreateNotificationsHandler();
            _context.NotificationsManager = new global::Assets.Core.Manager.Notifications.NotificationsManager(_manager, _context, scheduler, firebaseHandler);
        }

        private static global::Assets.Core.Manager.Notifications.Firebase.IFirebaseNotificationHandler CreateFirebaseNotificationHandler()
        {
            if (global::Assets.Core.Any.Platform.CurrentAndroid == global::Assets.Core.Any.Platform.Android.Google
                || global::Assets.Core.Any.Platform.CurrentMobile == global::Assets.Core.Any.Platform.Mobile.Ios)
            {
                return new global::Assets.Core.Manager.Notifications.Firebase.FirebaseNotificationHandler();
            }

            return new global::Assets.Core.Manager.Notifications.Firebase.MockFirebaseNotificationHandler();
        }

        private static global::Assets.Core.Manager.Notifications.Scheduler.INotificationsScheduler CreateNotificationsHandler()
        {
            if (global::Assets.Core.Any.Platform.CurrentBuild == global::Assets.Core.Any.Platform.Build.Develop
                && global::Utils.Options.MockNotification)
            {
                return new global::Assets.Core.Manager.Notifications.Scheduler.MockNotificationsScheduler();
            }

            return new global::Assets.Core.Manager.Notifications.Scheduler.MobileNotificationsScheduler();
        }
    }
}
