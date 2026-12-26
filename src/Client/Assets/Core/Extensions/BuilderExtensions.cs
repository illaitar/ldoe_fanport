// PORTED_CLASS: Assets.Core.Extensions.BuilderExtensions
namespace Assets.Core.Extensions
{
    public static class BuilderExtensions
    {
        // PORTED_RVA: 0x5b5b584
        [global::System.Diagnostics.Conditional("LDOE_DEVELOP")]
        public static void DrawDebugBound(this global::Assets.Core.Models.Builder.Building.IFurnitureBuilding furniture, global::UnityEngine.Color color, float debugDuration = 10f, float boundModifier = 1f)
        {
            furniture.FurnitureDescription.CalcNecessaryPlace(furniture.X, furniture.Y, furniture.RotationIndex);
        }

        // PORTED_RVA: 0x5b5b7e0
        [global::System.Diagnostics.Conditional("LDOE_DEVELOP")]
        public static void DrawDebugBound(global::UnityEngine.RectInt rect, global::Assets.Core.Models.Location.LocationDescription locationDescription, global::UnityEngine.Color color, float debugDuration = 10f, float boundModifier = 1f)
        {
            for (int x = rect.xMin; x < rect.xMax; x++)
            {
                for (int y = rect.yMin; y <= rect.yMax; y++)
                {
                }
            }
        }

        // PORTED_RVA: 0x5b5b8c4
        [global::System.Diagnostics.Conditional("LDOE_DEVELOP")]
        public static void DrawDebugBound(int x, int z, global::Assets.Core.Models.Location.LocationDescription locationDescription, global::UnityEngine.Color color, float debugDuration = 10f, float boundModifier = 1f)
        {
            DrawDebugBound(new global::UnityEngine.Bounds(GetWorldPosition(x, z, locationDescription), global::UnityEngine.Vector3.one * 2f), color, debugDuration, boundModifier);
        }

        // PORTED_RVA: 0x5b5b9e0
        private static void DrawDebugBound(global::UnityEngine.Bounds bounds, global::UnityEngine.Color color, float debugDuration = 10f, float boundModifier = 1f)
        {
            float x1 = bounds.center.x + bounds.extents.z * boundModifier;
            float x2 = bounds.center.x - bounds.extents.z * boundModifier;
            float z1 = bounds.center.z + bounds.extents.x * boundModifier;
            float z2 = bounds.center.z - bounds.extents.x * boundModifier;
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x1, 1f, z2), new global::UnityEngine.Vector3(x2, 1f, z1), color, debugDuration);
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x2, 1f, z2), new global::UnityEngine.Vector3(x1, 1f, z1), color, debugDuration);
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x1, 1f, z2), new global::UnityEngine.Vector3(x2, 1f, z2), color, debugDuration);
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x1, 1f, z1), new global::UnityEngine.Vector3(x2, 1f, z1), color, debugDuration);
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x1, 1f, z2), new global::UnityEngine.Vector3(x1, 1f, z1), color, debugDuration);
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x2, 1f, z2), new global::UnityEngine.Vector3(x2, 1f, z1), color, debugDuration);
        }

        // PORTED_RVA: 0x5b5b9bc
        private static global::UnityEngine.Vector3 GetWorldPosition(int x, int z, global::Assets.Core.Models.Location.LocationDescription locationDescription)
        {
            return locationDescription.GridPointToReal(x, z);
        }
    }
}
