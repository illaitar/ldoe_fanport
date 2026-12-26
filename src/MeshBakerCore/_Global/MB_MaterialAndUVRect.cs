// PORTED_CLASS: MB_MaterialAndUVRect
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using DigitalOpus.MB.Core;
using UnityEngine;

[Serializable]
public class MB_MaterialAndUVRect
{
    public Material material;
    public Rect atlasRect;
    public string srcObjName;
    public int textureArraySliceIdx = -1;
    public bool allPropsUseSameTiling = true;
    public Rect allPropsUseSameTiling_sourceMaterialTiling;
    public Rect allPropsUseSameTiling_samplingEncapsulatinRect;
    public Rect propsUseDifferntTiling_srcUVsamplingRect;
    public List<GameObject> objectsThatUse;
    public MB_TextureTilingTreatment tilingTreatment = MB_TextureTilingTreatment.unknown;

    // PORTED_RVA: 0x8cca548
    public MB_MaterialAndUVRect(Material mat, Rect destRect, bool allPropsUseSameTiling, Rect sourceMaterialTiling, Rect samplingEncapsulatingRect, Rect srcUVsamplingRect, MB_TextureTilingTreatment treatment, string objName)
    {
        material = mat;
        atlasRect = destRect;
        tilingTreatment = treatment;
        this.allPropsUseSameTiling = allPropsUseSameTiling;
        allPropsUseSameTiling_sourceMaterialTiling = sourceMaterialTiling;
        allPropsUseSameTiling_samplingEncapsulatinRect = samplingEncapsulatingRect;
        propsUseDifferntTiling_srcUVsamplingRect = srcUVsamplingRect;
        srcObjName = objName;
    }

    // PORTED_RVA: 0x8cca634
    public override int GetHashCode()
    {
        return material.GetInstanceID() ^ allPropsUseSameTiling_samplingEncapsulatinRect.GetHashCode() ^ propsUseDifferntTiling_srcUVsamplingRect.GetHashCode();
    }

    // PORTED_RVA: 0x8cca754
    public override bool Equals(object obj)
    {
        if (!(obj is MB_MaterialAndUVRect))
        {
            return false;
        }
        MB_MaterialAndUVRect b = (MB_MaterialAndUVRect)obj;
        if (material == b.material && allPropsUseSameTiling_samplingEncapsulatinRect == b.allPropsUseSameTiling_samplingEncapsulatinRect && allPropsUseSameTiling_sourceMaterialTiling == b.allPropsUseSameTiling_sourceMaterialTiling && allPropsUseSameTiling == b.allPropsUseSameTiling)
        {
            return propsUseDifferntTiling_srcUVsamplingRect == b.propsUseDifferntTiling_srcUVsamplingRect;
        }
        return false;
    }

    // PORTED_RVA: 0x8cca930
    public Rect GetEncapsulatingRect()
    {
        if (allPropsUseSameTiling)
        {
            return allPropsUseSameTiling_samplingEncapsulatinRect;
        }
        return propsUseDifferntTiling_srcUVsamplingRect;
    }

    // PORTED_RVA: 0x8cca97c
    public Rect GetMaterialTilingRect()
    {
        if (allPropsUseSameTiling)
        {
            return allPropsUseSameTiling_sourceMaterialTiling;
        }
        return new Rect(0f, 0f, 1f, 1f);
    }
}
