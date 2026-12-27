// PORTED_CLASS: Utils.Options
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    public abstract class Options
    {
        private static global::Utils.Options _instance;
        protected bool _saveReset;
        protected bool _sendSaveToServer;
        protected bool _testPayments;
        protected bool _useTestPaymentsProvider;
        protected global::System.ValueTuple<bool, int> _testDTDHashId;
        protected global::System.ValueTuple<bool, string> _testISOCurrencyCode;
        protected bool _hudFps;
        protected bool _hudPing;
        protected bool _networkStatistic;
        protected bool _cheatPanelEnabled;
        protected global::Kefir.AppConfig _ldoezConfig;
        protected string _ldoezConfigUrl;
        protected bool _isSupportBuild;
        protected global::Kefir.ReferencesLocation _referencesLocation;
        protected bool _logEnabled;
        protected bool _debugChannelEnabledByDefault;
        protected bool _isDebug;
        protected bool _isDebugWarning;
        protected bool _isDebugError;
        protected bool _isDebugDraw;
        protected bool _isColoredLogs;
        protected bool _isDebugCustomText;
        protected bool _isLowMemory;
        protected global::Kefir.DevicePerformanceType _devicePerformanceType;
        protected bool _showServerSelectionDialog;
        protected bool _mockNotification;
        protected bool _isMobileLocalReference;
        protected bool _lockConfigOptions;
        protected bool _fps60;
        protected bool _failConfigLoad;
        protected string _overridenReferencesPath;
        protected bool _isOfflineServer;
        protected bool _isExternalOfflineServer;
        protected string _externalOfflineServerBranch;
        protected bool _useExternalAuthMock;
        protected bool _useFakeSignInBrowser;
        protected string _ghkToken;
        protected bool _isDebugOfflineClusterMessages;
        protected bool _isLocalSyncReferences;
        protected bool _isServerDataBinaryRepresentation;
        protected bool _hideCheatTrigger;

        // PORTED_RVA: 0x9e70590
        static Options()
        {
        }

        // PORTED_RVA: 0x9e704b0
        private static global::Utils.Options Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = CreateInstance();
                }
                return _instance;
            }
        }

        // PORTED_RVA: 0x9e70778
        public static global::Kefir.AppConfig LdoezConfig
        {
            get => Instance._ldoezConfig;
        }

        // PORTED_RVA: 0x9e707d4
        public static string LdoezConfigUrl
        {
            get => Instance._ldoezConfigUrl;
        }

        // PORTED_RVA: 0x9e70830
        public static bool MockNotification
        {
            get => Instance._mockNotification;
        }

        // PORTED_RVA: 0x9e7088c
        public static bool IsMobileLocalReference
        {
            get => Instance._isMobileLocalReference;
        }

        // PORTED_RVA: 0x9e708e8
        public static bool IsColoredLogs
        {
            get => Instance._isColoredLogs;
        }

        // PORTED_RVA: 0x9e70944
        public static bool IsDebugCustomText
        {
            get => Instance._isDebugCustomText;
        }

        // PORTED_RVA: 0x9e709a0
        public static bool IsLowMemory
        {
            get => Instance._isLowMemory;
        }

        // PORTED_RVA: 0x9e709fc
        public static bool Fps60
        {
            get => Instance._fps60;
        }

        // PORTED_RVA: 0x9e70a58
        public static bool IsDebug
        {
            get => Instance._isDebug;
        }

        // PORTED_RVA: 0x9e70ab4
        public static bool IsDebugWarning
        {
            get => Instance._isDebugWarning;
        }

        // PORTED_RVA: 0x9e70b10
        public static bool IsDebugError
        {
            get => Instance._isDebugError;
        }

        // PORTED_RVA: 0x9e6e794
        public static bool IsDebugDraw
        {
            get => Instance._isDebugDraw;
        }

        // PORTED_RVA: 0x9e70b6c
        public static bool LogEnabled
        {
            get => Instance._logEnabled;
        }

        // PORTED_RVA: 0x9e70bc8
        public static bool DebugChannelEnabledByDefault
        {
            get => Instance._debugChannelEnabledByDefault;
        }

        // PORTED_RVA: 0x9e70c24
        public static bool FailConfigLoad
        {
            get => Instance._failConfigLoad;
        }

        // PORTED_RVA: 0x9e70c80
        // PORTED_RVA: 0x9e70cdc
        public static bool IsOfflineServer
        {
            get => Instance._isOfflineServer;
            set => Instance._IsOfflineServer = value;
        }

        // PORTED_RVA: 0x9e70d48
        public static bool IsExternalOfflineServer
        {
            get => Instance._isExternalOfflineServer;
        }

        // PORTED_RVA: 0x9e70da4
        public static string ExternalOfflineServerBranch
        {
            get => Instance._externalOfflineServerBranch;
        }

        // PORTED_RVA: 0x9e70e00
        public static bool UseExternalAuthMock
        {
            get => Instance._useExternalAuthMock;
        }

        // PORTED_RVA: 0x9e70e5c
        public static bool UseFakeSignInBrowser
        {
            get => Instance._useFakeSignInBrowser;
        }

        // PORTED_RVA: 0x9e70eb8
        public static string GhkToken
        {
            get => Instance._ghkToken;
        }

        // PORTED_RVA: 0x9e70f14
        public static bool IsDebugOfflineClusterMessages
        {
            get => Instance._isDebugOfflineClusterMessages;
        }

        // PORTED_RVA: 0x9e70f70
        public static bool LocalSyncReferences
        {
            get => Instance._isLocalSyncReferences;
        }

        // PORTED_RVA: 0x9e70fcc
        public static bool IsServerDataBinaryRepresentation
        {
            get => Instance._IsServerDataBinaryRepresentation;
        }

        // PORTED_RVA: 0x9e71030
        public static bool HideCheatTrigger
        {
            get => Instance._hideCheatTrigger;
        }

        // PORTED_RVA: 0x9e7108c
        // PORTED_RVA: 0x9e710e8
        public static global::Kefir.DevicePerformanceType DevicePerformanceType
        {
            get => Instance._devicePerformanceType;
            set => Instance._devicePerformanceType = value;
        }

        // PORTED_RVA: 0x9e71148
        // PORTED_RVA: 0x9e711a8
        public static bool SaveReset
        {
            get => Instance._SaveReset;
            set => Instance._SaveReset = value;
        }

        // PORTED_RVA: 0x9e71210
        // PORTED_RVA: 0x9e7126c
        public static string OverridenReferencesPath
        {
            get => Instance._overridenReferencesPath;
            set => Instance._overridenReferencesPath = value;
        }

        // PORTED_RVA: 0x9e712d0
        // PORTED_RVA: 0x9e71330
        public static bool SendSaveToServer
        {
            get => Instance._SendSaveToServer;
            set => Instance._SendSaveToServer = value;
        }

        // PORTED_RVA: 0x9e71398
        // PORTED_RVA: 0x9e713f8
        public static bool CheatPanel
        {
            get => Instance._CheatPanel;
            set => Instance._CheatPanel = value;
        }

        // PORTED_RVA: 0x9e71460
        // PORTED_RVA: 0x9e714c0
        public static bool TestPayments
        {
            get => Instance._TestPayments;
            set => Instance._TestPayments = value;
        }

        // PORTED_RVA: 0x9e71528
        // PORTED_RVA: 0x9e71588
        public static bool UseTestPaymentsProvider
        {
            get => Instance._UseTestPaymentsProvider;
            set => Instance._UseTestPaymentsProvider = value;
        }

        // PORTED_RVA: 0x9e715f4
        // PORTED_RVA: 0x9e71658
        public static (bool enabled, int value) TestDTDHashId
        {
            get => Instance._TestDTDHashId;
            set => Instance._TestDTDHashId = value;
        }

        // PORTED_RVA: 0x9e716c4
        // PORTED_RVA: 0x9e71728
        public static (bool enabled, string value) TestISOCurrencyCode
        {
            get => Instance._TestISOCurrencyCode;
            set => Instance._TestISOCurrencyCode = value;
        }

        // PORTED_RVA: 0x9e717a4
        // PORTED_RVA: 0x9e71808
        public static bool IsSupportBuild
        {
            get => Instance._IsSupportBuild;
            set => Instance._IsSupportBuild = value;
        }

        // PORTED_RVA: 0x9e71874
        // PORTED_RVA: 0x9e718d8
        public static global::Kefir.ReferencesLocation ReferencesLocation
        {
            get => Instance._ReferencesLocation;
            set => Instance._ReferencesLocation = value;
        }

        // PORTED_RVA: 0x9e71944
        // PORTED_RVA: 0x9e719a8
        public static bool HudFps
        {
            get => Instance._HudFps;
            set => Instance._HudFps = value;
        }

        // PORTED_RVA: 0x9e71a14
        // PORTED_RVA: 0x9e71a78
        public static bool HudPing
        {
            get => Instance._HudPing;
            set => Instance._HudPing = value;
        }

        // PORTED_RVA: 0x9e71ae4
        // PORTED_RVA: 0x9e71b48
        public static bool IsBattleStatistic
        {
            get => Instance._IsBattleStatistic;
            set => Instance._IsBattleStatistic = value;
        }

        // PORTED_RVA: 0x9e71bb4
        // PORTED_RVA: 0x9e71c18
        public static bool ShowServerSelectionDialog
        {
            get => Instance._ShowServerSelectionDialog;
            set => Instance._ShowServerSelectionDialog = value;
        }

        protected abstract bool _SaveReset { get; set; }
        protected abstract bool _SendSaveToServer { get; set; }
        protected abstract bool _CheatPanel { get; set; }
        protected abstract bool _TestPayments { get; set; }
        protected abstract bool _UseTestPaymentsProvider { get; set; }
        protected abstract (bool enabled, int value) _TestDTDHashId { get; set; }
        protected abstract (bool enabled, string value) _TestISOCurrencyCode { get; set; }
        protected abstract bool _IsSupportBuild { get; set; }
        protected abstract global::Kefir.ReferencesLocation _ReferencesLocation { get; set; }
        protected abstract bool _HudFps { get; set; }
        protected abstract bool _HudPing { get; set; }
        protected abstract bool _IsBattleStatistic { get; set; }
        protected abstract bool _ShowServerSelectionDialog { get; set; }
        protected abstract bool _IsOfflineServer { get; set; }
        protected abstract bool _IsDebugOfflineClusterMessages { get; set; }
        protected abstract bool _IsLocalSyncReferences { get; set; }
        protected abstract bool _IsServerDataBinaryRepresentation { get; set; }

        // PORTED_RVA: 0x9e70594
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
        }

        // PORTED_RVA: 0x9e70540
        private static global::Utils.Options CreateInstance()
        {
            return new global::Utils.ProductionOptions();
        }

        // PORTED_RVA: 0x9e7064c
        [global::System.Diagnostics.Conditional("UNITY_EDITOR")]
        private static void AttachToEditor()
        {
            global::UnityEngine.Application.quitting -= ResetStatics;
            global::UnityEngine.Application.quitting += ResetStatics;
        }

        // PORTED_RVA: 0x9e70714
        public static void Dispose()
        {
            _instance = null;
        }

        // PORTED_RVA: 0x9e71c84
        public static void PrintGameOptions()
        {
            Instance._PrintGameOptions();
        }

        // PORTED_RVA: 0x9e71ce8
        public static void LockConfigOptions()
        {
            Instance._lockConfigOptions = true;
        }

        // PORTED_RVA: 0x9e71d48
        public static void SetOptions(global::Utils.ClientOptions clientOptions, global::Utils.LaunchSettings launchSettings)
        {
            Instance._SetOptions(clientOptions, launchSettings);
        }

        // PORTED_RVA: 0x9e71dc4
        public static void SetLdoePlayerPrefs()
        {
            Instance._SetLdoePlayerPrefs();
        }

        // PORTED_RVA: 0x9e71e28
        public static void DrawRay(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 dir, global::UnityEngine.Color color, float duration)
        {
            Instance._DrawRay(start, dir, color, duration);
        }

        // PORTED_RVA: 0x9e71efc
        public static void SetMockNotification()
        {
            Instance._SetMockNotification();
        }

        protected abstract void _PrintGameOptions();
        protected abstract void _SetMockNotification();
        protected abstract void _SetLdoePlayerPrefs();
        protected abstract void _DrawRay(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 dir, global::UnityEngine.Color color, float duration);
        protected abstract void _SetOptions(global::Utils.ClientOptions clientOptions, global::Utils.LaunchSettings launchSettings);

        // PORTED_RVA: 0x9e6ebc8
        protected Options()
        {
            _cheatPanelEnabled = true;
            _logEnabled = true;
            _overridenReferencesPath = "";
        }
    }
}
