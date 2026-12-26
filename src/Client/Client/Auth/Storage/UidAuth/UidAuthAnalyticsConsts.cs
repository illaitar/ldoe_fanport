// PORTED_CLASS: Client.Auth.Storage.UidAuth.UidAuthAnalyticsConsts
namespace Client.Auth.Storage.UidAuth
{
    public static class UidAuthAnalyticsConsts
    {
        public static class Action
        {
            public const string BackendSelected = "backend_selected";
            public const string GetAnomaly = "get_anomaly";
            public const string SoftMigration = "soft_migration";
            public const string SaveOutcome = "save_outcome";
            public const string DeleteOutcome = "delete_outcome";
            public const string CloudGetOutcome = "cloud_get_outcome";
            public const string CloudSaveOutcome = "cloud_save_outcome";
            public const string CloudDeleteOutcome = "cloud_delete_outcome";
            public const string AutoRecovery = "auto_recovery";
        }

        public static class Backend
        {
            public const string Unknown = "unknown";
            public const string Keychain = "keychain";
            public const string BlockStore = "blockstore";
            public const string FileSystem = "filesystem";
            public const string GpgsCloud = "gpgs_cloud";
        }

        public static class BackendReason
        {
            public const string AndroidGms = "android_gms";
            public const string AndroidNoGms = "android_no_gms";
            public const string GmsCreateFailed = "gms_create_failed";
            public const string BlockStoreApiUnavailable = "blockstore_api_unavailable";
            public const string Standalone = "standalone";
            public const string DevelopBuild = "develop_build";
            public const string Ios = "ios";
        }

        public static class GetAnomaly
        {
            public const string TsTimeout = "timeout";
            public const string TsDecodeFail = "decode_fail";
        }

        public static class Migration
        {
            public const string Success = "success";
            public const string Fail = "fail";
        }

        public static class SaveOutcome
        {
            public const string PartialKeystoreOnly = "partial_keystore_only";
            public const string PartialFilesystemOnly = "partial_filesystem_only";
            public const string FullFail = "full_fail";
            public const string Timeout = "timeout";
        }

        public static class DeleteOutcome
        {
            public const string PartialKeystoreOnly = "partial_keystore_only";
            public const string PartialFilesystemOnly = "partial_filesystem_only";
            public const string FullFail = "full_fail";
            public const string Timeout = "timeout";
        }

        public static class CloudOutcome
        {
            public const string Success = "success";
            public const string Empty = "empty";
            public const string SkippedNotAuthenticated = "skipped_not_authenticated";
            public const string DeleteIssuedUnconfirmed = "delete_issued_unconfirmed";
            public const string OpenTimeout = "open_timeout";
            public const string ReadTimeout = "read_timeout";
            public const string CommitTimeout = "commit_timeout";
            public const string OpenFailed = "open_failed";
            public const string ReadFailed = "read_failed";
            public const string CommitFailed = "commit_failed";
            public const string DecodeFail = "decode_fail";
            public const string Exception = "exception";
        }

        public const string TechnicalCategory = "keystore";
        public const string AnalyticalCategory = "progress";
        public const string LastSentBackendKey = "keystore_last_sent_backend";
    }
}
