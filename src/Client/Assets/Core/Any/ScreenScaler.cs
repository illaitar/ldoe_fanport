// PORTED_CLASS: Assets.Core.Any.ScreenScaler
using UnityEngine;

namespace Assets.Core.Any
{
    public class ScreenScaler
    {
        // PORTED_RVA: 0x532491c
        public static float GetCanvasScaleX(Camera camera, int canvasWidth)
        {
            float halfWidth = camera.ScreenToWorldPoint(new Vector3(camera.pixelWidth, 0f, 0f)).x - camera.transform.position.x;
            return (halfWidth + halfWidth) / canvasWidth;
        }

        // PORTED_RVA: 0x5324994
        public static float GetCanvasScaleY(Camera camera, int canvasHeight)
        {
            float halfHeight = camera.ScreenToWorldPoint(new Vector3(0f, camera.pixelHeight, 0f)).y - camera.transform.position.y;
            return (halfHeight + halfHeight) / canvasHeight;
        }

        // PORTED_RVA: 0x5324a0c
        public static Vector3 GetCanvasScale(Camera camera, int canvasWidth)
        {
            float scale = GetCanvasScaleY(camera, canvasWidth);
            return new Vector3(scale, scale, scale);
        }

        // PORTED_RVA: 0x5324a24
        public ScreenScaler()
        {
        }
    }
}
