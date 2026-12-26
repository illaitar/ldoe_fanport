// PORTED_CLASS: Client.Auth.Storage.UidAuth.FluentUidAuthAnalytics
using Assets.Core.Manager;
using Utils;

namespace Client.Auth.Storage.UidAuth
{
    public sealed class FluentUidAuthAnalytics : IUidAuthAnalytics, IUidAuthCloudAnalytics
    {
        private readonly AnalyticsManager _analytics;
        private string _backend = "unknown";

        // PORTED_RVA: 0x535efe8
        public FluentUidAuthAnalytics(AnalyticsManager analytics)
        {
            _analytics = analytics;
        }

        // PORTED_RVA: 0x535f05c
        public void NotifyBackendSelected(string backend, string reason)
        {
            _backend = backend;
            if (LdoePlayerPrefs.GetString("keystore_last_sent_backend", "") == backend)
            {
                return;
            }

            TrackTechnical("backend_selected", backend, reason);
            LdoePlayerPrefs.SetString("keystore_last_sent_backend", backend);
        }

        // PORTED_RVA: 0x535f200
        public void TrackGetAnomaly(string anomaly)
        {
            TrackTechnical("get_anomaly", _backend, anomaly);
        }

        // PORTED_RVA: 0x535f25c
        public void TrackSoftMigration(string result)
        {
            TrackTechnical("soft_migration", _backend, result);
        }

        // PORTED_RVA: 0x535f2b8
        public void TrackSaveOutcome(string result)
        {
            TrackTechnical("save_outcome", _backend, result);
        }

        // PORTED_RVA: 0x535f314
        public void TrackDeleteOutcome(string result)
        {
            TrackTechnical("delete_outcome", _backend, result);
        }

        // PORTED_RVA: 0x535f370
        public void TrackAutoRestore(string storeKind)
        {
            TrackAnalytical("auto_recovery", storeKind, string.Empty);
        }

        // PORTED_RVA: 0x535f468
        public void TrackCloudGetOutcome(string result)
        {
            TrackTechnical("cloud_get_outcome", "gpgs_cloud", result);
        }

        // PORTED_RVA: 0x535f4d8
        public void TrackCloudSaveOutcome(string result)
        {
            TrackTechnical("cloud_save_outcome", "gpgs_cloud", result);
        }

        // PORTED_RVA: 0x535f548
        public void TrackCloudDeleteOutcome(string result)
        {
            TrackTechnical("cloud_delete_outcome", "gpgs_cloud", result);
        }

        // PORTED_RVA: 0x535f5b8
        public string StoreKindToAnalyticsLabel(StoreKind storeKind)
        {
            return storeKind switch
            {
                StoreKind.Cloud => "gcloud",
                StoreKind.TokenStorage => "keystore",
                StoreKind.FileSystem => "filesystem",
                _ => "unknown"
            };
        }

        // PORTED_RVA: 0x535f174
        private void TrackTechnical(string action, string label, string subLabel)
        {
            _analytics.CustomTrack(true, false, "keystore", action, label, 1, subLabel, null);
        }

        // PORTED_RVA: 0x535f3dc
        private void TrackAnalytical(string action, string label, string subLabel)
        {
            _analytics.CustomTrack(true, true, "progress", action, label, 1, subLabel, null);
        }
    }
}
