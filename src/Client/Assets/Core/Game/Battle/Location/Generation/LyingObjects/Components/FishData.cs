// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.FishData
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class FishData
    {
        // PORTED_RVA: 0x4b0bd34
        public string PoolItemId { get; }

        // PORTED_RVA: 0x4b0bd3c
        public bool IsMobile { get; }

        // PORTED_RVA: 0x4b0bd44
        public FishData(string poolItemId, bool isMobile)
        {
            PoolItemId = poolItemId;
            IsMobile = isMobile;
        }
    }
}
