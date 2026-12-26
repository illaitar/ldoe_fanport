#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Text;
using DigitalOpus.MB.Core;
using UnityEngine;

public class MB2_TextureBakeResults : ScriptableObject
{
    public class CoroutineResult
    {
        public bool isComplete;

        // PORTED_RVA: 0x8ccc0e8
        public CoroutineResult()
        {
        }
    }

    public enum ResultType
    {
        atlas = 0,
        textureArray = 1,
    }

    public int version;
    public ResultType resultType;
    public MB_MaterialAndUVRect[] materialsAndUVRects;
    public MB_MultiMaterial[] resultMaterials;
    public MB_MultiMaterialTexArray[] resultMaterialsTexArray;
    public bool doMultiMaterial;

    // PORTED_RVA: 0x8cca9a4
    public static int VERSION
    {
        get => 3252;
    }

    // PORTED_RVA: 0x8cca9ac
    public MB2_TextureBakeResults()
    {
        version = VERSION;
    }

    // PORTED_RVA: 0x8cca9cc
    private void OnEnable()
    {
        if (version < 3251)
        {
            for (int i = 0; i < materialsAndUVRects.Length; i++)
            {
                materialsAndUVRects[i].allPropsUseSameTiling = true;
            }
        }
        version = VERSION;
    }

    // PORTED_RVA: 0x8ccaa38
    public int NumResultMaterials()
    {
        if (resultType == ResultType.atlas)
        {
            return resultMaterials.Length;
        }
        return resultMaterialsTexArray.Length;
    }

    // PORTED_RVA: 0x8ccaa64
    public Material GetCombinedMaterialForSubmesh(int idx)
    {
        if (resultType == ResultType.atlas)
        {
            return resultMaterials[idx].combinedMaterial;
        }
        return resultMaterialsTexArray[idx].combinedMaterial;
    }

    // PORTED_RVA: 0x8ccaab0
    public bool GetConsiderMeshUVs(int idxInSrcMats, Material srcMaterial)
    {
        if (resultType == ResultType.atlas)
        {
            return resultMaterials[idxInSrcMats].considerMeshUVs;
        }
        List<MB_TexArraySlice> slices = resultMaterialsTexArray[idxInSrcMats].slices;
        for (int i = 0; i < slices.Count; i++)
        {
            if (slices[i].ContainsMaterial(srcMaterial))
            {
                return slices[i].considerMeshUVs;
            }
        }
        Debug.LogError("There were no source materials for any slice in this result material.");
        return false;
    }

    // PORTED_RVA: 0x8ccac18
    public List<Material> GetSourceMaterialsUsedByResultMaterial(int resultMatIdx)
    {
        if (resultType == ResultType.atlas)
        {
            return resultMaterials[resultMatIdx].sourceMaterials;
        }
        HashSet<Material> set = new HashSet<Material>();
        List<MB_TexArraySlice> slices = resultMaterialsTexArray[resultMatIdx].slices;
        for (int i = 0; i < slices.Count; i++)
        {
            List<Material> temp = new List<Material>();
            slices[i].GetAllUsedMaterials(temp);
            for (int j = 0; j < temp.Count; j++)
            {
                set.Add(temp[j]);
            }
        }
        return new List<Material>(set);
    }

    // PORTED_RVA: 0x8ccae50
    public static MB2_TextureBakeResults CreateForMaterialsOnRenderer(GameObject[] gos, List<Material> matsOnTargetRenderer)
    {
        HashSet<Material> fullMaterialList = new HashSet<Material>(matsOnTargetRenderer);
        for (int i = 0; i < gos.Length; i++)
        {
            if (gos[i] == null)
            {
                Debug.LogError(string.Format("Game object {0} in list of objects to add was null", i));
                return null;
            }
            Material[] goMats = MB_Utility.GetGOMaterials(gos[i]);
            if (goMats.Length == 0)
            {
                Debug.LogError(string.Format("Game object {0} in list of objects to add no renderer", i));
                return null;
            }
            for (int j = 0; j < goMats.Length; j++)
            {
                if (!fullMaterialList.Contains(goMats[j]))
                {
                    fullMaterialList.Add(goMats[j]);
                }
            }
        }
        Material[] allMats = new Material[fullMaterialList.Count];
        fullMaterialList.CopyTo(allMats);
        MB2_TextureBakeResults tbr = (MB2_TextureBakeResults)ScriptableObject.CreateInstance(typeof(MB2_TextureBakeResults));
        List<MB_MaterialAndUVRect> mat2rect = new List<MB_MaterialAndUVRect>();
        for (int i = 0; i < allMats.Length; i++)
        {
            if (allMats[i] != null)
            {
                MB_MaterialAndUVRect item = new MB_MaterialAndUVRect(allMats[i], new Rect(0f, 0f, 1f, 1f), true, new Rect(0f, 0f, 1f, 1f), new Rect(0f, 0f, 1f, 1f), new Rect(0f, 0f, 0f, 0f), MB_TextureTilingTreatment.none, "");
                if (!mat2rect.Contains(item))
                {
                    mat2rect.Add(item);
                }
            }
        }
        tbr.resultMaterials = new MB_MultiMaterial[mat2rect.Count];
        for (int i = 0; i < mat2rect.Count; i++)
        {
            tbr.resultMaterials[i] = new MB_MultiMaterial();
            List<Material> srcMats = new List<Material>();
            srcMats.Add(mat2rect[i].material);
            tbr.resultMaterials[i].sourceMaterials = srcMats;
            tbr.resultMaterials[i].combinedMaterial = mat2rect[i].material;
            tbr.resultMaterials[i].considerMeshUVs = false;
        }
        tbr.doMultiMaterial = allMats.Length != 1;
        tbr.materialsAndUVRects = mat2rect.ToArray();
        return tbr;
    }

    // PORTED_RVA: 0x8ccb5dc
    public bool DoAnyResultMatsUseConsiderMeshUVs()
    {
        if (resultType == ResultType.atlas)
        {
            if (resultMaterials == null)
            {
                return false;
            }
            for (int i = 0; i < resultMaterials.Length; i++)
            {
                if (resultMaterials[i].considerMeshUVs)
                {
                    return true;
                }
            }
            return false;
        }
        if (resultMaterialsTexArray == null)
        {
            return false;
        }
        for (int i = 0; i < resultMaterialsTexArray.Length; i++)
        {
            List<MB_TexArraySlice> slices = resultMaterialsTexArray[i].slices;
            for (int j = 0; j < slices.Count; j++)
            {
                if (slices[j].considerMeshUVs)
                {
                    return true;
                }
            }
        }
        return false;
    }

    // PORTED_RVA: 0x8ccb708
    public bool ContainsMaterial(Material m)
    {
        for (int i = 0; i < materialsAndUVRects.Length; i++)
        {
            if (materialsAndUVRects[i].material == m)
            {
                return true;
            }
        }
        return false;
    }

    // PORTED_RVA: 0x8ccb7c8
    public string GetDescription()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("Shaders:\n");
        HashSet<Shader> shaders = new HashSet<Shader>();
        if (materialsAndUVRects != null)
        {
            for (int i = 0; i < materialsAndUVRects.Length; i++)
            {
                if (materialsAndUVRects[i].material != null)
                {
                    shaders.Add(materialsAndUVRects[i].material.shader);
                }
            }
        }
        foreach (Shader sh in shaders)
        {
            sb.Append("  ").Append(sh.name).AppendLine();
        }
        sb.Append("Materials:\n");
        if (materialsAndUVRects != null)
        {
            for (int i = 0; i < materialsAndUVRects.Length; i++)
            {
                if (materialsAndUVRects[i].material != null)
                {
                    sb.Append("  ").Append(materialsAndUVRects[i].material.name).AppendLine();
                }
            }
        }
        return sb.ToString();
    }

    // PORTED_RVA: 0x8ccbbe8
    public void UpgradeToCurrentVersion(MB2_TextureBakeResults tbr)
    {
        if (tbr.version < 3252)
        {
            for (int i = 0; i < tbr.materialsAndUVRects.Length; i++)
            {
                tbr.materialsAndUVRects[i].allPropsUseSameTiling = true;
            }
        }
    }

    // PORTED_RVA: 0x8ccbc50
    public static bool IsMeshAndMaterialRectEnclosedByAtlasRect(MB_TextureTilingTreatment tilingTreatment, Rect uvR, Rect sourceMaterialTiling, Rect samplingEncapsulatinRect, MB2_LogLevel logLevel)
    {
        Rect potentialRect = MB3_UVTransformUtility.CombineTransforms(ref uvR, ref sourceMaterialTiling);
        if (logLevel >= MB2_LogLevel.trace)
        {
            Debug.Log("IsMeshAndMaterialRectEnclosedByAtlasRect Rect in atlas uvR=" + uvR.ToString("f5") + " sourceMaterialTiling=" + sourceMaterialTiling.ToString("f5") + "Potential Rect (must fit in encapsulating) " + potentialRect.ToString("f5") + " encapsulating=" + samplingEncapsulatinRect.ToString("f5") + " tilingTreatment=" + tilingTreatment);
        }
        if (tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeXY)
        {
            return true;
        }
        if (tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeX)
        {
            return MB3_UVTransformUtility.LineSegmentContainsShifted(samplingEncapsulatinRect.y, samplingEncapsulatinRect.height, potentialRect.y, potentialRect.height);
        }
        if (tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeY)
        {
            return MB3_UVTransformUtility.LineSegmentContainsShifted(samplingEncapsulatinRect.x, samplingEncapsulatinRect.width, potentialRect.x, potentialRect.width);
        }
        return MB3_UVTransformUtility.RectContainsShifted(ref samplingEncapsulatinRect, ref potentialRect);
    }
}
