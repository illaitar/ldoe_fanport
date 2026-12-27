// PORTED_CLASS: Assets.Core.Game.Dialogs.GachaOnLocation.ShopDotaGachaRewardItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.ElementalDamageRules;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.GachaOnLocation
{
    public class ShopDotaGachaRewardItemContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        public RectTransform RootTransform;
        public Image Icon;
        public CustomText Count;
        public StateAnimation StateAnimation;
        public GameObject FrameGo;
        public CustomText Perk;
        public CustomText CatRank;

        [Space]
        public StateGroup CornerStateGroupController;
        public StateGroup RarityStateGroupController;
        public StateGroup RankStateGroupController;

        [Space]
        public StateElementBase ElementalModifierEnabledSate;
        public Image ElementalModifierIcon;

        [Space]
        [SerializeField]
        private CustomText _rewardProbabilityText;
        [SerializeField]
        private StateCustomTextColor _rewardProbabilityTextColor;
        [SerializeField]
        private GameObject _rewardProbabilityBG;

        // PORTED_RVA: 0x4dab054
        public void SetElementalModifierActive(bool isActive)
        {
            if (ElementalModifierEnabledSate != null)
            {
                ElementalModifierEnabledSate.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4dab0f0
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (ElementalModifierIcon != null)
            {
                ElementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x4dab188
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x4dab18c
        public void SetElementalModifierIconAlpha(float alpha)
        {
            if (ElementalModifierIcon != null)
            {
                ElementalModifierIcon.SetAlpha(alpha);
            }
        }

        // PORTED_RVA: 0x4dab21c
        public void SetRewardProbabilityText(string text, int colorState)
        {
            if (_rewardProbabilityText != null)
            {
                _rewardProbabilityText.text = text;
            }

            if (_rewardProbabilityBG != null)
            {
                _rewardProbabilityBG.SetSafeActive(!string.IsNullOrEmpty(text));
            }

            if (_rewardProbabilityTextColor != null)
            {
                _rewardProbabilityTextColor.State = colorState;
            }
        }

        // PORTED_RVA: 0x4dab344
        public ShopDotaGachaRewardItemContainer()
        {
        }
    }
}
