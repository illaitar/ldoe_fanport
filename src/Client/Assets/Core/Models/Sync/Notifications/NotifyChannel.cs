// PORTED_CLASS: Assets.Core.Models.Sync.Notifications.NotifyChannel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Notifications
{
    [global::System.FlagsAttribute]
    public enum NotifyChannel
    {
        FriendOnline = 1,
        ClanOnline = 2,
        FriendJoin = 4,
        ClanJoin = 8,
        StallLike = 16,
        StallPurchase = 32,
        DormitorySlumsTransition = 64,
        DormitoryRent = 128,
        ServerMessage = 256,
        BattlePassTask = 512,
        Contract = 1024,
        StorageRent = 2048,
        ApartmentVisit = 4096,
        ApartmentLike = 8192,
        PvpKill = 16384,
    }
}
