// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.Containers.CatBackpackContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers.Containers
{
    public class CatBackpackContainer : MonoBehaviour
    {
        public Transform Transform;
        public Animator Animator;
        public List<SkinnedMeshRenderer> Renderers;

        // PORTED_RVA: 0x5e5b2a4
        public CatBackpackContainer()
        {
        }
    }
}
