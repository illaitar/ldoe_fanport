// PORTED_CLASS: Location.GeneratorController.SwampGeneratorController.PoiTextureAnchor
using UnityEngine;

namespace Location.GeneratorController.SwampGeneratorController
{
    public static class PoiTextureAnchor
    {
        // PORTED_RVA: 0x5592278
        public static Vector2 Resolve(Vector2 poiWorldXZ, float rotationDegrees, Vector3 boundingCircleOrigin)
        {
            Quaternion rot = Quaternion.Euler(0f, rotationDegrees, 0f);
            Vector3 rotated = rot * new Vector3(boundingCircleOrigin.x, 0f, boundingCircleOrigin.z);
            return new Vector2(poiWorldXZ.x + rotated.x, poiWorldXZ.y + rotated.z);
        }
    }
}
