// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Models.TrophyRoadSeenStorage
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Utils;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Models
{
    internal static class TrophyRoadSeenStorage
    {
        private const string SeenCountKeyPrefix = "trophy_road_seen_count_";
        private const string InitializedKey = "trophy_road_sections_notifications_initialized";

        // PORTED_RVA: 0x4e0cd74
        public static bool IsInitialized => LdoePlayerPrefs.HasKey(InitializedKey);

        // PORTED_RVA: 0x4e0cddc
        public static bool HasSeen(string sectionId)
        {
            return LdoePlayerPrefs.HasKey(GetSeenCountKey(sectionId));
        }

        // PORTED_RVA: 0x4e0ce90
        public static void MarkInitialized()
        {
            LdoePlayerPrefs.SetInt(InitializedKey, 1);
        }

        // PORTED_RVA: 0x4e0cefc
        public static void SetSeenCount(string sectionId, int count)
        {
            LdoePlayerPrefs.SetInt(GetSeenCountKey(sectionId), count);
        }

        // PORTED_RVA: 0x4e0cf74
        public static void ClearSeenCount(string sectionId)
        {
            LdoePlayerPrefs.DeleteKey(GetSeenCountKey(sectionId));
        }

        // PORTED_RVA: 0x4e0cfdc
        public static void ClearInitialized()
        {
            LdoePlayerPrefs.DeleteKey(InitializedKey);
        }

        // PORTED_RVA: 0x4e0d044
        public static void Save()
        {
            LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x4e0ce44
        private static string GetSeenCountKey(string sectionId)
        {
            return SeenCountKeyPrefix + sectionId;
        }
    }
}
