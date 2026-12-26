// PORTED_CLASS: MB2_UpdateSkinnedMeshBoundsFromBounds
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using DigitalOpus.MB.Core;
using UnityEngine;

public class MB2_UpdateSkinnedMeshBoundsFromBounds : MonoBehaviour
{
    public List<GameObject> objects;
    private SkinnedMeshRenderer smr;

    // PORTED_RVA: 0x8ccc2c8
    private void Start()
    {
        smr = GetComponent<SkinnedMeshRenderer>();
        if (smr == null)
        {
            Debug.LogError("Need to attach MB2_UpdateSkinnedMeshBoundsFromBounds script to an object with a SkinnedMeshRenderer component attached.");
            return;
        }
        if (objects == null || objects.Count == 0)
        {
            Debug.LogWarning("The MB2_UpdateSkinnedMeshBoundsFromBounds had no Game Objects. It should have the same list of game objects that the MeshBaker does.");
            smr = null;
            return;
        }
        for (int i = 0; i < objects.Count; i++)
        {
            if (objects[i] == null || objects[i].GetComponent<Renderer>() == null)
            {
                Debug.LogError("The list of objects had nulls or game objects without a renderer attached at position " + i);
                smr = null;
                return;
            }
        }
        bool orig = smr.updateWhenOffscreen;
        smr.updateWhenOffscreen = true;
        smr.updateWhenOffscreen = orig;
    }

    // PORTED_RVA: 0x8ccc5ec
    private void Update()
    {
        if (smr != null && objects != null)
        {
            MB3_MeshCombiner.UpdateSkinnedMeshApproximateBoundsFromBoundsStatic(objects, smr);
        }
    }

    // PORTED_RVA: 0x8ccc670
    public MB2_UpdateSkinnedMeshBoundsFromBounds()
    {
    }
}
