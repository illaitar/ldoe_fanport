// PORTED_CLASS: Client.Auth.Storage.UidAuth.EmptyUidAuthAnalytics
namespace Client.Auth.Storage.UidAuth
{
    public sealed class EmptyUidAuthAnalytics : IUidAuthAnalytics, IUidAuthCloudAnalytics
    {
        private static EmptyUidAuthAnalytics _instance;

        // PORTED_RVA: 0x5359958
        public static EmptyUidAuthAnalytics Instance => _instance ??= new EmptyUidAuthAnalytics();

        // PORTED_RVA: 0x535e440
        public EmptyUidAuthAnalytics()
        {
        }

        // PORTED_RVA: 0x535e448
        public void NotifyBackendSelected(string backend, string reason)
        {
        }

        // PORTED_RVA: 0x535e44c
        public void TrackGetAnomaly(string anomaly)
        {
        }

        // PORTED_RVA: 0x535e450
        public void TrackSoftMigration(string result)
        {
        }

        // PORTED_RVA: 0x535e454
        public void TrackSaveOutcome(string result)
        {
        }

        // PORTED_RVA: 0x535e458
        public void TrackDeleteOutcome(string result)
        {
        }

        // PORTED_RVA: 0x535e45c
        public void TrackAutoRestore(string storeKind)
        {
        }

        // PORTED_RVA: 0x535e460
        public void TrackCloudGetOutcome(string result)
        {
        }

        // PORTED_RVA: 0x535e464
        public void TrackCloudSaveOutcome(string result)
        {
        }

        // PORTED_RVA: 0x535e468
        public void TrackCloudDeleteOutcome(string result)
        {
        }

        // PORTED_RVA: 0x535e46c
        public string StoreKindToAnalyticsLabel(StoreKind storeKind)
        {
            return "empty";
        }
    }
}
