// PORTED_CLASS: CombinedMeshRenderer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.AddComponentMenu("Mesh/Combined Mesh Renderer", 3)]
[global::UnityEngine.DisallowMultipleComponent]
[global::UnityEngine.ExecuteAlways]
[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshFilter))]
public class CombinedMeshRenderer : global::UnityEngine.MonoBehaviour, global::ICombinedMeshRendererLowLevelApi
{
    public const int MaxMaterials = 4;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.Material[] _materials;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.Material[] _combinedMaterials;
    private global::UnityEngine.MeshFilter _meshFilter;
    private global::UnityEngine.MeshRenderer _meshRenderer;
    private bool _registered;
    private uint _materialPropertyBlocksSetMask;
    private int _chunkX;
    private int _chunkY;

    bool global::ICombinedMeshRendererLowLevelApi.IsEnabled
    {
        // PORTED_RVA: 0x44a8cc0
        get => this != null && isActiveAndEnabled;
    }

    bool global::ICombinedMeshRendererLowLevelApi.IsSmallMesh
    {
        // PORTED_RVA: 0x44a8d3c
        get => IsSmallMesh(_meshFilter.sharedMesh);
    }

    global::CombineGroupId global::ICombinedMeshRendererLowLevelApi.CombineGroupId
    {
        // PORTED_RVA: 0x44a8d5c
        get => new global::CombineGroupId(_combinedMaterials, gameObject.layer);
    }

    bool global::ICombinedMeshRendererLowLevelApi.MaterialPropertyBlocksIsSet
    {
        // PORTED_RVA: 0x44a8dac
        get => _materialPropertyBlocksSetMask != 0;
    }

    global::UnityEngine.Matrix4x4 global::ICombinedMeshRendererLowLevelApi.LocalToWorldMatrix
    {
        // PORTED_RVA: 0x44a8dbc
        get => transform.localToWorldMatrix;
    }

    global::UnityEngine.Mesh global::ICombinedMeshRendererLowLevelApi.Mesh
    {
        // PORTED_RVA: 0x44a8e00
        get => _meshFilter.sharedMesh;
    }

    // PORTED_RVA: 0x44a8e18
    public CombinedMeshRenderer()
    {
    }

    // PORTED_RVA: 0x44a7fc8
    private static bool IsSmallMesh(global::UnityEngine.Mesh mesh)
    {
        return mesh == null || mesh.vertexCount < 33;
    }

    // PORTED_RVA: 0x44a8050
    public global::UnityEngine.Material GetSharedMaterial(int index)
    {
        if ((uint)index >= MaxMaterials)
        {
            throw new global::System.ArgumentOutOfRangeException("index");
        }
        return _combinedMaterials[index];
    }

    // PORTED_RVA: 0x44a80d0
    public void SetSharedMaterial(global::UnityEngine.Material material, int index)
    {
        if ((uint)index >= MaxMaterials)
        {
            throw new global::System.ArgumentOutOfRangeException("index");
        }

        if (_combinedMaterials[index] != material)
        {
            _combinedMaterials[index] = material;
            if (_meshRenderer != null)
            {
                if (_combinedMaterials.Length == 1)
                {
                    _meshRenderer.sharedMaterial = material;
                }
                else
                {
                    _meshRenderer.sharedMaterials = _combinedMaterials;
                }
            }
        }
    }

    // PORTED_RVA: 0x44a823c
    public global::UnityEngine.Material GetSharedMaterial()
    {
        return GetSharedMaterial(0);
    }

    // PORTED_RVA: 0x44a8244
    public void SetSharedMaterial(global::UnityEngine.Material material)
    {
        SetSharedMaterial(material, 0);
    }

    // PORTED_RVA: 0x44a824c
    public void SetPropertyBlock(global::UnityEngine.MaterialPropertyBlock properties)
    {
        if (properties == null || properties.isEmpty)
        {
            _materialPropertyBlocksSetMask &= 0x7fffffff;
            properties = null;
        }
        else
        {
            _materialPropertyBlocksSetMask |= 0x80000000;
        }

        if (_meshRenderer != null)
        {
            _meshRenderer.SetPropertyBlock(properties);
        }
    }

    // PORTED_RVA: 0x44a833c
    public void SetPropertyBlock(global::UnityEngine.MaterialPropertyBlock properties, int materialIndex)
    {
        if ((uint)materialIndex >= MaxMaterials)
        {
            throw new global::System.ArgumentOutOfRangeException("materialIndex");
        }

        if (properties == null || properties.isEmpty)
        {
            _materialPropertyBlocksSetMask &= ~(1u << materialIndex);
            properties = null;
        }
        else
        {
            _materialPropertyBlocksSetMask |= 1u << materialIndex;
        }

        if (_meshRenderer != null)
        {
            _meshRenderer.SetPropertyBlock(properties, materialIndex);
        }
    }

    // PORTED_RVA: 0x44a84a0
    public void GetPropertyBlock(global::UnityEngine.MaterialPropertyBlock properties)
    {
        if (_meshRenderer != null)
        {
            _meshRenderer.GetPropertyBlock(properties);
        }
    }

    // PORTED_RVA: 0x44a8538
    public void GetPropertyBlock(global::UnityEngine.MaterialPropertyBlock properties, int materialIndex)
    {
        if ((uint)materialIndex >= MaxMaterials)
        {
            throw new global::System.ArgumentOutOfRangeException("materialIndex");
        }

        if (_meshRenderer != null)
        {
            _meshRenderer.GetPropertyBlock(properties, materialIndex);
        }
    }

    // PORTED_RVA: 0x44a8628
    public bool HasPropertyBlock()
    {
        return _materialPropertyBlocksSetMask != 0;
    }

    // PORTED_RVA: 0x44a8638
    private void OnEnable()
    {
        if (_meshFilter == null)
        {
            _meshFilter = gameObject.GetComponent<global::UnityEngine.MeshFilter>();
        }

        if (_meshRenderer == null)
        {
            _meshRenderer = gameObject.GetComponent<global::UnityEngine.MeshRenderer>();
            if (_meshRenderer == null)
            {
                _meshRenderer = gameObject.AddComponent<global::UnityEngine.MeshRenderer>();
                if (_materials == null)
                {
                    _materials = new global::UnityEngine.Material[0];
                    _combinedMaterials = new global::UnityEngine.Material[0];
                    _meshRenderer.sharedMaterials = _combinedMaterials;
                    goto ConfigureRenderer;
                }
            }
            else if (_materials == null)
            {
                global::UnityEngine.Material[] sharedMaterials = _meshRenderer.sharedMaterials;
                _materials = new global::UnityEngine.Material[sharedMaterials.Length];
                _combinedMaterials = new global::UnityEngine.Material[sharedMaterials.Length];
                for (int i = 0; i < sharedMaterials.Length; i++)
                {
                    _materials[i] = sharedMaterials[i];
                }
                goto ConfigureRenderer;
            }

            if (_combinedMaterials == null)
            {
                _combinedMaterials = new global::UnityEngine.Material[_materials.Length];
            }
            else if (_materials.Length != _combinedMaterials.Length)
            {
                global::System.Array.Resize(ref _combinedMaterials, _materials.Length);
            }

        ConfigureRenderer:
            if (_combinedMaterials.Length > MaxMaterials)
            {
                throw new global::System.Exception("Materials overflow!");
            }

            _meshRenderer.hideFlags = global::UnityEngine.HideFlags.DontSaveInEditor;
            _meshRenderer.shadowCastingMode = global::UnityEngine.Rendering.ShadowCastingMode.On;
            _meshRenderer.receiveShadows = true;
            _meshRenderer.allowOcclusionWhenDynamic = false;

            for (int i = 0; i < _materials.Length; i++)
            {
                if (_combinedMaterials[i] == null)
                {
                    _combinedMaterials[i] = _materials[i];
                }
            }

            if (_combinedMaterials.Length == 1)
            {
                _meshRenderer.sharedMaterial = _combinedMaterials[0];
            }
            else
            {
                _meshRenderer.sharedMaterials = _combinedMaterials;
            }
        }

        if (!_registered)
        {
            _registered = true;
            global::CombineManager.Register(this);
        }
    }

    // PORTED_RVA: 0x44a8b4c
    private void OnDestroy()
    {
        if (_meshRenderer != null)
        {
            _meshRenderer.enabled = enabled;
            _meshRenderer.hideFlags = global::UnityEngine.HideFlags.None;
        }
    }

    // PORTED_RVA: 0x44a8bf8
    void global::ICombinedMeshRendererLowLevelApi.Unregister()
    {
        _registered = false;
        if (_meshRenderer != null)
        {
            _meshRenderer.enabled = false;
        }
    }

    // PORTED_RVA: 0x44a8c84
    void global::ICombinedMeshRendererLowLevelApi.SetChunk(int x, int y)
    {
        _chunkX = x;
        _chunkY = y;
    }

    // PORTED_RVA: 0x44a8c8c
    void global::ICombinedMeshRendererLowLevelApi.GetChunk(out int x, out int y)
    {
        x = _chunkX;
        y = _chunkY;
    }

    // PORTED_RVA: 0x44a8ca0
    void global::ICombinedMeshRendererLowLevelApi.SetCombinedState(bool isCombined)
    {
        _meshRenderer.enabled = !isCombined;
    }
}
