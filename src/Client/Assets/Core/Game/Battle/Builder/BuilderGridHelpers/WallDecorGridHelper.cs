// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderGridHelpers.WallDecorGridHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder.BuilderGridHelpers
{
    public class WallDecorGridHelper : global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.BuildingGridHelperBase
    {
        // PORTED_RVA: 0x4c7ca18
        public WallDecorGridHelper(global::Assets.Core.Models.Users.LocationModel locationModel, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid = null)
            : base(locationModel.Description, parentGrid)
        {
            CellSize = ParentGrid.CellSize;
            GridSizeX = ParentGrid.GridSizeX;
            GridSizeZ = ParentGrid.GridSizeZ;
        }

        // PORTED_RVA: 0x4c7ca7c
        public override global::Assets.Core.Game.Battle.Builder.BuilderCellCoords GetGridCellCoords(global::UnityEngine.Vector3 groundPosition)
        {
            return ParentGrid.GetGridCellCoords(groundPosition);
        }

        // PORTED_RVA: 0x4c7ca94
        public override global::UnityEngine.Vector3 GetGridCellPosition(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return ParentGrid.GetGridCellPosition(cellCoords);
        }
    }
}
