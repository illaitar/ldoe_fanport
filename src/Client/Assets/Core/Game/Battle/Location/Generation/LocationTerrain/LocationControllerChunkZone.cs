// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkZone
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerChunkZone
    {
        public readonly float X1;
        public readonly float Z1;
        public readonly float X2;
        public readonly float Z2;
        public readonly global::UnityEngine.Rect ZoneRect;

        // PORTED_RVA: 0x4b49ee4
        public LocationControllerChunkZone(global::Assets.Core.Models.Location.ILocationSizeData sizeData, global::UnityEngine.Vector4 vector)
        {
            X1 = Mathf.RoundToInt((vector.x - sizeData.ChunksCountX * 0.5f) * sizeData.ChunkScale);
            Z1 = Mathf.RoundToInt((vector.y - sizeData.ChunksCountZ * 0.5f) * sizeData.ChunkScale);
            X2 = Mathf.RoundToInt((vector.z - sizeData.ChunksCountX * 0.5f + 1f) * sizeData.ChunkScale);
            Z2 = Mathf.RoundToInt((vector.w - sizeData.ChunksCountZ * 0.5f + 1f) * sizeData.ChunkScale);
            ZoneRect = new Rect(X1, Z1, X2 - X1, Z2 - Z1);
        }

        // PORTED_RVA: 0x4b4a5e0
        public void DrawGizmos()
        {
            Gizmos.DrawLine(new Vector3(X1, 0.1f, Z1), new Vector3(X1, 0.1f, Z2));
            Gizmos.DrawLine(new Vector3(X1, 0.1f, Z2), new Vector3(X2, 0.1f, Z2));
            Gizmos.DrawLine(new Vector3(X2, 0.1f, Z2), new Vector3(X2, 0.1f, Z1));
            Gizmos.DrawLine(new Vector3(X2, 0.1f, Z1), new Vector3(X1, 0.1f, Z1));
        }
    }
}
