namespace Assets.Core.Manager
{
    public static class OutdatedClientChecker
    {
        public static bool IsOutdated(GameManager manager)
        {
            long maxSyncVersion = manager.SyncGameManager.Models.UserEntities.UserEntity.MaxSyncVersion.Value;
            return int.TryParse(manager.VersionSync, out int currentVersion) && currentVersion < maxSyncVersion;
        }
    }
}
