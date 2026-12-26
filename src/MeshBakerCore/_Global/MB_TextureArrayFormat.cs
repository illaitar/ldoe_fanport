// PORTED_CLASS: MB_TextureArrayFormat
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using DigitalOpus.MB.Core;
using UnityEngine;

[Serializable]
public class MB_TextureArrayFormat
{
    public string propertyName;
    public TextureFormat format;
    [Tooltip("The ammount of time Unity takes exploring different compression options to find the compressed version of a texture that most closely matches the original art.This is only used For iOS (and some Android formats)")]
    public MB_TextureCompressionQuality compressionQuality = MB_TextureCompressionQuality.normal;

    // PORTED_RVA: 0x8cca080
    public MB_TextureArrayFormat()
    {
    }
}
