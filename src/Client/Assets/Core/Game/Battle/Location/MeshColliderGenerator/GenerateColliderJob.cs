// PORTED_CLASS: Assets.Core.Game.Battle.Location.MeshColliderGenerator.GenerateColliderJob
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MeshColliderGenerator
{
    public struct GenerateColliderJob : global::Unity.Jobs.IJobFor
    {
        public global::Unity.Collections.NativeArray<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData> InputPoints;
        public int IndexOffset;
        public int ExecuteLimit;
        public float WallHeight;
        public global::Unity.Collections.NativeSlice<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData> OutputVertices;
        public global::Unity.Collections.NativeSlice<int> OutputTriangles;

        // PORTED_RVA: 0x4b79bdc
        public void Execute(int index)
        {
            global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData vertexData = InputPoints[index];
            int num = index * 2;
            OutputVertices[num] = new global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData(vertexData.Position, vertexData.Normal);
            OutputVertices[num + 1] = new global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.VertexData(vertexData.Position + global::UnityEngine.Vector3.up * WallHeight, vertexData.Normal);
            if (index < ExecuteLimit)
            {
                int num2 = index * 6;
                OutputTriangles[num2] = IndexOffset + num;
                OutputTriangles[num2 + 1] = IndexOffset + num + 1;
                OutputTriangles[num2 + 2] = IndexOffset + num + 2;
                OutputTriangles[num2 + 3] = IndexOffset + num + 2;
                OutputTriangles[num2 + 4] = IndexOffset + num + 1;
                OutputTriangles[num2 + 5] = IndexOffset + num + 3;
            }
        }
    }
}
