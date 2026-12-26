// PORTED_CLASS: Client.Auth.Storage.UidAuth.IUidAuthAnalytics
namespace Client.Auth.Storage.UidAuth
{
    public interface IUidAuthAnalytics : global::Client.Auth.Storage.UidAuth.IUidAuthCloudAnalytics
    {
        void NotifyBackendSelected(string backend, string reason);
        void TrackGetAnomaly(string anomaly);
        void TrackSoftMigration(string result);
        void TrackSaveOutcome(string result);
        void TrackDeleteOutcome(string result);
        void TrackAutoRestore(string storeKind);
        string StoreKindToAnalyticsLabel(global::Client.Auth.Storage.UidAuth.StoreKind storeKind);
    }
}
