// PORTED_CLASS: MB3_DisableHiddenAnimations
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

public class MB3_DisableHiddenAnimations : MonoBehaviour
{
    public List<Animation> animationsToCull = new List<Animation>();

    // PORTED_RVA: 0x8ccc794
    private void Start()
    {
        if (GetComponent<SkinnedMeshRenderer>() == null)
        {
            Debug.LogError("The MB3_CullHiddenAnimations script was placed on and object " + name + " which has no SkinnedMeshRenderer attached");
        }
    }

    // PORTED_RVA: 0x8ccc8b8
    private void OnBecameVisible()
    {
        for (int i = 0; i < animationsToCull.Count; i++)
        {
            if (animationsToCull[i] != null)
            {
                animationsToCull[i].enabled = true;
            }
        }
    }

    // PORTED_RVA: 0x8ccc9a4
    private void OnBecameInvisible()
    {
        for (int i = 0; i < animationsToCull.Count; i++)
        {
            if (animationsToCull[i] != null)
            {
                animationsToCull[i].enabled = false;
            }
        }
    }

    // PORTED_RVA: 0x8ccca90
    public MB3_DisableHiddenAnimations()
    {
    }
}
