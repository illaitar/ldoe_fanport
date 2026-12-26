// PORTED_CLASS: Assets.Core.Models.Users.PlayerExtensions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Users
{
    public static class PlayerExtensions
    {
        // PORTED_RVA: 0x5fa0630
        public static bool IsAlive(this Player player)
        {
            return player.Character != null && !player.Character.IsDead;
        }
    }
}
