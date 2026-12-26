// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.CharacterSkinPreviewerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class CharacterSkinPreviewerContainer : MonoBehaviour
    {
        public GameObject Root;
        public Transform CharacterRoot;
        public HeroRotation HeroRotation;
        public CustomText CurrentSkinName;
        public Vector3 BackpackRotation = Vector3.zero;
        public Vector3 UnderwearRotation = new Vector3(0f, 180f, 0f);
        public Vector3 HeroScale = Vector3.one;
        public Material LockedMaterial;

        // PORTED_RVA: 0x4f0467c
        public CharacterSkinPreviewerContainer()
        {
        }
    }
}
