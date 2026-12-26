// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAchievementsDebugStatus
namespace Assets.Core.Manager.GpgsAchievements
{
    public readonly struct GpgsAchievementsDebugStatus
    {
        public readonly bool IsInitialized;
        public readonly string ClientName;
        public readonly bool IsClientAvailable;
        public readonly bool IsAuthenticated;

        // PORTED_RVA: 0x588e5e4
        public GpgsAchievementsDebugStatus(bool isInitialized, string clientName, bool isClientAvailable, bool isAuthenticated)
        {
            IsInitialized = isInitialized;
            ClientName = clientName;
            IsClientAvailable = isClientAvailable;
            IsAuthenticated = isAuthenticated;
        }
    }
}
