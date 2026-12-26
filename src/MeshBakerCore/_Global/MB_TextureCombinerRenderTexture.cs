#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Diagnostics;
using DigitalOpus.MB.Core;
using UnityEngine;

public class MB_TextureCombinerRenderTexture
{
    public MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info;
    private Material mat;
    private RenderTexture _destinationTexture;
    private Camera myCamera;
    private int _padding;
    private bool _isNormalMap;
    private bool _fixOutOfBoundsUVs;
    private bool _doRenderAtlas;
    private Rect[] rs;
    private List<MB_TexSet> textureSets;
    private int indexOfTexSetToRender;
    private ShaderTextureProperty _texPropertyName;
    private MB3_TextureCombinerNonTextureProperties _resultMaterialTextureBlender;
    private Texture2D targTex;

    // PORTED_RVA: 0x8cd59f0
    public Texture2D DoRenderAtlas(GameObject gameObject, int width, int height, int padding, Rect[] rss, List<MB_TexSet> textureSetss, int indexOfTexSetToRenders, ShaderTextureProperty texPropertyname, MB3_TextureCombinerNonTextureProperties resultMaterialTextureBlender, bool isNormalMap, bool fixOutOfBoundsUVs, bool considerNonTextureProperties, MB3_TextureCombiner texCombiner, MB2_LogLevel LOG_LEV)
    {
        LOG_LEVEL = LOG_LEV;
        textureSets = textureSetss;
        indexOfTexSetToRender = indexOfTexSetToRenders;
        _texPropertyName = texPropertyname;
        _padding = padding;
        _isNormalMap = isNormalMap;
        _fixOutOfBoundsUVs = fixOutOfBoundsUVs;
        _resultMaterialTextureBlender = resultMaterialTextureBlender;
        rs = rss;
        Shader shader = _isNormalMap ? Shader.Find("MeshBaker/NormalMapShader") : Shader.Find("MeshBaker/AlbedoShader");
        if (shader == null)
        {
            UnityEngine.Debug.LogError("Could not find shader for RenderTexture. Try reimporting mesh baker");
            return null;
        }
        mat = new Material(shader);
        _destinationTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        _destinationTexture.filterMode = FilterMode.Point;
        myCamera = gameObject.GetComponent<Camera>();
        myCamera.orthographic = true;
        myCamera.orthographicSize = height >> 1;
        myCamera.aspect = (float)width / (float)height;
        myCamera.targetTexture = _destinationTexture;
        myCamera.clearFlags = CameraClearFlags.SolidColor;
        Transform t = myCamera.GetComponent<Transform>();
        t.localPosition = new Vector3(width * 0.5f, height * 0.5f, 3f);
        t.localRotation = Quaternion.Euler(0f, 180f, 180f);
        _doRenderAtlas = true;
        if (LOG_LEVEL >= MB2_LogLevel.debug)
        {
            UnityEngine.Debug.Log(string.Format("Begin Camera.Render destTex w={0} h={1} camPos={2} camSize={3} camAspect={4}", width, height, t.localPosition, myCamera.orthographicSize, myCamera.aspect.ToString("f5")));
        }
        myCamera.Render();
        _doRenderAtlas = false;
        MB_Utility.Destroy(mat);
        MB_Utility.Destroy(_destinationTexture);
        if (LOG_LEVEL >= MB2_LogLevel.debug)
        {
            UnityEngine.Debug.Log("Finished Camera.Render ");
        }
        Texture2D tempTex = targTex;
        targTex = null;
        if (tempTex == null)
        {
            UnityEngine.Debug.LogError(" Generated atlas was null. This can happen when using HDRP. Try using the Texture Packer 'Mesh Baker Texture Packer Fast V2' ");
        }
        return tempTex;
    }

    // PORTED_RVA: 0x8cd6094
    public void OnRenderObject()
    {
        if (!_doRenderAtlas)
        {
            return;
        }
        Stopwatch sw = new Stopwatch();
        sw.Start();
        bool yIsFlipped = YisFlipped(LOG_LEVEL);
        for (int i = 0; i < rs.Length; i++)
        {
            MeshBakerMaterialTexture source = textureSets[i].ts[indexOfTexSetToRender];
            Texture2D tx = source.GetTexture2D();
            if (LOG_LEVEL >= MB2_LogLevel.trace && tx != null)
            {
                UnityEngine.Debug.Log("Added " + tx + " to atlas w=" + tx.width + " h=" + tx.height + " offset=" + source.matTilingRect.min + " scale=" + source.matTilingRect.size + " rect=" + rs[i] + " padding=" + _padding);
            }
            CopyScaledAndTiledToAtlas(textureSets[i], source, textureSets[i].obUVoffset, textureSets[i].obUVscale, rs[i], _texPropertyName, _resultMaterialTextureBlender, yIsFlipped);
        }
        sw.Stop();
        sw.Start();
        if (LOG_LEVEL >= MB2_LogLevel.debug)
        {
            UnityEngine.Debug.Log("Total time for Graphics.DrawTexture calls " + sw.ElapsedMilliseconds.ToString("f5"));
            UnityEngine.Debug.Log("Copying RenderTexture to Texture2D. destW" + _destinationTexture.width + " destH" + _destinationTexture.height);
        }
        Texture2D tempTexture = new Texture2D(_destinationTexture.width, _destinationTexture.height, TextureFormat.ARGB32, true, false);
        ConvertRenderTextureToTexture2D(_destinationTexture, yIsFlipped, false, LOG_LEVEL, tempTexture);
        myCamera.targetTexture = null;
        targTex = tempTexture;
        if (LOG_LEVEL >= MB2_LogLevel.debug)
        {
            UnityEngine.Debug.Log("Total time to copy RenderTexture to Texture2D " + sw.ElapsedMilliseconds.ToString("f5"));
        }
    }

    // PORTED_RVA: 0x8cd745c
    public static void ConvertRenderTextureToTexture2D(RenderTexture _destinationTexture, bool yIsFlipped, bool doLinearColorSpace, MB2_LogLevel LOG_LEVEL, Texture2D tempTexture)
    {
        RenderTexture oldActive = RenderTexture.active;
        RenderTexture.active = _destinationTexture;
        int xblocks = Mathf.CeilToInt((float)_destinationTexture.width / 512f);
        int yblocks = Mathf.CeilToInt((float)_destinationTexture.height / 512f);
        if (xblocks == 0 || yblocks == 0)
        {
            if (LOG_LEVEL >= MB2_LogLevel.trace)
            {
                UnityEngine.Debug.Log("Copying all in one shot");
            }
            tempTexture.ReadPixels(new Rect(0f, 0f, _destinationTexture.width, _destinationTexture.height), 0, 0, true);
        }
        else
        {
            if (LOG_LEVEL >= MB2_LogLevel.trace)
            {
                UnityEngine.Debug.Log("yIsFlipped copying blocks");
            }
            if (!yIsFlipped)
            {
                for (int x = 0; x < xblocks; x++)
                {
                    for (int y = 0; y < yblocks; y++)
                    {
                        tempTexture.ReadPixels(new Rect(x * 512, y * 512, 512f, 512f), x * 512, y * 512, true);
                    }
                }
            }
            else
            {
                for (int x = 0; x < xblocks; x++)
                {
                    for (int y = 0; y < yblocks; y++)
                    {
                        tempTexture.ReadPixels(new Rect(x * 512, _destinationTexture.height - 512 - y * 512, 512f, 512f), x * 512, y * 512, true);
                    }
                }
            }
        }
        RenderTexture.active = oldActive;
        tempTexture.Apply();
        if (LOG_LEVEL >= MB2_LogLevel.trace && tempTexture.height <= 16 && tempTexture.width <= 16)
        {
            _printTexture(tempTexture);
        }
    }

    // PORTED_RVA: 0x8cd6940
    public static bool YisFlipped(MB2_LogLevel LOG_LEVEL)
    {
        string graphicsDeviceVersion = SystemInfo.graphicsDeviceVersion.ToLower();
        bool flipY = MBVersion.GraphicsUVStartsAtTop();
        if (LOG_LEVEL == MB2_LogLevel.debug)
        {
            UnityEngine.Debug.Log("Graphics device version is: " + graphicsDeviceVersion + " flipY:" + flipY);
        }
        return flipY;
    }

    // PORTED_RVA: 0x8cd6a54
    private void CopyScaledAndTiledToAtlas(MB_TexSet texSet, MeshBakerMaterialTexture source, Vector2 obUVoffset, Vector2 obUVscale, Rect rec, ShaderTextureProperty texturePropertyName, MB3_TextureCombinerNonTextureProperties resultMatTexBlender, bool yIsFlipped)
    {
        Rect destRect = rec;
        myCamera.backgroundColor = resultMatTexBlender.GetColorForTemporaryTexture(texSet.matsAndGOs.mats[0].mat, texturePropertyName);
        destRect.y = 1f - (destRect.y + destRect.height);
        destRect.x *= _destinationTexture.width;
        destRect.y *= _destinationTexture.height;
        destRect.width *= _destinationTexture.width;
        destRect.height *= _destinationTexture.height;

        Rect srcRect = texSet.ts[indexOfTexSetToRender].GetEncapsulatingSamplingRect().GetRect();
        int pad = _padding;
        Texture2D tx = source.GetTexture2D();
        TextureWrapMode oldWrap = tx.wrapMode;
        if (srcRect.width == 1f && srcRect.height == 1f && srcRect.x == 0f && srcRect.y == 0f)
        {
            tx.wrapMode = TextureWrapMode.Clamp;
        }
        else
        {
            tx.wrapMode = TextureWrapMode.Repeat;
        }
        if (LOG_LEVEL >= MB2_LogLevel.trace)
        {
            UnityEngine.Debug.Log("DrawTexture tex=" + tx.name + " destRect=" + destRect + " srcRect=" + srcRect + " Mat=" + mat);
        }

        Rect topDest = new Rect(destRect.x, destRect.y - pad, destRect.width, _padding);
        Rect topSrc = new Rect(srcRect.x, srcRect.y + 1f - 1f / tx.height, srcRect.width, 1f / tx.height);

        RenderTexture oldActive = RenderTexture.active;
        RenderTexture.active = _destinationTexture;

        Graphics.DrawTexture(topDest, tx, topSrc, 0, 0, 0, 0, mat);

        Rect botDest = new Rect(destRect.x, destRect.y + destRect.height, destRect.width, _padding);
        Rect botSrc = new Rect(srcRect.x, srcRect.y, srcRect.width, 1f / tx.height);
        Graphics.DrawTexture(botDest, tx, botSrc, 0, 0, 0, 0, mat);

        Rect leftDest = new Rect(destRect.x - pad, destRect.y, _padding, destRect.height);
        Rect leftSrc = new Rect(srcRect.x, srcRect.y, 1f / tx.width, srcRect.height);
        Graphics.DrawTexture(leftDest, tx, leftSrc, 0, 0, 0, 0, mat);

        Rect rightDest = new Rect(destRect.x + destRect.width, destRect.y, _padding, destRect.height);
        Rect rightSrc = new Rect(srcRect.x + 1f - 1f / tx.width, srcRect.y, 1f / tx.width, srcRect.height);
        Graphics.DrawTexture(rightDest, tx, rightSrc, 0, 0, 0, 0, mat);

        Rect tlDest = new Rect(destRect.x - pad, destRect.y - pad, _padding, _padding);
        Rect tlSrc = new Rect(srcRect.x, srcRect.y + 1f - 1f / tx.height, 1f / tx.width, 1f / tx.height);
        Graphics.DrawTexture(tlDest, tx, tlSrc, 0, 0, 0, 0, mat);

        Rect trDest = new Rect(destRect.x + destRect.width, destRect.y - pad, _padding, _padding);
        Rect trSrc = new Rect(srcRect.x + 1f - 1f / tx.width, srcRect.y + 1f - 1f / tx.height, 1f / tx.width, 1f / tx.height);
        Graphics.DrawTexture(trDest, tx, trSrc, 0, 0, 0, 0, mat);

        Rect blDest = new Rect(destRect.x - pad, destRect.y + destRect.height, _padding, _padding);
        Rect blSrc = new Rect(srcRect.x, srcRect.y, 1f / tx.width, 1f / tx.height);
        Graphics.DrawTexture(blDest, tx, blSrc, 0, 0, 0, 0, mat);

        Rect brDest = new Rect(destRect.x + destRect.width, destRect.y + destRect.height, _padding, _padding);
        Rect brSrc = new Rect(srcRect.x + 1f - 1f / tx.width, srcRect.y, 1f / tx.width, 1f / tx.height);
        Graphics.DrawTexture(brDest, tx, brSrc, 0, 0, 0, 0, mat);

        Graphics.DrawTexture(destRect, tx, srcRect, 0, 0, 0, 0, mat);

        RenderTexture.active = oldActive;
        tx.wrapMode = oldWrap;
    }

    // PORTED_RVA: 0x8cd7860
    private static void _printTexture(Texture2D t)
    {
        if (t.width * t.height > 100)
        {
            UnityEngine.Debug.Log("Not printing texture too large.");
            return;
        }
        Color32[] pixels = t.GetPixels32();
        string s = "";
        for (int y = 0; y < t.height; y++)
        {
            for (int x = 0; x < t.width; x++)
            {
                s = s + pixels[y * t.width + x] + ", ";
            }
            s += "\n";
        }
        UnityEngine.Debug.Log(s);
    }

    // PORTED_RVA: 0x8cd7bb8
    public MB_TextureCombinerRenderTexture()
    {
    }
}
