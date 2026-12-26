// PORTED_CLASS: GrassMeshData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public abstract class GrassMeshData
{
    // PORTED_RVA: 0x44bb360
    protected GrassMeshData()
    {
    }

    public abstract void AddData(global::System.Collections.Generic.List<global::UnityEngine.Vector3> ver, global::Prefabs.GlobalMapScreen.FBX.Scripts.GrassData grassData);

    public abstract global::UnityEngine.Mesh CreateMesh();
}
