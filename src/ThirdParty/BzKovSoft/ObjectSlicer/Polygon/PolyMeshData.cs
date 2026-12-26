// PORTED_CLASS: BzKovSoft.ObjectSlicer.Polygon.PolyMeshData
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.Polygon
{
    public class PolyMeshData
    {
        public Vector3[] vertices;
        public Vector3[] normals;
        public Vector2[] uv;
        public int[] triangles;
        public BoneWeight[] boneWeights;
        public Vector4[] tangents;

        // PORTED_RVA: 0x95a8180
        public PolyMeshData()
        {
        }
    }
}
