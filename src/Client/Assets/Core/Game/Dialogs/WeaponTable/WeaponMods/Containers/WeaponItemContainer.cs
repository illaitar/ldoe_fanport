// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers.WeaponItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers
{
    public class WeaponItemContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        [Space]
        public GameObject Root;

        [Space]
        public Image Icon;

        [Space]
        public StateGroup SelectionStateGroup;
        public StateElementBase ElementalModifierEnabledState;
        public Image ElementalModifierIcon;

        [Space]
        [SerializeField]
        private UIElementObject _uIElementObject;

        // PORTED_RVA: 0x4dc5f1c
        public string UiId => _uIElementObject.Id;

        // PORTED_RVA: 0x4dc7034
        public void SetElementalModifierActive(bool isActive)
        {
            if (ElementalModifierEnabledState != null)
            {
                ElementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4dc70d0
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (ElementalModifierIcon != null)
            {
                ElementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x4dc7168
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x4dc5e58
        public void ChangeUIId(string newId)
        {
            _uIElementObject.ChangeUIId(newId);
        }

        // PORTED_RVA: 0x4dc716c
        public WeaponItemContainer()
        {
        }
    }
}
