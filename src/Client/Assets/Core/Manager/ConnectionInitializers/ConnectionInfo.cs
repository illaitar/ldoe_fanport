using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager.IAPManagers.OPS;
using Client.Auth.KefirId;
using Client.Auth.Service;
using Extensions;
using Framework.Legacy.Core.Value;
using UnityEngine;
using Utils;

namespace Assets.Core.Manager.ConnectionInitializers
{
    public class ConnectionInfo
    {
        private static readonly bool CloudSaveAuthFeatureEnabled = true;
        private IDictionary<string, object> _streamButtonSettings;

        public float LagTs { get; private set; }
        public DictionaryValue HostParams { get; private set; }
        public List<string> ReferenceUrls { get; private set; }
        public List<string> SyncReferenceUrls { get; private set; }
        public float LoadReferencesTimeOut { get; private set; }
        public List<string> SocketUrls { get; private set; }
        public string RaidLocationsUrl { get; private set; }
        public float WaitSaveTime { get; private set; } = 2.7f;
        public bool AdsEnabled { get; private set; }
        public string PackageId { get; private set; }
        public bool PackageFail { get; private set; }
        public bool VersionFail { get; private set; }
        public string VersionSync { get; private set; }
        public bool CheckReferenceVersion { get; private set; }
        public bool EnableStatistcs { get; private set; }
        public string SingleReferencesChecksum { get; private set; }
        public string SyncReferencesChecksum { get; private set; }
        public bool ShowPatchNote { get; private set; }
        public bool ShowPatchNoteForce { get; private set; }
        public string PatchNoteUrl { get; private set; }
        public bool UdpChecksumEnabled { get; private set; }
        public bool IsAlphaVersion { get; private set; }
        public bool EnableNewsButton { get; private set; }
        public bool SendConnectionStatistics { get; private set; } = true;
        public bool UseParserIgnoreRules { get; private set; }
        public bool UseNetworkLogs { get; private set; }
        public bool ShowLoadingInfo { get; private set; }
        public int ConnectingTimeout { get; private set; }
        public int DnsResolveTimeout { get; private set; }
        public bool UseTcpInsteadUdp { get; private set; }
        public bool SaveTargetFpsBetweenSessions { get; private set; }
        public ConnectionInfoStoreReplacementSettings StoreReplacementSettings { get; private set; }
        public OpsUrls OpsUrls { get; private set; }
        public KefirIdSettings KefirIdSettings { get; private set; }
        public ValueTuple<string, bool, float, float> GoogleGroupingAPI { get; private set; }
        public string FluentAnalyticsUrl { get; private set; }
        public bool FluentAnalyticsEnable { get; private set; }
        public List<string> MaintenancePlatforms { get; set; }
        public bool InventoryAnalyticsEnable { get; private set; }
        public bool Force30Fps { get; private set; }
        public bool RustoreTwoStepPayment { get; private set; }
        public bool EnableTokenStorageAuth { get; private set; }
        public bool EnableCloudSaveAuth { get; private set; }
        public AuthServiceSettings AuthServiceSettings { get; private set; }
        public bool EnableAuthServiceMock { get; private set; }
        public List<string> UdpProxyUrls { get; private set; }
        public float HttpDefaultTimeoutSeconds { get; private set; }
        public HuaweiMigrationSettings HuaweiMigrationSettings { get; private set; }

        public ConnectionInfo(IDictionary<string, object> versionNode, int defaultTimeout, string platform)
        {
            IDictionary<string, object> platformOverrides = versionNode.TryGetNode("platform_overrides").TryGetNode(platform);
            IDictionary<string, object> merged = ApplyPlatformOverrides(versionNode, platformOverrides);
            FillInfo(merged, defaultTimeout);
        }

        private IDictionary<string, object> ApplyPlatformOverrides(IDictionary<string, object> versionNode, IDictionary<string, object> overrides)
        {
            Dictionary<string, object> result = new Dictionary<string, object>(versionNode);
            foreach (KeyValuePair<string, object> pair in overrides)
            {
                result[pair.Key] = pair.Value;
            }
            return result;
        }

        private void FillInfo(IDictionary<string, object> versionNode, int defaultTimeout)
        {
            ReferenceUrls = versionNode.GetStringList("reference_urls");
            SyncReferenceUrls = versionNode.GetStringList("sync_reference_urls");
            LoadReferencesTimeOut = versionNode.GetFloat("load_references_time_out", 60f);
            SocketUrls = GetSocketUrls(versionNode);

            List<string> raidUrls = versionNode.GetStringList("raid_locations_url");
            if (raidUrls.Count != 0)
            {
                RaidLocationsUrl = raidUrls[UnityEngine.Random.Range(0, raidUrls.Count)];
            }

            WaitSaveTime = versionNode.GetFloat("wait_save_time", 2.7f);

            List<int> adsLangs = versionNode.GetIntList(GetAdsLang());
            AdsEnabled = adsLangs.Count == 0 || adsLangs.Contains((int)Application.systemLanguage);

            PackageId = GetPackageId(versionNode);
            string versionCode = versionNode.GetString("version_code", "");
            PackageFail = !string.IsNullOrEmpty(PackageId) && PackageId != Application.identifier;
            VersionFail = !string.IsNullOrEmpty(versionCode) && versionCode != Application.version;

            VersionSync = versionNode.GetString("version_sync", "");
            CheckReferenceVersion = versionNode.GetBool("check_reference_version", true);
            SingleReferencesChecksum = versionNode.GetString("reference_checksum", "");
            SyncReferencesChecksum = versionNode.GetString("sync_reference_checksum", "");
            EnableStatistcs = versionNode.GetBool("statistics", false);
            ShowPatchNote = versionNode.GetBool("show_patch_note", true);
            ShowPatchNoteForce = versionNode.GetBool("show_patch_note_force", false);
            PatchNoteUrl = versionNode.GetString("patch_note_url", "");
            EnableNewsButton = versionNode.GetBool("enable_news_button", false);
            SendConnectionStatistics = versionNode.GetBool("send_connection_statistics", true);
            UseNetworkLogs = versionNode.GetBool("use_network_logs", false);
            ConnectingTimeout = versionNode.GetInt("connecting_timeout", 30000);
            DnsResolveTimeout = versionNode.GetInt("dns_resolve_timeout", 3000);
            ShowLoadingInfo = versionNode.GetBool("show_loading_info", false);
            UseTcpInsteadUdp = versionNode.GetBool("tcp_instead_udp", false);
            UseParserIgnoreRules = versionNode.GetBool("use_parser_ignore_rules", false);
            SaveTargetFpsBetweenSessions = versionNode.GetBool("save_target_fps_between_sessions", true);
            FluentAnalyticsUrl = versionNode.GetString("fluent_analytics", "");
            FluentAnalyticsEnable = versionNode.GetBool("fluent_analytics_enable", false);
            IsAlphaVersion = versionNode.GetBool("alpha_version", false);
            _streamButtonSettings = versionNode.TryGetNode("stream_button_settings");
            StoreReplacementSettings = new ConnectionInfoStoreReplacementSettings(versionNode.TryGetNode("store_replacement_settings"));
            UdpChecksumEnabled = versionNode.GetBool("udp_checksum_enabled", false);
            LagTs = versionNode.GetFloat("lag_ts", 180f);
            OpsUrls = new OpsUrls(versionNode.TryGetNode("ops"));
            KefirIdSettings = new KefirIdSettings(versionNode.TryGetNode("kefir_id"));
            GoogleGroupingAPI = ParseGoogleGroupingAPI(versionNode);

            Dictionary<string, IValue> hostParams = new Dictionary<string, IValue>
            {
                { "update_time", new FloatValue(20f) },
                { "time_out", new IntValue(versionNode.GetInt("timeout_server", defaultTimeout)) }
            };
            HostParams = new DictionaryValue(hostParams);

            MaintenancePlatforms = versionNode.GetStringList("maintenance");
            InventoryAnalyticsEnable = versionNode.GetBool("inventory_analytics", false);
            Force30Fps = versionNode.GetBool("force_30fps", false);
            RustoreTwoStepPayment = versionNode.GetBool("rustore_two_step_payment", false);
            EnableTokenStorageAuth = versionNode.GetBool("enable_token_storage_auth", true);
            EnableCloudSaveAuth = versionNode.GetBool("enable_cloud_save_auth", true);
            AuthServiceSettings = new AuthServiceSettings(versionNode.TryGetNode("auth_service").GetUrls("urls", "url"));
            EnableAuthServiceMock = versionNode.GetBool("auth_service_mock", false);
            HttpDefaultTimeoutSeconds = versionNode.GetFloat("http_default_timeout_seconds", 10f);
            UdpProxyUrls = versionNode.GetStringList("udp_proxy_urls");

            IDictionary<string, object> huaweiNode = versionNode.TryGetNode("huawei_migration_settings");
            HuaweiMigrationSettings = new HuaweiMigrationSettings(
                huaweiNode.GetBool("huawei_silent_migration", true),
                huaweiNode.GetBool("use_huawei_sdk_migration_endpoint", false));
        }

        private ValueTuple<string, bool, float, float> ParseGoogleGroupingAPI(IDictionary<string, object> versionNode)
        {
            IDictionary<string, object> node = versionNode.TryGetNode("google_grouping_api");
            return new ValueTuple<string, bool, float, float>(
                node.GetString("url", ""),
                node.GetBool("enable", false),
                node.GetFloat("retry_token_delay", 60f),
                node.GetFloat("retry_send_tag_delay", 5f));
        }

        public bool GetStreamButtonEnabled()
        {
            return _streamButtonSettings.GetBool(Platform.CurrentName, true);
        }

        private static string GetAdsLang()
        {
            return "ads_lang";
        }

        private static string GetPackageId(IDictionary<string, object> versionNode)
        {
            return versionNode.GetString("package_id", "");
        }

        private static List<string> GetSocketUrls(IDictionary<string, object> versionNode)
        {
            if (Options.IsOfflineServer)
            {
                return new List<string> { "http://127.0.0.1:8000" };
            }
            return versionNode.GetStringList("host_urls");
        }
    }
}
