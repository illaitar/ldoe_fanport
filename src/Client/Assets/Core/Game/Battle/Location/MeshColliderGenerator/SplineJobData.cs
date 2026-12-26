// PORTED_CLASS: Assets.Core.Game.Battle.Location.MeshColliderGenerator.SplineJobData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MeshColliderGenerator
{
    public class SplineJobData
    {
        public global::UnityEngine.Splines.Spline Spline;
        public global::UnityEngine.Transform Transform;
        public float Length;
        public int PointCount;
        public int VertexBufferStart;
        public int VertexBufferLength;
        public int IndexOffset;
        public int IndexBufferStart;
        public int IndexBufferLength;
        public global::System.Collections.Generic.List<float> SampleTValues;

        // PORTED_RVA: 0x4b7aa3c
        public SplineJobData()
        {
        }
    }
}
