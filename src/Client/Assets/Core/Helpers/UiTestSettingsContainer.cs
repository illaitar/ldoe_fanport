// PORTED_CLASS: Assets.Core.Helpers.UiTestSettingsContainer
namespace Assets.Core.Helpers
{
    public static class UiTestSettingsContainer
    {
        private static global::System.Collections.Generic.IDictionary<string, object> _playerSave;

        // PORTED_RVA: 0x5b50a24
        public static event global::System.Action<global::System.Collections.Generic.IDictionary<string, object>> OnDevMigrateRepositories;

        // PORTED_RVA: 0x5b50c04
        public static global::System.Action<global::System.Collections.Generic.IDictionary<string, object>> ConfigOverride { get; set; }

        // PORTED_RVA: 0x5b50cbc
        public static bool UseScriptedSave { get; set; }

        // PORTED_RVA: 0x5b50d74
        public static bool UseUiTestReferences { get; set; }

        // PORTED_RVA: 0x5b50e2c
        public static global::Client.Auth.KefirId.Browser.ISignInBrowser SignInBrowser { get; set; }

        // PORTED_RVA: 0x5b50ee4
        public static string StartupUrl { get; set; }

        // PORTED_RVA: 0x5b50f9c
        public static global::System.Action<string> OpenUrl { get; set; }

        // PORTED_RVA: 0x5b51054
        public static global::Client.LdoeKeyStore.IKeyStoreWrapper KeyStore { get; set; }

        // PORTED_RVA: 0x5b5110c
        public static bool SuppressEditorTooling { get; set; }

        // PORTED_RVA: 0x5b511c4
        public static string ReferencesStoreDirectory { get; set; }

        // PORTED_RVA: 0x5b5127c
        public static string UITestRawHybridStorage { get; set; }

        // PORTED_RVA: 0x5b51334
        static UiTestSettingsContainer()
        {
        }

        // PORTED_RVA: 0x5b51338
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OnDevMigrateRepositories = null;
            ResetCache();
        }

        // PORTED_RVA: 0x5b51694
        private static void AttachToEditor()
        {
            global::UnityEngine.Application.quitting -= Dispose;
            global::UnityEngine.Application.quitting += Dispose;
        }

        // PORTED_RVA: 0x5b5175c
        private static void Dispose()
        {
            OnDevMigrateRepositories = null;
            ConfigOverride = null;
            KeyStore = null;
        }

        // PORTED_RVA: 0x5b51848
        public static void CallOnDevMigrateRepositories(global::System.Collections.Generic.IDictionary<string, object> repositories)
        {
            OnDevMigrateRepositories?.Invoke(repositories);
        }

        // PORTED_RVA: 0x5b518c4
        public static void ApplyConfigOverride(global::System.Collections.Generic.IDictionary<string, object> versionNode)
        {
            ConfigOverride?.Invoke(versionNode);
        }

        // PORTED_RVA: 0x5b51970
        public static global::System.Collections.Generic.IDictionary<string, object> GetPlayerSave()
        {
            if (_playerSave != null)
            {
                return _playerSave;
            }

            return global::Assets.Core.Manager.CryptoManager.GetEmptySave(global::Client.Models.References.References.Instance);
        }

        // PORTED_RVA: 0x5b51a38
        public static void SetPlayerSave(string save)
        {
            if (string.IsNullOrEmpty(save))
            {
                _playerSave = null;
                return;
            }

            _playerSave = (global::System.Collections.Generic.IDictionary<string, object>)global::fastJSON.JSON.Parse(save, false);
        }

        // PORTED_RVA: 0x5b513a0
        public static void ResetCache()
        {
            UseScriptedSave = false;
            UseUiTestReferences = false;
            SignInBrowser = null;
            StartupUrl = null;
            OpenUrl = null;
            SuppressEditorTooling = false;
            ReferencesStoreDirectory = null;
            UITestRawHybridStorage = string.Empty;
            ConfigOverride = null;
            KeyStore = null;
            _playerSave = null;
        }
    }
}
