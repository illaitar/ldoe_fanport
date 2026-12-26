// PORTED_CLASS: MB3_BoneWeightCopier
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

public class MB3_BoneWeightCopier : MonoBehaviour
{
    public GameObject inputGameObject;
    public GameObject outputPrefab;
    public float radius = 0.01f;
    public SkinnedMeshRenderer seamMesh;

    // PORTED_RVA: 0x8ccc780
    public MB3_BoneWeightCopier()
    {
    }
}
