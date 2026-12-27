// PORTED_CLASS: Core.Sync.ViewDescriptions.ViewDescriptions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Core.Sync.ViewDescriptions
{
    public class ViewDescriptions : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.ViewDescriptions.ClanJoinTypesViewDescription _clanJoinTypesDescription;
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.ViewDescriptions.ClanLanguagesViewDescription _clanLanguagesDescription;
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.ViewDescriptions.ClanRanksViewDescription _clanRanksDescription;
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.ViewDescriptions.ChatColorsViewDescription _chatColorsViewDescription;
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.ViewDescriptions.StatusRequestColorsViewDescription _statusRequestColorsDescription;
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.ViewDescriptions.SyncMinimapViewDescription _minimapViewDescription;
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.ViewDescriptions.SyncPoolViewDescriptions _poolViewDescriptions;
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.ViewDescriptions.SyncFollowStatsViewDescription _followStatsViewDescription;
        [global::UnityEngine.SerializeField]
        private global::Core.Sync.ViewDescriptions.NotificationSettingsViewDescription _notificationSettings;

        // PORTED_RVA: 0x5706698
        public global::Core.Sync.ViewDescriptions.ClanJoinTypesViewDescription ClanJoinTypesDescription => _clanJoinTypesDescription;

        // PORTED_RVA: 0x57066a0
        public global::Core.Sync.ViewDescriptions.ClanLanguagesViewDescription ClanLanguagesDescription => _clanLanguagesDescription;

        // PORTED_RVA: 0x57066a8
        public global::Core.Sync.ViewDescriptions.ClanRanksViewDescription ClanRanksDescription => _clanRanksDescription;

        // PORTED_RVA: 0x57066b0
        public global::Core.Sync.ViewDescriptions.ChatColorsViewDescription ChatColorsViewDescription => _chatColorsViewDescription;

        // PORTED_RVA: 0x57066b8
        public global::Core.Sync.ViewDescriptions.StatusRequestColorsViewDescription StatusRequestColorsDescription => _statusRequestColorsDescription;

        // PORTED_RVA: 0x57066c0
        public global::Core.Sync.ViewDescriptions.SyncMinimapViewDescription MinimapViewDescription => _minimapViewDescription;

        // PORTED_RVA: 0x57066c8
        public global::Core.Sync.ViewDescriptions.SyncPoolViewDescriptions PoolViewDescriptions => _poolViewDescriptions;

        // PORTED_RVA: 0x57066d0
        public global::Core.Sync.ViewDescriptions.SyncFollowStatsViewDescription FollowStatsViewDescription => _followStatsViewDescription;

        // PORTED_RVA: 0x57066d8
        public global::Core.Sync.ViewDescriptions.NotificationSettingsViewDescription NotificationSettings => _notificationSettings;

        public ViewDescriptions() { }
    }
}
