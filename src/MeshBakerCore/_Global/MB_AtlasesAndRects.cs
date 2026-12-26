// PORTED_CLASS: MB_AtlasesAndRects
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MB_AtlasesAndRects
{
    public Texture2D[] atlases;
    public List<MB_MaterialAndUVRect> mat2rect_map;
    public string[] texPropertyNames;

    // PORTED_RVA: 0x8cc9814
    public MB_AtlasesAndRects()
    {
    }
}
