// PORTED_CLASS: Assets.Core.Models.Sync.Settings.SettingsModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public class SettingsModel : global::Assets.Core.Models.Model.IModel, global::Assets.Core.Models.SerializableModels.ISerializableObject, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.Sync.Settings.Setting>, global::System.Collections.IEnumerable
    {
        private readonly global::Assets.Core.Models.Sync.Settings.PrivacySettingsModel _privacySettings;
        private readonly global::Assets.Core.Models.Sync.Settings.SideNotificationsSettingsModel _notificationsSettings;

        public global::Assets.Core.Models.Sync.Settings.SideNotificationsSettingsModel NotificationsSettings
        {
            // PORTED_RVA: 0x5bab248
            get => _notificationsSettings;
        }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5bab250
            get => false;
        }

        // PORTED_RVA: 0x5baa780
        public SettingsModel(global::Assets.Core.Models.BoolFlags.BoolFlags flags)
        {
            _notificationsSettings = new global::Assets.Core.Models.Sync.Settings.SideNotificationsSettingsModel();
            _privacySettings = new global::Assets.Core.Models.Sync.Settings.PrivacySettingsModel(flags);
        }

        // PORTED_RVA: 0x5bab1b0
        public global::System.Collections.Generic.IEnumerator<global::Assets.Core.Models.Sync.Settings.Setting> GetEnumerator()
        {
            foreach (var setting in _privacySettings)
            {
                yield return setting;
            }
            foreach (var setting in _notificationsSettings)
            {
                yield return setting;
            }
        }

        // PORTED_RVA: 0x5bab244
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x5bab258
        public void Serialize(global::Assets.Core.Any.ISerializeWriter writer)
        {
        }
    }
}
