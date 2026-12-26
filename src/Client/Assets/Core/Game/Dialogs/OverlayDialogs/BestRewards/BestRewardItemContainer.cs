// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BestRewards.BestRewardItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Models.ElementalDamageRules;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BestRewards
{
    public class BestRewardItemContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        public Image Icon;
        public CustomText Amount;
        public RectTransform ImageRect;
        public GameObject ClaimedStatus;
        public Image LockStatus;

        [SerializeField]
        private StateElementBase _elementalModifierEnabledState;

        [SerializeField]
        private Image _elementalModifierIcon;

        // PORTED_RVA: 0x4fa7d04
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4fa7da0
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x4fa7e38
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x4fa7e3c
        public BestRewardItemContainer()
        {
        }
    }
}
