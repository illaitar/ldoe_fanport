// PORTED_CLASS: TextureMorphing
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class TextureMorphing
{
    private static readonly int _srcTexID;
    private static readonly int _lerpCoefID;
    private static readonly int _channelMaskID;

    // PORTED_RVA: 0x44c1510
    public static void Lerp(ref global::UnityEngine.RenderTexture src, float lerpCoef, global::UnityEngine.Material morphingMaterial, global::UnityEngine.Vector4 channelMask, global::UnityEngine.RenderTextureFormat format)
    {
        SetMorphingProperty(src, lerpCoef, morphingMaterial, channelMask);
        global::UnityEngine.RenderTexture temp = global::UnityEngine.RenderTexture.GetTemporary(src.width, src.height, 0, format, global::UnityEngine.RenderTextureReadWrite.Default);
        global::UnityEngine.Graphics.Blit(src, temp, morphingMaterial);
        src.DiscardContents();
        global::UnityEngine.Graphics.Blit(temp, src);
        global::UnityEngine.RenderTexture.ReleaseTemporary(temp);
    }

    // PORTED_RVA: 0x44c167c
    private static void SetMorphingProperty(global::UnityEngine.RenderTexture src, float lerpCoef, global::UnityEngine.Material morphingMaterial, global::UnityEngine.Vector4 channelMask)
    {
        morphingMaterial.SetTexture(_srcTexID, src);
        morphingMaterial.SetFloat(_lerpCoefID, lerpCoef);
        morphingMaterial.SetVector(_channelMaskID, channelMask);
    }

    // PORTED_RVA: 0x44c1768
    public TextureMorphing()
    {
    }

    // PORTED_RVA: 0x44c1770
    static TextureMorphing()
    {
        _srcTexID = global::UnityEngine.Shader.PropertyToID("_SrcTex");
        _lerpCoefID = global::UnityEngine.Shader.PropertyToID("_LerpCoef");
        _channelMaskID = global::UnityEngine.Shader.PropertyToID("_ChannelMask");
    }
}
