#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using DigitalOpus.MB.Core;
using UnityEngine;

public abstract class MB3_MeshBakerCommon : MB3_MeshBakerRoot
{
    public int version;
    public List<GameObject> objsToMesh;
    public bool useObjsToMeshFromTexBaker = true;

    [SerializeField]
    [HideInInspector]
    private bool _clearBuffersAfterBake;

    public string bakeAssetsInPlaceFolderPath;

    [HideInInspector]
    public GameObject resultPrefab;

    [HideInInspector]
    public bool resultPrefabLeaveInstanceInSceneAfterBake;

    [HideInInspector]
    public Transform parentSceneObject;

    public static int VERSION
    {
        // PORTED_RVA: 0x8ccd5d4
        get => 100;
    }

    public abstract MB3_MeshCombiner meshCombiner { get; }

    public bool clearBuffersAfterBake
    {
        // PORTED_RVA: 0x8ccd5dc
        set
        {
            if (version < 100)
            {
                UpgradeToCurrentVersionIfNecessary();
                _clearBuffersAfterBake = value;
            }
            else
            {
                Debug.LogError("MeshBaker.clearBuffersAfterBake is deprecated, use the meshCombiner.clearBuffersAfterBake field");
                meshCombiner.clearBuffersAfterBake = value;
            }
        }
    }

    public override MB2_TextureBakeResults textureBakeResults
    {
        // PORTED_RVA: 0x8ccd6a0
        get => meshCombiner.textureBakeResults;
        // PORTED_RVA: 0x8ccd6cc
        set => meshCombiner.textureBakeResults = value;
    }

    // PORTED_RVA: 0x8ccd3fc
    public void UpgradeToCurrentVersionIfNecessary()
    {
        if (version != VERSION)
        {
            if (version < 100)
            {
                meshCombiner.clearBuffersAfterBake = _clearBuffersAfterBake;
            }
            version = VERSION;
        }
    }

    // PORTED_RVA: 0x8ccd704
    public override List<GameObject> GetObjectsToCombine()
    {
        if (useObjsToMeshFromTexBaker)
        {
            MB3_TextureBaker tb = gameObject.GetComponent<MB3_TextureBaker>();
            if (tb == null && gameObject.transform.parent != null)
            {
                tb = gameObject.transform.parent.GetComponent<MB3_TextureBaker>();
            }
            if (tb != null)
            {
                return tb.GetObjectsToCombine();
            }
            Debug.LogWarning("Use Objects To Mesh From Texture Baker was checked but no texture baker");
            return new List<GameObject>();
        }
        if (objsToMesh == null)
        {
            objsToMesh = new List<GameObject>();
        }
        return objsToMesh;
    }

    // PORTED_RVA: 0x8ccd954
    public override void PurgeNullsFromObjectsToCombine()
    {
        if (useObjsToMeshFromTexBaker)
        {
            MB3_TextureBaker tb = gameObject.GetComponent<MB3_TextureBaker>();
            if (tb == null && gameObject.transform.parent != null)
            {
                tb = gameObject.transform.parent.GetComponent<MB3_TextureBaker>();
            }
            if (tb != null)
            {
                tb.PurgeNullsFromObjectsToCombine();
            }
            else
            {
                Debug.LogWarning("Use Objects To Mesh From Texture Baker was checked but no texture baker, could not purge");
            }
        }
        else
        {
            if (objsToMesh == null)
            {
                objsToMesh = new List<GameObject>();
            }
            int numPurged = objsToMesh.RemoveAll((GameObject obj) => obj == null);
            Debug.Log(string.Format("Purged {0} null references from objects to combine list.", numPurged));
        }
    }

    // PORTED_RVA: 0x8ccdcd0
    public void EnableDisableSourceObjectRenderers(bool show)
    {
        for (int i = 0; i < GetObjectsToCombine().Count; i++)
        {
            GameObject go = GetObjectsToCombine()[i];
            if (go != null)
            {
                Renderer mr = MB_Utility.GetRenderer(go);
                if (mr != null)
                {
                    mr.enabled = show;
                }
                LODGroup lodG = mr.GetComponentInParent<LODGroup>();
                if (lodG != null)
                {
                    bool isOnlyInGroup = true;
                    LOD[] lods = lodG.GetLODs();
                    for (int j = 0; j < lods.Length; j++)
                    {
                        for (int k = 0; k < lods[j].renderers.Length; k++)
                        {
                            if (lods[j].renderers[k] != mr)
                            {
                                isOnlyInGroup = false;
                                break;
                            }
                        }
                    }
                    if (isOnlyInGroup)
                    {
                        lodG.enabled = show;
                    }
                }
            }
        }
    }

    // PORTED_RVA: 0x8ccdf70
    public virtual void ClearMesh()
    {
        UpgradeToCurrentVersionIfNecessary();
        meshCombiner.ClearMesh();
    }

    // PORTED_RVA: 0x8ccdfa8
    public virtual void ClearMesh(MB2_EditorMethodsInterface editorMethods)
    {
        UpgradeToCurrentVersionIfNecessary();
        meshCombiner.ClearMesh(editorMethods);
    }

    // PORTED_RVA: 0x8ccdff0
    public virtual void DestroyMesh()
    {
        UpgradeToCurrentVersionIfNecessary();
        meshCombiner.DestroyMesh();
    }

    // PORTED_RVA: 0x8cce028
    public virtual void DestroyMeshEditor(MB2_EditorMethodsInterface editorMethods)
    {
        meshCombiner.DestroyMeshEditor(editorMethods);
    }

    // PORTED_RVA: 0x8cce060
    public virtual int GetNumObjectsInCombined()
    {
        return meshCombiner.GetNumObjectsInCombined();
    }

    // PORTED_RVA: 0x8cce08c
    public MB3_TextureBaker GetTextureBaker()
    {
        MB3_TextureBaker tb = GetComponent<MB3_TextureBaker>();
        if (tb != null)
        {
            return tb;
        }
        if (transform.parent != null && gameObject.transform.parent != null)
        {
            return transform.parent.GetComponent<MB3_TextureBaker>();
        }
        return null;
    }

    public abstract bool AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource = true);

    public abstract bool AddDeleteGameObjectsByID(GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource = true);

    // PORTED_RVA: 0x8cce1f4
    public virtual bool Apply(MB3_MeshCombiner.GenerateUV2Delegate uv2GenerationMethod = null)
    {
        UpgradeToCurrentVersionIfNecessary();
        meshCombiner.name = name + "-mesh";
        bool success = meshCombiner.Apply(uv2GenerationMethod);
        if (parentSceneObject != null && meshCombiner.resultSceneObject != null)
        {
            meshCombiner.resultSceneObject.transform.parent = parentSceneObject;
        }
        return success;
    }

    // PORTED_RVA: 0x8cce38c
    public virtual void UpdateSkinnedMeshApproximateBounds()
    {
        if (_ValidateForUpdateSkinnedMeshBounds())
        {
            meshCombiner.UpdateSkinnedMeshApproximateBounds();
        }
    }

    // PORTED_RVA: 0x8cce3dc
    public virtual void UpdateSkinnedMeshApproximateBoundsFromBones()
    {
        if (_ValidateForUpdateSkinnedMeshBounds())
        {
            meshCombiner.UpdateSkinnedMeshApproximateBoundsFromBones();
        }
    }

    // PORTED_RVA: 0x8cce42c
    public virtual void UpdateSkinnedMeshApproximateBoundsFromBounds()
    {
        if (_ValidateForUpdateSkinnedMeshBounds())
        {
            meshCombiner.UpdateSkinnedMeshApproximateBoundsFromBounds();
        }
    }

    // PORTED_RVA: 0x8cce47c
    protected virtual bool _ValidateForUpdateSkinnedMeshBounds()
    {
        if (meshCombiner.outputOption == MB2_OutputOptions.bakeMeshAssetsInPlace)
        {
            Debug.LogWarning("Can't UpdateSkinnedMeshApproximateBounds when output type is bakeMeshAssetsInPlace");
            return false;
        }
        if (meshCombiner.resultSceneObject == null)
        {
            Debug.LogWarning("Result Scene Object does not exist. No point in calling UpdateSkinnedMeshApproximateBounds.");
            return false;
        }
        if (meshCombiner.resultSceneObject.GetComponentInChildren<SkinnedMeshRenderer>() == null)
        {
            Debug.LogWarning("No SkinnedMeshRenderer on result scene object.");
            return false;
        }
        return true;
    }

    // PORTED_RVA: 0x8ccd5c4
    protected MB3_MeshBakerCommon()
    {
    }
}
