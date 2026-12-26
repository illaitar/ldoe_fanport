// PORTED_CLASS: ClusterData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class ClusterData
{
    public global::GrassMeshData MeshData;
    public global::UnityEngine.Vector3 Position;
    public global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices;

    // PORTED_RVA: 0x44bb210
    public ClusterData()
    {
        vertices = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
    }

    // PORTED_RVA: 0x44bb2a0
    public ClusterData(global::GrassMeshData data, global::UnityEngine.Vector3 position)
    {
        MeshData = data;
        Position = position;
        vertices = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
    }
}
