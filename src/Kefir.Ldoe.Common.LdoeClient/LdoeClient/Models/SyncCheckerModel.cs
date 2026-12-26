// PORTED_CLASS: LdoeClient.Models.SyncCheckerModel
namespace LdoeClient.Models
{
    public class SyncCheckerModel : ISyncCheckerModel
    {
        private readonly string _clientSyncVersion;
        private string _configSyncVersion;
        private bool _isNeedCheckReferencesVersion = true;
        private string _wholeSyncReferencesVersion;
        private string _syncReferencesVersion;

        // PORTED_RVA: 0x894ab8c
        // PORTED_RVA: 0x894ac28
        public event SyncVersionChangedHandler SyncVersionChanged;

        // PORTED_RVA: 0x894acc4
        // PORTED_RVA: 0x894ad60
        public event SyncVersionChangedHandler SyncReferencesVersionChanged;

        // PORTED_RVA: 0x894adfc
        public bool IsSyncVersionAllow => _clientSyncVersion == _configSyncVersion;

        // PORTED_RVA: 0x894ae0c
        public bool IsSyncReferencesVersionAllow => !_isNeedCheckReferencesVersion || _wholeSyncReferencesVersion == _syncReferencesVersion;

        // PORTED_RVA: 0x894ae2c
        public bool IsSyncAllow => IsSyncVersionAllow && IsSyncReferencesVersionAllow;

        // PORTED_RVA: 0x894ae74
        // PORTED_RVA: 0x894ae7c
        public bool UseParserIgnoreRules { get; private set; }

        // PORTED_RVA: 0x894ae84
        public SyncCheckerModel(string clientSyncVersion)
        {
            _clientSyncVersion = clientSyncVersion;
        }

        // PORTED_RVA: 0x894aebc
        public void SetConfigSyncVersion(string configSyncVersion)
        {
            bool oldAllowed = IsSyncVersionAllow;
            _configSyncVersion = configSyncVersion;
            bool newAllowed = IsSyncVersionAllow;
            if (oldAllowed != newAllowed)
            {
                SyncVersionChanged?.Invoke(newAllowed);
            }
        }

        // PORTED_RVA: 0x894af50
        public void SetWholeSyncReferencesVersion(string wholeSyncReferencesVersion)
        {
            bool oldAllowed = IsSyncReferencesVersionAllow;
            _wholeSyncReferencesVersion = wholeSyncReferencesVersion;
            bool newAllowed = IsSyncReferencesVersionAllow;
            if (oldAllowed != newAllowed)
            {
                CallSyncReferencesVersionChanged(newAllowed);
            }
        }

        // PORTED_RVA: 0x894b024
        public void SetSyncReferencesVersion(string syncReferencesVersion)
        {
            bool oldAllowed = IsSyncReferencesVersionAllow;
            _syncReferencesVersion = syncReferencesVersion;
            bool newAllowed = IsSyncReferencesVersionAllow;
            if (oldAllowed != newAllowed)
            {
                CallSyncReferencesVersionChanged(newAllowed);
            }
        }

        // PORTED_RVA: 0x894b0d8
        public void IsNeedCheckReferenceVersion(bool enabled)
        {
            bool oldAllowed = IsSyncReferencesVersionAllow;
            _isNeedCheckReferencesVersion = enabled;
            bool newAllowed = IsSyncReferencesVersionAllow;
            if (oldAllowed != newAllowed)
            {
                CallSyncReferencesVersionChanged(newAllowed);
            }
        }

        // PORTED_RVA: 0x894b004
        private void CallSyncReferencesVersionChanged(bool newSyncReferencesVersion)
        {
            SyncReferencesVersionChanged?.Invoke(newSyncReferencesVersion);
        }

        // PORTED_RVA: 0x894b180
        public void SetUseParserIgnoreRules(bool value)
        {
            UseParserIgnoreRules = value;
        }
    }
}
