namespace Client.UI.Common.RewardCustomStats
{
    public struct StatsViewSettings
    {
        public bool DrawWeaponStats { get; }
        public bool DrawPetStats { get; }

        public StatsViewSettings(bool drawWeaponStats, bool drawPetStats)
        {
            DrawWeaponStats = drawWeaponStats;
            DrawPetStats = drawPetStats;
        }
    }
}
