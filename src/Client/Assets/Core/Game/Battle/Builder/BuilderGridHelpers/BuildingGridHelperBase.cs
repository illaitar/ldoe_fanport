// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderGridHelpers.BuildingGridHelperBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder.BuilderGridHelpers
{
    public abstract class BuildingGridHelperBase : global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.IBuildingGridHelper
    {
        protected readonly global::Assets.Core.Models.Location.LocationDescription _locationDescription;
        // PORTED_RVA: 0x4c7c63c
        public int CellSize { get; protected set; }
        // PORTED_RVA: 0x4c7c64c
        public int GridSizeX { get; protected set; }
        // PORTED_RVA: 0x4c7c65c
        public int GridSizeZ { get; protected set; }
        // PORTED_RVA: 0x4c7c66c
        public global::Assets.Core.Game.Battle.Builder.BuilderGrid ParentGrid { get; private set; }

        // PORTED_RVA: 0x4c7c67c
        protected BuildingGridHelperBase(global::Assets.Core.Models.Location.LocationDescription description, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid)
        {
            _locationDescription = description;
            ParentGrid = parentGrid;
        }

        // PORTED_RVA: 0x4c7c6c0
        public virtual global::Assets.Core.Game.Battle.Builder.BuilderCellCoords GetGridCellCoords(global::UnityEngine.Vector3 groundPosition)
        {
            return _locationDescription.RealPointToGrid(groundPosition);
        }

        // PORTED_RVA: 0x4c7c6d8
        public virtual global::UnityEngine.Vector3 GetGridCellPosition(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return _locationDescription.GridPointToReal(cellCoords.X, cellCoords.Z, CellSize);
        }
    }
}
