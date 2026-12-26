// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderGridHelpers.FoundationGridHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder.BuilderGridHelpers
{
    public class FoundationGridHelper : global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.BuildingGridHelperBase
    {
        // PORTED_RVA: 0x4c7c700
        public FoundationGridHelper(global::Assets.Core.Models.Location.LocationDescription locationDescription, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid = null)
            : base(locationDescription, parentGrid)
        {
            CellSize = global::UnityEngine.Mathf.RoundToInt(_locationDescription.ChunkScale / _locationDescription.ChunkGridSize);
            GridSizeX = locationDescription.GridSizeX;
            GridSizeZ = locationDescription.GridSizeZ;
        }
    }
}
