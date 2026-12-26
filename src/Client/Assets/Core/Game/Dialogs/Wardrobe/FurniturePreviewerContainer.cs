// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.FurniturePreviewerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class FurniturePreviewerContainer : MonoBehaviour
    {
        public GameObject Root;
        public Transform FurnitureRoot;
        public HeroRotation HeroRotationComponent;
        public CustomText HeaderText;

        // PORTED_RVA: 0x4f0408c
        public FurniturePreviewerContainer()
        {
        }
    }
}
