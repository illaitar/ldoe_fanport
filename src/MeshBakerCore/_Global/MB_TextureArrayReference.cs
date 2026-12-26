// PORTED_CLASS: MB_TextureArrayReference
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

[Serializable]
public class MB_TextureArrayReference
{
    public string texFromatSetName;
    public Texture2DArray texArray;

    // PORTED_RVA: 0x8cc9ec8
    public MB_TextureArrayReference(string formatSetName, Texture2DArray ta)
    {
        texFromatSetName = formatSetName;
        texArray = ta;
    }
}
