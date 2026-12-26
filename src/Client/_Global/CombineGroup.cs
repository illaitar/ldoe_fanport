// PORTED_CLASS: CombineGroup
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public sealed class CombineGroup : global::System.IDisposable
{
    private readonly global::System.Collections.Generic.List<global::ICombinedMeshRendererLowLevelApi> _renderers =
        new global::System.Collections.Generic.List<global::ICombinedMeshRendererLowLevelApi>();
    private global::UnityEngine.GameObject _gameObject;
    private global::UnityEngine.Mesh _combinedMesh;
    private bool _isDirty;

    public bool IsEmpty
    {
        // PORTED_RVA: 0x44a4eb0
        get => _renderers.Count == 0;
    }

    // PORTED_RVA: 0x44a4ca4
    public void Add(global::ICombinedMeshRendererLowLevelApi renderer)
    {
        _renderers.Add(renderer);
        _isDirty = true;
    }

    // PORTED_RVA: 0x44a4e4c
    public void Remove(global::ICombinedMeshRendererLowLevelApi renderer)
    {
        _renderers.Remove(renderer);
        _isDirty = true;
    }

    // PORTED_RVA: 0x44a505c
    public void Recombine()
    {
        if (!_isDirty)
        {
            return;
        }
        if (_renderers.Count == 0)
        {
            return;
        }
        if (_renderers.Count == 1)
        {
            DestroyUnityObjects();
            _renderers[0].SetCombinedState(false);
            return;
        }
        var instances = new global::UnityEngine.CombineInstance[_renderers.Count];
        int totalVertices = 0;
        for (int i = 0; i < instances.Length; i++)
        {
            global::ICombinedMeshRendererLowLevelApi renderer = _renderers[i];
            renderer.SetCombinedState(true);
            instances[i].mesh = renderer.Mesh;
            instances[i].transform = renderer.LocalToWorldMatrix;
            _ = instances[i].mesh.isReadable;
            totalVertices += instances[i].mesh.vertexCount;
        }
        if (_combinedMesh == null)
        {
            global::CombineGroupId groupId = _renderers[0].CombineGroupId;
            _combinedMesh = new global::UnityEngine.Mesh
            {
                indexFormat = totalVertices > 0xffff
                    ? global::UnityEngine.Rendering.IndexFormat.UInt32
                    : global::UnityEngine.Rendering.IndexFormat.UInt16
            };
            _gameObject = new global::UnityEngine.GameObject("CombineChunk")
            {
                layer = groupId.Layer,
                hideFlags = global::UnityEngine.HideFlags.HideInHierarchy
            };
            global::UnityEngine.Object.DontDestroyOnLoad(_gameObject);
            _gameObject.AddComponent<global::UnityEngine.MeshFilter>().sharedMesh = _combinedMesh;
            global::UnityEngine.MeshRenderer meshRenderer = _gameObject.AddComponent<global::UnityEngine.MeshRenderer>();
            if (!groupId.IsMaterialsArray)
            {
                meshRenderer.sharedMaterial = groupId.FirstMaterial;
            }
            else
            {
                meshRenderer.sharedMaterials = groupId.MaterialsArray;
            }
            meshRenderer.shadowCastingMode = global::UnityEngine.Rendering.ShadowCastingMode.On;
            meshRenderer.receiveShadows = true;
            meshRenderer.allowOcclusionWhenDynamic = false;
        }
        _combinedMesh.CombineMeshes(instances, true, true, false);
    }

    // PORTED_RVA: 0x44a4f00
    public void Dispose()
    {
        DestroyUnityObjects();
    }

    // PORTED_RVA: 0x44a56f0
    private void DestroyUnityObjects()
    {
        if (_gameObject != null)
        {
            global::UnityEngine.Object.Destroy(_gameObject);
            _gameObject = null;
        }
        if (_combinedMesh != null)
        {
            global::UnityEngine.Object.Destroy(_combinedMesh);
            _combinedMesh = null;
        }
    }

    // PORTED_RVA: 0x44a4c1c
    public CombineGroup()
    {
    }
}
