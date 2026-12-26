// PORTED_CLASS: Client.Auth.KefirId.Huawei.PlayerPrefsHuaweiMigrationMarkers
using Utils;

namespace Client.Auth.KefirId.Huawei
{
    public sealed class PlayerPrefsHuaweiMigrationMarkers : IHuaweiMigrationMarkers
    {
        // PORTED_RVA: 0x539d0ac
        public bool IsMigrated(string unionId)
        {
            return LdoePlayerPrefs.GetBool(ToKey(unionId), false);
        }

        // PORTED_RVA: 0x539d184
        public void MarkMigrated(string unionId)
        {
            LdoePlayerPrefs.SetBool(ToKey(unionId), true);
            LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x539d1f8
        public void ClearMigrated(string unionId)
        {
            LdoePlayerPrefs.DeleteKey(ToKey(unionId));
            LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x539d118
        public static string ToKey(string unionId)
        {
            return "huawei_" + unionId + "_migrated";
        }

        // PORTED_RVA: 0x539d268
        public PlayerPrefsHuaweiMigrationMarkers()
        {
        }
    }
}
