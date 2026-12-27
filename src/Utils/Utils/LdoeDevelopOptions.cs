// PORTED_CLASS: Utils.LdoeDevelopOptions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    public class LdoeDevelopOptions : global::Utils.Options
    {
        private bool _isOfflineServerForced;

        // PORTED_RVA: 0x9e6e554
        // PORTED_RVA: 0x9e6e55c
        protected override bool _SaveReset
        {
            get => _saveReset;
            set => _saveReset = value;
        }

        // PORTED_RVA: 0x9e6e564
        // PORTED_RVA: 0x9e6e56c
        protected override bool _SendSaveToServer
        {
            get => _sendSaveToServer;
            set => _sendSaveToServer = value;
        }

        // PORTED_RVA: 0x9e6e574
        // PORTED_RVA: 0x9e6e57c
        protected override bool _CheatPanel
        {
            get => _cheatPanelEnabled;
            set => _cheatPanelEnabled = value;
        }

        // PORTED_RVA: 0x9e6e584
        // PORTED_RVA: 0x9e6e58c
        protected override bool _TestPayments
        {
            get => _testPayments;
            set => _testPayments = value;
        }

        // PORTED_RVA: 0x9e6e594
        // PORTED_RVA: 0x9e6e59c
        protected override bool _UseTestPaymentsProvider
        {
            get => _useTestPaymentsProvider;
            set => _useTestPaymentsProvider = value;
        }

        // PORTED_RVA: 0x9e6e5a4
        // PORTED_RVA: 0x9e6e5ac
        protected override (bool enabled, int value) _TestDTDHashId
        {
            get => _testDTDHashId;
            set => _testDTDHashId = value;
        }

        // PORTED_RVA: 0x9e6e5b4
        // PORTED_RVA: 0x9e6e5c0
        protected override (bool enabled, string value) _TestISOCurrencyCode
        {
            get => _testISOCurrencyCode;
            set => _testISOCurrencyCode = value;
        }

        // PORTED_RVA: 0x9e6e5d4
        // PORTED_RVA: 0x9e6e5dc
        protected override bool _IsSupportBuild
        {
            get => _isSupportBuild;
            set => _isSupportBuild = value;
        }

        // PORTED_RVA: 0x9e6e5e4
        // PORTED_RVA: 0x9e6e5ec
        protected override global::Kefir.ReferencesLocation _ReferencesLocation
        {
            get => _referencesLocation;
            set => _referencesLocation = value;
        }

        // PORTED_RVA: 0x9e6e5f4
        // PORTED_RVA: 0x9e6e5fc
        protected override bool _HudFps
        {
            get => _hudFps;
            set => _hudFps = value;
        }

        // PORTED_RVA: 0x9e6e604
        // PORTED_RVA: 0x9e6e60c
        protected override bool _HudPing
        {
            get => _hudPing;
            set => _hudPing = value;
        }

        // PORTED_RVA: 0x9e6e614
        // PORTED_RVA: 0x9e6e61c
        protected override bool _IsBattleStatistic
        {
            get => _networkStatistic;
            set => _networkStatistic = value;
        }

        // PORTED_RVA: 0x9e6e624
        // PORTED_RVA: 0x9e6e62c
        protected override bool _ShowServerSelectionDialog
        {
            get => _showServerSelectionDialog;
            set => _showServerSelectionDialog = value;
        }

        // PORTED_RVA: 0x9e6e634
        // PORTED_RVA: 0x9e6e63c
        protected override bool _IsOfflineServer
        {
            get => _isOfflineServer;
            set
            {
                _isOfflineServerForced = value;
                _isOfflineServer = value;
            }
        }

        // PORTED_RVA: 0x9e6e648
        // PORTED_RVA: 0x9e6e650
        protected override bool _IsDebugOfflineClusterMessages
        {
            get => _isDebugOfflineClusterMessages;
            set => _isDebugOfflineClusterMessages = value;
        }

        // PORTED_RVA: 0x9e6e658
        // PORTED_RVA: 0x9e6e660
        protected override bool _IsLocalSyncReferences
        {
            get => _isLocalSyncReferences;
            set => _isLocalSyncReferences = value;
        }

        // PORTED_RVA: 0x9e6e668
        // PORTED_RVA: 0x9e6e670
        protected override bool _IsServerDataBinaryRepresentation
        {
            get => _isServerDataBinaryRepresentation;
            set => _isServerDataBinaryRepresentation = value;
        }

        // PORTED_RVA: 0x9e6e678
        protected override void _SetMockNotification()
        {
            _mockNotification = true;
        }

        // PORTED_RVA: 0x9e6e684
        protected override void _PrintGameOptions()
        {
        }

        // PORTED_RVA: 0x9e6e688
        protected override void _DrawRay(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 dir, global::UnityEngine.Color color, float duration)
        {
            if (!IsDebugDraw)
            {
                return;
            }
            global::UnityEngine.Debug.DrawRay(start, dir, color, duration);
        }

        // PORTED_RVA: 0x9e6e7f0
        protected override void _SetLdoePlayerPrefs()
        {
            global::Utils.LdoePlayerPrefs.SetLocalData();
        }

        // PORTED_RVA: 0x9e6e898
        protected override void _SetOptions(global::Utils.ClientOptions clientOptions, global::Utils.LaunchSettings launchSettings)
        {
            if (!_lockConfigOptions)
            {
                _saveReset = launchSettings._saveReset;
                _testPayments = launchSettings._testPayments;
                _useTestPaymentsProvider = launchSettings._useTestPaymentsProvider;
                _hudFps = launchSettings._hudFps;
                _networkStatistic = launchSettings._networkStatistic;
                _showServerSelectionDialog = launchSettings._showServerSelectionDialog;
            }

            int dtdHashId = launchSettings._DTDHashIdProvider == global::Utils.TestDevToDevIdProvider.Random
                ? global::UnityEngine.Mathf.Abs(global::UnityEngine.Random.Range(-1000000000, 1000000000))
                : launchSettings._customDTDHashId;
            _testDTDHashId = new global::System.ValueTuple<bool, int>(launchSettings._useTestDTDHashId, dtdHashId);
            _testISOCurrencyCode = new global::System.ValueTuple<bool, string>(launchSettings._useTestISOCurrencyCode, launchSettings._testISOCurrencyCode);

            _hudPing = launchSettings._hudPing;
            _ldoezConfig = launchSettings._config;
            _ldoezConfigUrl = launchSettings._remoteConfigUrl;
            _isSupportBuild = launchSettings._isSupportBuild;
            _referencesLocation = launchSettings._references;

            _logEnabled = clientOptions._logEnabled;
            _debugChannelEnabledByDefault = clientOptions._debugChannelEnabledByDefault;
            _isDebug = clientOptions._isDebug;
            _isDebugWarning = clientOptions._isDebugWarning;
            _isDebugError = clientOptions._isDebugError;
            _isDebugDraw = launchSettings._isDebugDraw;
            _isColoredLogs = clientOptions._isColoredLogs;
            _isDebugCustomText = clientOptions._isDebugCustomText;

            _isLowMemory = launchSettings._isLowMemory;
            _devicePerformanceType = launchSettings._devicePerformanceType;
            _mockNotification = launchSettings._mockNotification;
            _isMobileLocalReference = launchSettings._isMobileLocalReference;
            _fps60 = launchSettings._fps60;
            _failConfigLoad = launchSettings._failConfigLoad;
            _sendSaveToServer = launchSettings._sendSaveToServer;

            _isExternalOfflineServer = global::UnityEngine.Application.isEditor
                && launchSettings._isOfflineServer
                && launchSettings._offlineServerMode == global::Utils.OfflineServerMode.External;

            _externalOfflineServerBranch = launchSettings._offlineServerBranch != null
                ? launchSettings._offlineServerBranch.Trim()
                : null;

            _isOfflineServer = !_isExternalOfflineServer && (_isOfflineServerForced || launchSettings._isOfflineServer);
            _ghkToken = launchSettings._ghkToken;
            _useExternalAuthMock = launchSettings._useExternalAuthMock;
            _useFakeSignInBrowser = launchSettings._useFakeSignInBrowser;
            _isLocalSyncReferences = launchSettings._isLocalSyncReferences;
            _isServerDataBinaryRepresentation = launchSettings._isServerDataBinaryRepresentation;
            _isDebugOfflineClusterMessages = launchSettings._debugClusterMessages;
            _hideCheatTrigger = launchSettings._hideCheatTrigger;
        }

        // PORTED_RVA: 0x9e6eb74
        public LdoeDevelopOptions() : base()
        {
        }
    }
}
