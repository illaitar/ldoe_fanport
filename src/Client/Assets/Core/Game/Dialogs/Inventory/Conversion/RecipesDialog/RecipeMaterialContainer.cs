// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog.RecipeMaterialContainer
using System;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.ElementalDamageRules;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog
{
    public class RecipeMaterialContainer : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IElementalAttackModifierContainer
    {
        [SpaceAttribute]
        public GameObject Root;
        public RectTransform RootTransform;
        public Image Item;
        public GameObject ItemGo;
        public GameObject UnknownGo;
        public GameObject CountGo;
        public CustomText Count;
        [SpaceAttribute]
        public string CurrentAmountColor;
        public string NotEnoughAmountColor;
        [SpaceAttribute]
        public StateElementBase MaterialState;
        [SpaceAttribute]
        [SerializeField]
        private StateElementBase _elementalModifierEnabledState;
        [SerializeField]
        private Image _elementalModifierIcon;

        // PORTED_RVA: 0x5141c44
        // PORTED_RVA: 0x5142144
        public event Action<RecipeMaterialContainer> OnPointDown;

        // PORTED_RVA: 0x5141cf4
        // PORTED_RVA: 0x51421f4
        public event Action<RecipeMaterialContainer> OnPointUp;

        // PORTED_RVA: 0x5142394
        public void SetCountEnabled(bool recipeShowItemsCount)
        {
            CountGo.SetActive(recipeShowItemsCount);
        }

        // PORTED_RVA: 0x5143724
        public void OnPointerDown(PointerEventData eventData)
        {
            OnPointDown?.Invoke(this);
        }

        // PORTED_RVA: 0x5143744
        public void OnPointerUp(PointerEventData eventData)
        {
            OnPointUp?.Invoke(this);
        }

        // PORTED_RVA: 0x5143764
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x5143800
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x5143898
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x514389c
        public RecipeMaterialContainer()
        {
        }
    }
}
