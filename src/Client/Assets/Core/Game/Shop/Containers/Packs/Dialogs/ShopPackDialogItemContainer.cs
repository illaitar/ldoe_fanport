// PORTED_CLASS: Assets.Core.Game.Shop.Containers.Packs.Dialogs.ShopPackDialogItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Models.ElementalDamageRules;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Shop.Containers.Packs.Dialogs
{
    public class ShopPackDialogItemContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        [Space]
        public GameObject Root;
        public RectTransform RootTransform;
        [Space]
        public Localize Name;
        public Image Icon;
        public bool IsIconSetNativeSize = true;
        [Space]
        public CustomText Count;
        public GameObject CountGradient;
        public RectTransform CountTransform;
        public Vector2 WeaponModsOffset;
        [Space]
        public StateGameObject FrameControl;
        public Animation Animation;
        public CustomText OverheadLabel;
        public Material StandardItemMaterial;
        [Space]
        public StateElementBase ElementalModifierEnabledState;
        public Image ElementalModifierIcon;
        [SerializeField]
        private CanvasGroup _elementalModifierCanvasGroup;
        [Space]
        [SerializeField]
        private StateGroup _rank;
        [SerializeField]
        private CanvasGroup _rankCanvasGroup;
        [SerializeField]
        private CustomText _catRank;

        // PORTED_RVA: 0x49ea518
        public void SetRank(int rank)
        {
            if (_rank != null)
            {
                _rank.State = rank;
            }
        }

        // PORTED_RVA: 0x49ea5b4
        public void SetCatRank(string rank)
        {
            _catRank.gameObject.SetSafeActive(true);
            _catRank.text = rank;
        }

        // PORTED_RVA: 0x49ea600
        public void DisableCatRank()
        {
            if (_catRank != null)
            {
                _catRank.gameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x49ea690
        public void SetRankAlpha(float alpha)
        {
            if (_rankCanvasGroup != null)
            {
                _rankCanvasGroup.alpha = alpha;
            }
        }

        // PORTED_RVA: 0x49ea728
        public void SetElementalModifierAlpha(float alpha)
        {
            if (_elementalModifierCanvasGroup != null)
            {
                _elementalModifierCanvasGroup.alpha = alpha;
            }
        }

        // PORTED_RVA: 0x49ea7c0
        public void SetElementalModifierActive(bool isActive)
        {
            if (ElementalModifierEnabledState != null)
            {
                ElementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x49ea85c
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (ElementalModifierIcon != null)
            {
                ElementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x49ea8f4
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x49ea8f8
        public ShopPackDialogItemContainer()
        {
        }
    }
}
