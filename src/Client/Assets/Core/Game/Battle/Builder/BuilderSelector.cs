// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderSelector
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public struct BuilderSelector
    {
        public readonly global::Assets.Core.Models.Builder.Building.Views.StructureType Type;
        public readonly global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> DirectCoords;
        public readonly global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> FreeCoords;

        // PORTED_RVA: 0x4c19200
        public BuilderSelector(global::Assets.Core.Models.Builder.Building.Views.StructureType type, global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> directCoords, global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> freeCoords)
        {
            Type = type;
            DirectCoords = directCoords;
            FreeCoords = freeCoords;
        }
    }
}
