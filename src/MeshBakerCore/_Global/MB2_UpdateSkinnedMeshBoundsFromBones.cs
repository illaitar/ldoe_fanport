// PORTED_CLASS: MB2_UpdateSkinnedMeshBoundsFromBones
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using DigitalOpus.MB.Core;
using UnityEngine;

public class MB2_UpdateSkinnedMeshBoundsFromBones : MonoBehaviour
{
    private SkinnedMeshRenderer smr;
    private Transform[] bones;

    // PORTED_RVA: 0x8ccc0f0
    private void Start()
    {
        smr = GetComponent<SkinnedMeshRenderer>();
        if (smr == null)
        {
            Debug.LogError("Need to attach MB2_UpdateSkinnedMeshBoundsFromBones script to an object with a SkinnedMeshRenderer component attached.");
            return;
        }
        bones = smr.bones;
        bool orig = smr.updateWhenOffscreen;
        smr.updateWhenOffscreen = true;
        smr.updateWhenOffscreen = orig;
    }

    // PORTED_RVA: 0x8ccc244
    private void Update()
    {
        if (smr != null)
        {
            MB3_MeshCombiner.UpdateSkinnedMeshApproximateBoundsFromBonesStatic(bones, smr);
        }
    }

    // PORTED_RVA: 0x8ccc2c0
    public MB2_UpdateSkinnedMeshBoundsFromBones()
    {
    }
}
