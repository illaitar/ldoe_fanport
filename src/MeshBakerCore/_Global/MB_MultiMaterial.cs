// PORTED_CLASS: MB_MultiMaterial
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MB_MultiMaterial
{
    public Material combinedMaterial;
    public bool considerMeshUVs;
    public List<Material> sourceMaterials = new List<Material>();

    // PORTED_RVA: 0x8cc9824
    public MB_MultiMaterial()
    {
    }
}
