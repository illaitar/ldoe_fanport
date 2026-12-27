// PORTED_CLASS: Assets.Core.Models.Sync.Settings.PrivacySettingsModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public class PrivacySettingsModel : global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.Sync.Settings.Setting>, global::System.Collections.IEnumerable
    {
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.Sync.Settings.Setting> _settings;

        // PORTED_RVA: 0x5baa058
        public PrivacySettingsModel(global::Assets.Core.Models.BoolFlags.BoolFlags flags)
        {
            _settings = new global::System.Collections.Generic.List<global::Assets.Core.Models.Sync.Settings.Setting>(4);
            _settings.Add(new global::Assets.Core.Models.Sync.Settings.LabelSetting("sync_privacy_settings_name"));
            _settings.Add(new global::Assets.Core.Models.Sync.Settings.BoolFlagBlobSetting(flags["sync_friend_ii"], "sync_blacklist_no_friends"));
            _settings.Add(new global::Assets.Core.Models.Sync.Settings.BoolFlagBlobSetting(flags["sync_party_ii"], "sync_blacklist_no_groups"));
            _settings.Add(new global::Assets.Core.Models.Sync.Settings.BoolFlagBlobSetting(flags["sync_clan_ii"], "sync_blacklist_no_clan"));
        }

        // PORTED_RVA: 0x5baa408
        public global::System.Collections.Generic.IEnumerator<global::Assets.Core.Models.Sync.Settings.Setting> GetEnumerator()
        {
            return _settings.GetEnumerator();
        }

        // PORTED_RVA: 0x5baa498
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
