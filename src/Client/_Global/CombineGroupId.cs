// PORTED_CLASS: CombineGroupId
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public readonly struct CombineGroupId
{
    public readonly global::UnityEngine.Material _material1;
    public readonly global::UnityEngine.Material _material2;
    public readonly global::UnityEngine.Material _material3;
    public readonly global::UnityEngine.Material _material4;
    public readonly int Layer;
    private readonly int _materialId1;
    private readonly int _materialId2;
    private readonly int _materialId3;
    private readonly int _materialId4;

    public bool IsMaterialsArray
    {
        // PORTED_RVA: 0x44a57f8
        get => _material2 != null || _material3 != null || _material4 != null;
    }

    public global::UnityEngine.Material FirstMaterial
    {
        // PORTED_RVA: 0x44a5de4
        get => _material1;
    }

    public global::UnityEngine.Material[] MaterialsArray
    {
        // PORTED_RVA: 0x44a5820
        get
        {
            if (_material4 != null)
            {
                return new[] { _material1, _material2, _material3, _material4 };
            }
            if (_material3 != null)
            {
                return new[] { _material1, _material2, _material3 };
            }
            if (_material2 != null)
            {
                return new[] { _material1, _material2 };
            }
            if (_material1 != null)
            {
                return new[] { _material1 };
            }
            return global::System.Array.Empty<global::UnityEngine.Material>();
        }
    }

    // PORTED_RVA: 0x44a5b00
    public CombineGroupId(global::UnityEngine.Material[] materials, int layer)
    {
        switch (materials.Length)
        {
            case 0:
                _material1 = null;
                _material2 = null;
                _material3 = null;
                _material4 = null;
                break;
            case 1:
                _material1 = materials[0];
                _material2 = null;
                _material3 = null;
                _material4 = null;
                break;
            case 2:
                _material1 = materials[0];
                _material2 = materials[1];
                _material3 = null;
                _material4 = null;
                break;
            case 3:
                _material1 = materials[0];
                _material2 = materials[1];
                _material3 = materials[2];
                _material4 = null;
                break;
            case 4:
                _material1 = materials[0];
                _material2 = materials[1];
                _material3 = materials[2];
                _material4 = materials[3];
                break;
            default:
                throw new global::System.Exception("Materials overflow!");
        }
        Layer = layer;
        _materialId1 = GetMaterialId(_material1);
        _materialId2 = GetMaterialId(_material2);
        _materialId3 = GetMaterialId(_material3);
        _materialId4 = GetMaterialId(_material4);
    }

    // PORTED_RVA: 0x44a5d54
    public bool Equals(global::CombineGroupId combineGroupId)
    {
        return Layer == combineGroupId.Layer
            && _materialId1 == combineGroupId._materialId1
            && _materialId2 == combineGroupId._materialId2
            && _materialId3 == combineGroupId._materialId3
            && _materialId4 == combineGroupId._materialId4;
    }

    // PORTED_RVA: 0x44a5db0
    public override int GetHashCode()
    {
        return ((((_materialId1 * 397 ^ _materialId2) * 397 ^ _materialId3) * 397 ^ _materialId4) * 397 ^ Layer);
    }

    // PORTED_RVA: 0x44a5d44
    private static int GetMaterialId(global::UnityEngine.Material material)
    {
        return material != null ? material.GetInstanceID() : 0;
    }
}
