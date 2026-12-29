// PORTED_CLASS: Assets.Core.Manager.Notifications.Scheduler.MobileNotificationsScheduler
namespace Assets.Core.Manager.Notifications.Scheduler
{
    public sealed class MobileNotificationsScheduler : global::Assets.Core.Manager.Notifications.Scheduler.INotificationsScheduler
    {
        [global::System.Serializable]
        private sealed class AndroidNotificationBatch
        {
            public global::Assets.Core.Manager.Notifications.Scheduler.MobileNotificationsScheduler.AndroidNotificationData[] Notifications;

            // PORTED_RVA: 0x5831ea8
            public AndroidNotificationBatch()
            {
            }
        }

        [global::System.Serializable]
        private struct AndroidNotificationData
        {
            public string Title;
            public string Text;
            public string ChannelId;
            public string ChannelName;
            public string ChannelDescription;
            public long FireTime;
        }

        private global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> _permissionGrantedAwaiter;
        private static global::UnityEngine.AndroidJavaClass _androidScheduler;

        // PORTED_RVA: 0x5831368
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, string>> TestNotifications { get; } =
            new global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, string>>();

        // PORTED_RVA: 0x5831370
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> NotificationsPermissionGrantedAwaiter =>
            _permissionGrantedAwaiter ?? (_permissionGrantedAwaiter = RequestPermissionByTimeoutAsync());

        // PORTED_RVA: 0x5831460
        public MobileNotificationsScheduler()
        {
            if (global::UnityEngine.Application.platform != global::UnityEngine.RuntimePlatform.Android)
            {
                global::Framework.Legacy.Core.Awaiter.Awaiter<bool> denied = new global::Framework.Legacy.Core.Awaiter.Awaiter<bool>();
                denied.Complete(false);
                _permissionGrantedAwaiter = denied;
                return;
            }

            global::Unity.Notifications.NotificationCenterArgs args = global::Unity.Notifications.NotificationCenterArgs.Default;
            args.AndroidChannelId = "default";
            global::Unity.Notifications.NotificationCenter.Initialize(args);

            if (_androidScheduler == null)
            {
                _androidScheduler = new global::UnityEngine.AndroidJavaClass("com.unity.androidnotifications.LdoeNotificationScheduler");
            }

            using (global::UnityEngine.AndroidJavaClass unityPlayer = new global::UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (global::UnityEngine.AndroidJavaObject currentActivity = unityPlayer.GetStatic<global::UnityEngine.AndroidJavaObject>("currentActivity"))
            {
                _androidScheduler.CallStatic("initialize", currentActivity);
            }

            _permissionGrantedAwaiter = RequestPermissionByTimeoutAsync();
        }

        // PORTED_RVA: 0x58318dc
        private static async global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> RequestPermissionGrantedAsync()
        {
            global::Unity.Notifications.NotificationsPermissionRequest request = global::Unity.Notifications.NotificationCenter.RequestPermission();
            while (request.keepWaiting)
            {
                await global::System.Threading.Tasks.Task.Yield();
            }

            return request.Status == global::Unity.Notifications.NotificationsPermissionStatus.Granted;
        }

        // PORTED_RVA: 0x58313ac
        private static async global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> RequestPermissionByTimeoutAsync()
        {
            global::Framework.Legacy.Core.Either.IEither<global::Models.Unit.Unit, bool> result = await global::Assets.Core.Extensions.AsyncExtensions.WithTimeoutByFrames(
                RequestPermissionGrantedAsync(),
                global::System.TimeSpan.FromSeconds(30d));
            return result.IsRight && result.AsRight;
        }

        // PORTED_RVA: 0x5831990
        public void Schedule(global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.Notifications.Notification> notifications)
        {
            if (notifications.Count == 0)
            {
                return;
            }

            if (_permissionGrantedAwaiter == null || !_permissionGrantedAwaiter.IsCompleted || !_permissionGrantedAwaiter.GetResult())
            {
                return;
            }

            long nowMs = global::System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            AndroidNotificationBatch batch = new AndroidNotificationBatch
            {
                Notifications = new AndroidNotificationData[notifications.Count]
            };

            for (int i = 0; i < notifications.Count; i++)
            {
                global::Assets.Core.Manager.Notifications.Notification notification = notifications[i];
                batch.Notifications[i] = new AndroidNotificationData
                {
                    Title = notification.Title,
                    Text = notification.Text,
                    ChannelId = notification.ChannelId,
                    ChannelName = notification.ChannelName,
                    ChannelDescription = notification.ChannelDescription,
                    FireTime = nowMs + notification.Delay
                };
            }

            _androidScheduler.CallStatic("schedule", global::UnityEngine.JsonUtility.ToJson(batch));
        }

        // PORTED_RVA: 0x5831eb0
        public void UnScheduleAll()
        {
            if (_androidScheduler == null)
            {
                return;
            }
            _androidScheduler.CallStatic("cancelAll");
        }
    }
}
