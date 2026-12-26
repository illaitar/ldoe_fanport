// PORTED_CLASS: Assets.Core.Manager.Notifications.Firebase.FirebaseNotificationHandler
namespace Assets.Core.Manager.Notifications.Firebase
{
    public class FirebaseNotificationHandler : global::Assets.Core.Manager.Notifications.Firebase.IFirebaseNotificationHandler
    {
        // PORTED_RVA: 0x583314c
        // PORTED_RVA: 0x58331e8
        public event global::System.Action ReceiveFcmToken = delegate { };

        // PORTED_RVA: 0x583313c
        // PORTED_RVA: 0x5833144
        public string FcmToken { get; private set; }

        // PORTED_RVA: 0x5833284
        public FirebaseNotificationHandler()
        {
            FcmToken = global::Utils.LdoePlayerPrefs.GetString("fcm_token", string.Empty);
            global::Firebase.Messaging.FirebaseMessaging.TokenReceived += FirebaseMessagingOnTokenReceived;
        }

        // PORTED_RVA: 0x5833440
        private void FirebaseMessagingOnTokenReceived(object sender, global::Firebase.Messaging.TokenReceivedEventArgs eventArgs)
        {
            string token = eventArgs.Token;
            if (!string.IsNullOrEmpty(token))
            {
                SetFcmToken(token);
                global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerUninstallModule.UpdateFcmToken(token);
                ReceiveFcmToken?.Invoke();
            }
        }

        // PORTED_RVA: 0x58334ac
        private void SetFcmToken(string token)
        {
            FcmToken = token;
            global::Utils.LdoePlayerPrefs.SetString("fcm_token", FcmToken);
            global::Utils.LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x5833544
        public void Dispose()
        {
            global::Firebase.Messaging.FirebaseMessaging.TokenReceived -= FirebaseMessagingOnTokenReceived;
        }
    }
}
