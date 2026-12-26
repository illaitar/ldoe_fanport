// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.Containers.MenuPanelElementContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.Containers
{
    public class MenuPanelElementContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        public GameObject Root;
        public RectTransform TransformRoot;

        [Space]
        public Image Icon;
        public CustomText CountLabel;
        public StateGroup StateGroup;

        [Space]
        public StateElementBase ElementalModifierEnabledState;
        public Image ElementalModifierIcon;

        [Space]
        [SerializeField]
        private UIElementObject _uiElementObject;

        // PORTED_RVA: 0x4db9778
        public string UiId => _uiElementObject.Id;

        // PORTED_RVA: 0x4dc718c
        public void SetElementalModifierActive(bool isActive)
        {
            if (ElementalModifierEnabledState != null)
            {
                ElementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4dc7228
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (ElementalModifierIcon != null)
            {
                ElementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x4dc72c0
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x4db9464
        public void ChangeUIId(string id)
        {
            _uiElementObject.ChangeUIId(id);
        }

        // PORTED_RVA: 0x4dc72c4
        public MenuPanelElementContainer()
        {
        }
    }
}
