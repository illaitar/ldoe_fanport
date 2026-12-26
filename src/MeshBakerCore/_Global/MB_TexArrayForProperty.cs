// PORTED_CLASS: MB_TexArrayForProperty
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;

[Serializable]
public class MB_TexArrayForProperty
{
    public string texPropertyName;
    public MB_TextureArrayReference[] formats = new MB_TextureArrayReference[0];

    // PORTED_RVA: 0x8cc9f0c
    public MB_TexArrayForProperty(string name, MB_TextureArrayReference[] texRefs)
    {
        texPropertyName = name;
        formats = texRefs;
    }
}
