#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using DigitalOpus.MB.Core;
using UnityEngine;

public class MB3_MeshBakerGrouper : MonoBehaviour, MB_IMeshBakerSettingsHolder
{
    public enum ClusterType
    {
        none = 0,
        grid = 1,
        pie = 2,
        agglomerative = 3,
    }

    public static readonly Color WHITE_TRANSP = new Color(1f, 1f, 1f, 0.1f);
    public MB3_MeshBakerGrouperBehaviour grouper;
    public ClusterType clusterType;
    public Transform parentSceneObject;
    public GrouperData data;
    [HideInInspector]
    public Bounds sourceObjectBounds = new Bounds(Vector3.zero, Vector3.one);
    public string prefabOptions_outputFolder = "";
    public bool prefabOptions_autoGeneratePrefabs;
    public bool prefabOptions_mergeOutputIntoSinglePrefab;
    public MB3_MeshCombinerSettings meshBakerSettingsAsset;
    public MB3_MeshCombinerSettingsData meshBakerSettings;

    // PORTED_RVA: 0x8cce728
    public MB_IMeshBakerSettings GetMeshBakerSettings()
    {
        if (meshBakerSettingsAsset == null)
        {
            if (meshBakerSettings == null)
            {
                meshBakerSettings = new MB3_MeshCombinerSettingsData();
            }
            return meshBakerSettings;
        }
        return meshBakerSettingsAsset.data;
    }

    // PORTED_RVA: 0x8cce7e8
    public void GetMeshBakerSettingsAsSerializedProperty(out string propertyName, out Object targetObj)
    {
        if (meshBakerSettingsAsset == null)
        {
            targetObj = this;
            propertyName = "meshBakerSettings";
        }
        else
        {
            targetObj = meshBakerSettingsAsset;
            propertyName = "data";
        }
    }

    // PORTED_RVA: 0x8cce8b8
    private void OnDrawGizmosSelected()
    {
        if (grouper == null)
        {
            grouper = CreateGrouper(clusterType);
        }
        grouper.DrawGizmos(sourceObjectBounds, data);
    }

    // PORTED_RVA: 0x8cce958
    public MB3_MeshBakerGrouperBehaviour CreateGrouper(ClusterType t)
    {
        if (t == ClusterType.grid)
        {
            grouper = new MB3_MeshBakerGrouperGrid();
        }
        if (t == ClusterType.pie)
        {
            grouper = new MB3_MeshBakerGrouperPie();
        }
        if (t == ClusterType.agglomerative)
        {
            grouper = new MB3_MeshBakerGrouperCluster();
        }
        if (t == ClusterType.none)
        {
            grouper = new MB3_MeshBakerGrouperNone();
        }
        return grouper;
    }

    // PORTED_RVA: 0x8ccea50
    public void DeleteAllChildMeshBakers()
    {
        MB3_MeshBakerCommon[] componentsInChildren = GetComponentsInChildren<MB3_MeshBakerCommon>();
        for (int i = 0; i < componentsInChildren.Length; i++)
        {
            MB_Utility.Destroy(componentsInChildren[i].meshCombiner.resultSceneObject);
            MB_Utility.Destroy(componentsInChildren[i].gameObject);
        }
    }

    // PORTED_RVA: 0x8cceb28
    public List<MB3_MeshBakerCommon> GenerateMeshBakers()
    {
        MB3_TextureBaker component = GetComponent<MB3_TextureBaker>();
        if (component == null)
        {
            Debug.LogError("There must be an MB3_TextureBaker attached to this game object.");
            return new List<MB3_MeshBakerCommon>();
        }
        if (component.GetObjectsToCombine().Count == 0)
        {
            Debug.LogError("The MB3_MeshBakerGrouper creates clusters based on the objects to combine in the MB3_TextureBaker component. There were no objects in this list.");
            return new List<MB3_MeshBakerCommon>();
        }
        if (parentSceneObject == null || !MB_Utility.IsSceneInstance(parentSceneObject.gameObject))
        {
            GameObject go = new GameObject("CombinedMeshes-" + name);
            parentSceneObject = go.transform;
        }
        List<GameObject> objectsToCombine = component.GetObjectsToCombine();
        MB3_MeshBakerCommon[] componentsInChildren = GetComponentsInChildren<MB3_MeshBakerCommon>();
        bool hasPrevious = false;
        for (int i = 0; i < componentsInChildren.Length; i++)
        {
            List<GameObject> childObjs = componentsInChildren[i].GetObjectsToCombine();
            for (int j = 0; j < childObjs.Count; j++)
            {
                if (childObjs[j] != null && objectsToCombine.Contains(childObjs[j]))
                {
                    hasPrevious = true;
                    break;
                }
            }
        }
        if (hasPrevious)
        {
            Debug.LogError("There are previously generated MeshBaker objects. Please use the editor to delete or replace them");
        }
        if (Application.isPlaying && prefabOptions_autoGeneratePrefabs)
        {
            Debug.LogError("Can only use Auto Generate Prefabs in the editor when the game is not playing.");
            return new List<MB3_MeshBakerCommon>();
        }
        if (hasPrevious)
        {
            return new List<MB3_MeshBakerCommon>();
        }
        if (grouper == null || grouper.GetClusterType() != clusterType)
        {
            grouper = CreateGrouper(clusterType);
        }
        return grouper.DoClustering(component, this, data);
    }

    // PORTED_RVA: 0x8ccff44
    public MB3_MeshBakerGrouper()
    {
    }
}
