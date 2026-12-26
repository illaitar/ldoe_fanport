// PORTED_CLASS: RoadGenerator.RoadGeneratorUtility
using UnityEngine;

namespace RoadGenerator
{
    public static class RoadGeneratorUtility
    {
        // PORTED_RVA: 0x54444ec
        private static Vector3[] ExpandQuad(Vector3[] originalCorners, float offset)
        {
            Vector3 center = (Vector3.zero + originalCorners[0] + originalCorners[1] + originalCorners[2] + originalCorners[3]) * 0.25f;
            Vector3[] array = new Vector3[4];
            for (int i = 0; i < 4; i++)
            {
                Vector3 normalized = (originalCorners[i] - center).normalized;
                array[i] = originalCorners[i] + normalized * offset;
            }
            return array;
        }

        // PORTED_RVA: 0x5444970
        private static Vector3[] GetFrustumCorners(Camera cam, float clipPlane)
        {
            Vector3[] array = new Vector3[4];
            Plane plane = new Plane(Vector3.up, Vector3.zero);
            Ray[] array2 = new Ray[4]
            {
                cam.ViewportPointToRay(new Vector3(0f, 0f, clipPlane)),
                cam.ViewportPointToRay(new Vector3(0f, 1f, clipPlane)),
                cam.ViewportPointToRay(new Vector3(1f, 0f, clipPlane)),
                cam.ViewportPointToRay(new Vector3(1f, 1f, clipPlane))
            };
            for (int i = 0; i < 4; i++)
            {
                if (plane.Raycast(array2[i], out float enter))
                {
                    array[i] = array2[i].GetPoint(enter);
                }
            }
            return array;
        }
    }
}
