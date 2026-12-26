// PORTED_CLASS: Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MeshColliderGenerator
{
    public struct VertexData
    {
        public global::UnityEngine.Vector3 Position;
        public global::UnityEngine.Vector3 Normal;

        // PORTED_RVA: 0x4b7e680
        public static global::UnityEngine.Rendering.VertexAttributeDescriptor[] Layout => new global::UnityEngine.Rendering.VertexAttributeDescriptor[]
        {
            new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.Position, global::UnityEngine.Rendering.VertexAttributeFormat.Float32, 3, 0),
            new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.Normal, global::UnityEngine.Rendering.VertexAttributeFormat.Float32, 3, 0)
        };

        // PORTED_RVA: 0x4b7e670
        public VertexData(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 normal)
        {
            Position = position;
            Normal = normal;
        }
    }
}
