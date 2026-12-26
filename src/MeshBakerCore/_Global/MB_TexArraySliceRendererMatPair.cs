// PORTED_CLASS: MB_TexArraySliceRendererMatPair
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

[Serializable]
public class MB_TexArraySliceRendererMatPair
{
    public Material sourceMaterial;
    public GameObject renderer;

    // PORTED_RVA: 0x8cc98ac
    public MB_TexArraySliceRendererMatPair()
    {
    }
}
