// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderGridHelpers.FurnitureGridHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder.BuilderGridHelpers
{
    public class FurnitureGridHelper : global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.BuildingGridHelperBase
    {
        public const float FloorHeight = 0.2f;

        // PORTED_RVA: 0x4c7c81c
        public FurnitureGridHelper(global::Assets.Core.Models.Users.LocationModel locationModel, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid = null)
            : base(locationModel.Description, parentGrid)
        {
            CellSize = global::UnityEngine.Mathf.RoundToInt(_locationDescription.ChunkScale / _locationDescription.ChunkGridSize);
            GridSizeX = locationModel.Description.GridSizeX;
            GridSizeZ = locationModel.Description.GridSizeZ;
        }

        // PORTED_RVA: 0x4c7c944
        public override global::UnityEngine.Vector3 GetGridCellPosition(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            float height = ParentGrid != null && ParentGrid.GridContainsElement(cellCoords) ? FloorHeight : 0f;
            return _locationDescription.GridPointToReal(cellCoords.X, cellCoords.Z) + global::UnityEngine.Vector3.up * height;
        }
    }
}
