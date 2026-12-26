// PORTED_CLASS: CombinedMeshRendererSession
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public readonly struct CombinedMeshRendererSession
{
    public readonly global::ICombinedMeshRendererLowLevelApi Renderer;
    public readonly global::CombineGroupId CombineGroupId;
    public readonly global::UnityEngine.Matrix4x4 LocalToWorldMatrix;
    public readonly global::UnityEngine.Mesh Mesh;

    // PORTED_RVA: 0x44a736c
    public CombinedMeshRendererSession(global::ICombinedMeshRendererLowLevelApi renderer, global::CombineGroupId combineGroupId, global::UnityEngine.Matrix4x4 localToWorldMatrix, global::UnityEngine.Mesh mesh)
    {
        Renderer = renderer;
        CombineGroupId = combineGroupId;
        LocalToWorldMatrix = localToWorldMatrix;
        Mesh = mesh;
    }
}
