// PORTED_CLASS: Assets.Core.Any.DebugBounds
using UnityEngine;

namespace Assets.Core.Any
{
    public class DebugBounds
    {
        // PORTED_RVA: 0x5318fa8
        public static void DrawBounds(Bounds bounds, float duration = 10f)
        {
            Vector3 center = bounds.center;
            Vector3 extents = bounds.extents;

            Vector3 frontTopLeft = new Vector3(center.x - extents.x, center.y + extents.y, center.z - extents.z);
            Vector3 frontTopRight = new Vector3(center.x + extents.x, center.y + extents.y, center.z - extents.z);
            Vector3 frontBottomLeft = new Vector3(center.x - extents.x, center.y - extents.y, center.z - extents.z);
            Vector3 frontBottomRight = new Vector3(center.x + extents.x, center.y - extents.y, center.z - extents.z);
            Vector3 backTopLeft = new Vector3(center.x - extents.x, center.y + extents.y, center.z + extents.z);
            Vector3 backTopRight = new Vector3(center.x + extents.x, center.y + extents.y, center.z + extents.z);
            Vector3 backBottomLeft = new Vector3(center.x - extents.x, center.y - extents.y, center.z + extents.z);
            Vector3 backBottomRight = new Vector3(center.x + extents.x, center.y - extents.y, center.z + extents.z);

            Debug.DrawLine(frontTopLeft, frontTopRight, Color.green, duration);
            Debug.DrawLine(frontTopRight, frontBottomRight, Color.green, duration);
            Debug.DrawLine(frontBottomRight, frontBottomLeft, Color.green, duration);
            Debug.DrawLine(frontBottomLeft, frontTopLeft, Color.green, duration);

            Debug.DrawLine(backTopLeft, backTopRight, Color.green, duration);
            Debug.DrawLine(backTopRight, backBottomRight, Color.green, duration);
            Debug.DrawLine(backBottomRight, backBottomLeft, Color.green, duration);
            Debug.DrawLine(backBottomLeft, backTopLeft, Color.green, duration);

            Debug.DrawLine(frontTopLeft, backTopLeft, Color.green, duration);
            Debug.DrawLine(frontTopRight, backTopRight, Color.green, duration);
            Debug.DrawLine(frontBottomRight, backBottomRight, Color.green, duration);
            Debug.DrawLine(frontBottomLeft, backBottomLeft, Color.green, duration);
        }

        // PORTED_RVA: 0x5319238
        public DebugBounds()
        {
        }
    }
}
