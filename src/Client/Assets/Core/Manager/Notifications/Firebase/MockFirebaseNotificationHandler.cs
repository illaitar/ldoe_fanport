// PORTED_CLASS: Assets.Core.Manager.Notifications.Firebase.MockFirebaseNotificationHandler
#pragma warning disable 0067

namespace Assets.Core.Manager.Notifications.Firebase
{
    public class MockFirebaseNotificationHandler : global::Assets.Core.Manager.Notifications.Firebase.IFirebaseNotificationHandler
    {
        // PORTED_RVA: 0x5833640
        // PORTED_RVA: 0x58336dc
        public event global::System.Action ReceiveFcmToken;

        // PORTED_RVA: 0x5833638
        public string FcmToken { get; }

        // PORTED_RVA: 0x5833778
        public void Dispose()
        {
        }

        // PORTED_RVA: 0x583377c
        public MockFirebaseNotificationHandler()
        {
        }
    }
}
