#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using DigitalOpus.MB.Core;
using UnityEngine;

public abstract class MB3_MeshBakerRoot : MonoBehaviour
{
    public class ZSortObjects
    {
        public class Item
        {
            public GameObject go;
            public Vector3 point;

            // PORTED_RVA: 0x8cd10e4
            public Item()
            {
            }
        }

        public class ItemComparer : IComparer<Item>
        {
            // PORTED_RVA: 0x8cd10fc
            public int Compare(Item a, Item b)
            {
                return (int)Mathf.Sign(b.point.z - a.point.z);
            }

            // PORTED_RVA: 0x8cd10ec
            public ItemComparer()
            {
            }
        }

        public Vector3 sortAxis;

        // PORTED_RVA: 0x8cd0c38
        public void SortByDistanceAlongAxis(List<GameObject> gos)
        {
            if (sortAxis == Vector3.zero)
            {
                Debug.LogError("The sort axis cannot be the zero vector.");
                return;
            }
            Debug.Log("Z sorting meshes along axis numObjs=" + gos.Count);
            List<Item> items = new List<Item>();
            Quaternion q = Quaternion.FromToRotation(sortAxis, Vector3.forward);
            for (int i = 0; i < gos.Count; i++)
            {
                if (gos[i] != null)
                {
                    Item item = new Item();
                    item.point = gos[i].transform.position;
                    item.go = gos[i];
                    item.point = q * item.point;
                    items.Add(item);
                }
            }
            items.Sort(new ItemComparer());
            for (int i = 0; i < gos.Count; i++)
            {
                gos[i] = items[i].go;
            }
        }

        // PORTED_RVA: 0x8cd10f4
        public ZSortObjects()
        {
        }
    }

    public abstract MB2_TextureBakeResults textureBakeResults { get; set; }

    // PORTED_RVA: 0x8cd0080
    public virtual List<GameObject> GetObjectsToCombine()
    {
        return null;
    }

    // PORTED_RVA: 0x8cd0088
    public virtual void PurgeNullsFromObjectsToCombine()
    {
    }

    // PORTED_RVA: 0x8cd008c
    public static bool DoCombinedValidate(MB3_MeshBakerRoot mom, MB_ObjsToCombineTypes objToCombineType, MB2_EditorMethodsInterface editorMethods, MB2_ValidationLevel validationLevel)
    {
        if (mom.textureBakeResults == null)
        {
            Debug.LogError("Need to set Texture Bake Result on " + mom);
            return false;
        }
        if (mom is MB3_MeshBakerCommon)
        {
            MB3_TextureBaker tb = ((MB3_MeshBakerCommon)mom).GetTextureBaker();
            if (tb != null && tb.textureBakeResults != mom.textureBakeResults)
            {
                Debug.LogWarning("Texture Bake Result on this component is not the same as the Texture Bake Result on the MB3_TextureBaker.");
            }
        }
        Dictionary<int, MB_Utility.MeshAnalysisResult> meshAnalysisResultCache = null;
        if (validationLevel == MB2_ValidationLevel.robust)
        {
            meshAnalysisResultCache = new Dictionary<int, MB_Utility.MeshAnalysisResult>();
        }
        List<GameObject> objsToMesh = mom.GetObjectsToCombine();
        Dictionary<string, Material> matName2Mat = new Dictionary<string, Material>();
        for (int i = 0; i < objsToMesh.Count; i++)
        {
            GameObject go = objsToMesh[i];
            if (go == null)
            {
                Debug.LogError(string.Format("The list of objects to combine contains a null at position {0}. Select and use [shift + delete] to remove the object, or purge all null objects from the context menu.", i));
                return false;
            }
            for (int j = i + 1; j < objsToMesh.Count; j++)
            {
                if (objsToMesh[i] == objsToMesh[j])
                {
                    Debug.LogError("The list of objects to combine contains duplicates at " + i + " and " + j);
                    return false;
                }
            }
            Material[] mats = MB_Utility.GetGOMaterials(go);
            if (mats.Length == 0)
            {
                Debug.LogError("Object " + go + " in the list of objects to be combined does not have a material");
                return false;
            }
            Mesh m = MB_Utility.GetMesh(go);
            if (m == null)
            {
                Debug.LogError("Object " + go + " in the list of objects to be combined does not have a mesh");
                return false;
            }
            if (m != null && !Application.isPlaying && Application.isEditor && mom.textureBakeResults.doMultiMaterial && validationLevel >= MB2_ValidationLevel.robust)
            {
                if (!meshAnalysisResultCache.TryGetValue(m.GetInstanceID(), out MB_Utility.MeshAnalysisResult mar))
                {
                    MB_Utility.doSubmeshesShareVertsOrTris(m, ref mar);
                    meshAnalysisResultCache.Add(m.GetInstanceID(), mar);
                }
                if (mar.hasOverlappingSubmeshVerts)
                {
                    Debug.LogWarning("Object " + objsToMesh[i] + " in the list of objects to combine has overlapping submeshes (submeshes share vertices). If the UVs associated with the shared vertices are important then this bake may not work. If you are using multiple materials then this object can only be combined with objects that use the exact same set of textures (each atlas contains one texture). There may be other undesirable side affects as well. Mesh Master, available in the asset store can fix overlapping submeshes.");
                }
            }
            if (MBVersion.IsUsingAddressables())
            {
                HashSet<string> duplicateMatNames = new HashSet<string>();
                for (int k = 0; k < mats.Length; k++)
                {
                    if (mats[k] != null)
                    {
                        if (matName2Mat.ContainsKey(mats[k].name))
                        {
                            if (mats[k] != matName2Mat[mats[k].name])
                            {
                                duplicateMatNames.Add(mats[k].name);
                            }
                        }
                        else
                        {
                            matName2Mat.Add(mats[k].name, mats[k]);
                        }
                    }
                }
                if (duplicateMatNames.Count > 0)
                {
                    string[] arr = new string[duplicateMatNames.Count];
                    duplicateMatNames.CopyTo(arr);
                    Debug.LogError("The source objects use different materials that have the same name (" + string.Join(",", arr) + "). If using addressables, materials with the same name are considered to be the same material when baking meshes at runtime. If you want to use this Material Bake Result at runtime then all source materials must have distinct names. Baking in edit-mode will still work.");
                }
            }
        }
        if (mom is MB3_MeshBaker)
        {
            List<GameObject> gos = mom.GetObjectsToCombine();
            if (gos == null || gos.Count == 0)
            {
                Debug.LogError("No meshes to combine. Please assign some meshes to combine.");
                return false;
            }
            if (mom is MB3_MeshBaker && ((MB3_MeshBaker)mom).meshCombiner.settings.renderType == MB_RenderType.skinnedMeshRenderer)
            {
                if (!editorMethods.ValidateSkinnedMeshes(gos))
                {
                    return false;
                }
            }
        }
        if (editorMethods != null)
        {
            editorMethods.CheckPrefabTypes(objToCombineType, objsToMesh);
        }
        return true;
    }

    // PORTED_RVA: 0x8cce654
    protected MB3_MeshBakerRoot()
    {
    }
}
