// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderGridHelpers.WallGridHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder.BuilderGridHelpers
{
    public class WallGridHelper : global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.BuildingGridHelperBase
    {
        // PORTED_RVA: 0x4c7caac
        public WallGridHelper(global::Assets.Core.Models.Users.LocationModel locationModel, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid = null)
            : base(locationModel.Description, parentGrid)
        {
            CellSize = global::UnityEngine.Mathf.RoundToInt(_locationDescription.ChunkScale * 0.5f / _locationDescription.ChunkGridSize);
            GridSizeX = locationModel.BuilderModel.WallGrid.SizeX;
            GridSizeZ = locationModel.BuilderModel.WallGrid.SizeY;
        }

        // PORTED_RVA: 0x4c7cdac
        public override global::Assets.Core.Game.Battle.Builder.BuilderCellCoords GetGridCellCoords(global::UnityEngine.Vector3 groundPosition)
        {
            global::Assets.Core.Game.Battle.Builder.BuilderCellCoords result = new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(0, 0);
            global::Assets.Core.Game.Battle.Builder.BuilderCellCoords parentCoords = ParentGrid.GetGridCellCoords(groundPosition);
            float minDistance = float.MaxValue;
            for (int i = 0; i < 4; i++)
            {
                global::Assets.Core.Game.Battle.Builder.BuilderCellCoords wallCoords = global::Assets.Core.Game.Battle.Builder.BuilderGridWall.GetWallCoords(parentCoords, i);
                float distance = global::UnityEngine.Vector3.Distance(groundPosition, GetGridCellPosition(wallCoords));
                if (distance < minDistance)
                {
                    minDistance = distance;
                    result = wallCoords;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4c7cef4
        public override global::UnityEngine.Vector3 GetGridCellPosition(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return _locationDescription.WallGridPointToReal(cellCoords.X, cellCoords.Z, CellSize);
        }
    }
}
