// PORTED_CLASS: Utils.ProductionOptions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    public class ProductionOptions : global::Utils.Options
    {
        // PORTED_RVA: 0x9e71f68
        // PORTED_RVA: 0x9e71f70
        protected override bool _SaveReset
        {
            get => _saveReset;
            set { }
        }

        // PORTED_RVA: 0x9e71f74
        // PORTED_RVA: 0x9e71f7c
        protected override bool _SendSaveToServer
        {
            get => _sendSaveToServer;
            set { }
        }

        // PORTED_RVA: 0x9e71f80
        // PORTED_RVA: 0x9e71f88
        protected override bool _CheatPanel
        {
            get => _cheatPanelEnabled;
            set { }
        }

        // PORTED_RVA: 0x9e71f8c
        // PORTED_RVA: 0x9e71f94
        protected override bool _TestPayments
        {
            get => _testPayments;
            set { }
        }

        // PORTED_RVA: 0x9e71f98
        // PORTED_RVA: 0x9e71fa0
        protected override bool _UseTestPaymentsProvider
        {
            get => _useTestPaymentsProvider;
            set { }
        }

        // PORTED_RVA: 0x9e71fa4
        // PORTED_RVA: 0x9e71fac
        protected override (bool enabled, int value) _TestDTDHashId
        {
            get => _testDTDHashId;
            set { }
        }

        // PORTED_RVA: 0x9e71fb0
        // PORTED_RVA: 0x9e71fbc
        protected override (bool enabled, string value) _TestISOCurrencyCode
        {
            get => _testISOCurrencyCode;
            set { }
        }

        // PORTED_RVA: 0x9e71fc0
        // PORTED_RVA: 0x9e71fc8
        protected override bool _IsSupportBuild
        {
            get => _isSupportBuild;
            set { }
        }

        // PORTED_RVA: 0x9e71fcc
        // PORTED_RVA: 0x9e71fd4
        protected override global::Kefir.ReferencesLocation _ReferencesLocation
        {
            get => global::Kefir.ReferencesLocation.Remote;
            set { }
        }

        // PORTED_RVA: 0x9e71fd8
        // PORTED_RVA: 0x9e71fe0
        protected override bool _HudFps
        {
            get => _hudFps;
            set { }
        }

        // PORTED_RVA: 0x9e71fe4
        // PORTED_RVA: 0x9e71fec
        protected override bool _HudPing
        {
            get => _hudPing;
            set { }
        }

        // PORTED_RVA: 0x9e71ff0
        // PORTED_RVA: 0x9e71ff8
        protected override bool _IsBattleStatistic
        {
            get => _networkStatistic;
            set { }
        }

        // PORTED_RVA: 0x9e71ffc
        // PORTED_RVA: 0x9e72004
        protected override bool _ShowServerSelectionDialog
        {
            get => _showServerSelectionDialog;
            set { }
        }

        // PORTED_RVA: 0x9e72008
        // PORTED_RVA: 0x9e72010
        protected override bool _IsOfflineServer
        {
            get => false;
            set { }
        }

        // PORTED_RVA: 0x9e72014
        // PORTED_RVA: 0x9e7201c
        protected override bool _IsDebugOfflineClusterMessages
        {
            get => false;
            set { }
        }

        // PORTED_RVA: 0x9e72020
        // PORTED_RVA: 0x9e72028
        protected override bool _IsLocalSyncReferences
        {
            get => false;
            set { }
        }

        // PORTED_RVA: 0x9e7202c
        // PORTED_RVA: 0x9e72034
        protected override bool _IsServerDataBinaryRepresentation
        {
            get => false;
            set { }
        }

        // PORTED_RVA: 0x9e72038
        protected override void _SetMockNotification()
        {
        }

        // PORTED_RVA: 0x9e7203c
        protected override void _PrintGameOptions()
        {
        }

        // PORTED_RVA: 0x9e72040
        protected override void _DrawRay(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 dir, global::UnityEngine.Color color, float duration)
        {
        }

        // PORTED_RVA: 0x9e72044
        protected override void _SetLdoePlayerPrefs()
        {
        }

        // PORTED_RVA: 0x9e72048
        protected override void _SetOptions(global::Utils.ClientOptions clientOptions, global::Utils.LaunchSettings launchSettings)
        {
        }

        // PORTED_RVA: 0x9e705f8
        public ProductionOptions() : base()
        {
        }
    }
}
