// PORTED_CLASS: MB_MultiMaterialTexArray
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MB_MultiMaterialTexArray
{
    public Material combinedMaterial;
    public List<MB_TexArraySlice> slices = new List<MB_TexArraySlice>();
    public List<MB_TexArrayForProperty> textureProperties = new List<MB_TexArrayForProperty>();

    // PORTED_RVA: 0x8cc9fa4
    public MB_MultiMaterialTexArray()
    {
    }
}
