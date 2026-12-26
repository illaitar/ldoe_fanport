// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderCellCoords
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public struct BuilderCellCoords
    {
        public int X;
        public int Z;

        // PORTED_RVA: 0x4bf23f0
        public BuilderCellCoords(int x, int z)
        {
            X = x;
            Z = z;
        }
    }
}
