// PORTED_CLASS: MB_TexArraySlice
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using DigitalOpus.MB.Core;
using UnityEngine;

[Serializable]
public class MB_TexArraySlice
{
    public bool considerMeshUVs;
    public List<MB_TexArraySliceRendererMatPair> sourceMaterials = new List<MB_TexArraySliceRendererMatPair>();

    // PORTED_RVA: 0x8cc98b4
    public bool ContainsMaterial(Material mat)
    {
        for (int i = 0; i < sourceMaterials.Count; i++)
        {
            if (sourceMaterials[i].sourceMaterial == mat)
            {
                return true;
            }
        }
        return false;
    }

    // PORTED_RVA: 0x8cc9994
    public HashSet<Material> GetDistinctMaterials()
    {
        HashSet<Material> mats = new HashSet<Material>();
        if (sourceMaterials == null)
        {
            return mats;
        }
        for (int i = 0; i < sourceMaterials.Count; i++)
        {
            mats.Add(sourceMaterials[i].sourceMaterial);
        }
        return mats;
    }

    // PORTED_RVA: 0x8cc9a88
    public bool ContainsMaterialAndMesh(Material mat, Mesh mesh)
    {
        for (int i = 0; i < sourceMaterials.Count; i++)
        {
            if (sourceMaterials[i].sourceMaterial == mat && MB_Utility.GetMesh(sourceMaterials[i].renderer) == mesh)
            {
                return true;
            }
        }
        return false;
    }

    // PORTED_RVA: 0x8cc9bc4
    public List<Material> GetAllUsedMaterials(List<Material> usedMats)
    {
        usedMats.Clear();
        for (int i = 0; i < sourceMaterials.Count; i++)
        {
            usedMats.Add(sourceMaterials[i].sourceMaterial);
        }
        return usedMats;
    }

    // PORTED_RVA: 0x8cc9cf8
    public List<GameObject> GetAllUsedRenderers(List<GameObject> allObjsFromTextureBaker)
    {
        if (considerMeshUVs)
        {
            List<GameObject> objs = new List<GameObject>();
            for (int i = 0; i < sourceMaterials.Count; i++)
            {
                objs.Add(sourceMaterials[i].renderer);
            }
            return objs;
        }
        return allObjsFromTextureBaker;
    }

    // PORTED_RVA: 0x8cc9e40
    public MB_TexArraySlice()
    {
    }
}
