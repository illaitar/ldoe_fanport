// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.WardrobeDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class WardrobeDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        [Space]
        public Transform SkinsParent;
        public SkinButtonController SkinPrefab;
        [Space]
        public Button ConfirmButton;
        public Button CloseButton;
        public BodypartButtonController BackpackButton;
        public BodypartButtonController UnderwearButton;
        public BodypartButtonController ClothesButton;
        [Space]
        public CustomText SkinsCount;
        [Space]
        public Image CurrentSkinIcon;
        public CustomText CurrentSkinLabel;
        public CustomText CurrentSkinRarityLabel;
        public StateCustomTextColor CurrentSkinRarityLabelColorState;
        public CustomText CurrentSkinDescription;
        [Space]
        public GameObject FamilyRoot;
        public SkinButtonController[] FamilySkinButtonControllers;
        [Space]
        public PerkViewContainer PerkViewContainer;

        // PORTED_RVA: 0x4f0bfec
        public WardrobeDialogContainer()
        {
        }
    }
}
