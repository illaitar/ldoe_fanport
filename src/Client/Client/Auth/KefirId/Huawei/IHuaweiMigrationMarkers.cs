// PORTED_CLASS: Client.Auth.KefirId.Huawei.IHuaweiMigrationMarkers
namespace Client.Auth.KefirId.Huawei
{
    public interface IHuaweiMigrationMarkers
    {
        bool IsMigrated(string unionId);
        void MarkMigrated(string unionId);
    }
}
