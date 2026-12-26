// PORTED_CLASS: MB3_AtlasPackerRenderTexture
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using DigitalOpus.MB.Core;
using UnityEngine;

[ExecuteInEditMode]
public class MB3_AtlasPackerRenderTexture : MonoBehaviour
{
    private MB_TextureCombinerRenderTexture fastRenderer;
    private bool _doRenderAtlas;
    public int width;
    public int height;
    public int padding;
    public bool isNormalMap;
    public bool fixOutOfBoundsUVs;
    public bool considerNonTextureProperties;
    public MB3_TextureCombinerNonTextureProperties resultMaterialTextureBlender;
    public Rect[] rects;
    public List<MB_TexSet> textureSets;
    public int indexOfTexSetToRender;
    public ShaderTextureProperty texPropertyName;
    public MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info;

    // PORTED_RVA: 0x8cd7bc8
    public Texture2D OnRenderAtlas(MB3_TextureCombiner combiner)
    {
        fastRenderer = new MB_TextureCombinerRenderTexture();
        _doRenderAtlas = true;
        Texture2D atlas = fastRenderer.DoRenderAtlas(gameObject, width, height, padding, rects, textureSets, indexOfTexSetToRender, texPropertyName, resultMaterialTextureBlender, isNormalMap, fixOutOfBoundsUVs, considerNonTextureProperties, combiner, LOG_LEVEL);
        _doRenderAtlas = false;
        return atlas;
    }

    // PORTED_RVA: 0x8cd7ca8
    private void OnRenderObject()
    {
        if (_doRenderAtlas)
        {
            fastRenderer.OnRenderObject();
            _doRenderAtlas = false;
        }
    }

    // PORTED_RVA: 0x8cd7cd4
    public MB3_AtlasPackerRenderTexture()
    {
    }
}
