// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers.ModeItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers
{
    public class ModeItemContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        [Space]
        public GameObject Root;

        [Space]
        public Image Icon;
        public Image Perk;
        public Image Complete;
        public Image Progress;
        public Image Locked;

        [Space]
        public StateGroup SelectStateGroup;

        [Space]
        public StateElementBase ElementalModifierEnabledState;
        public Image ElementalModifierIcon;

        [Space]
        [SerializeField]
        private UIElementObject _uIElementObject;

        private Sprite _cachedSprite;

        // PORTED_RVA: 0x4dc3de8
        public string UiId => _uIElementObject.Id;

        // PORTED_RVA: 0x4dc33f8
        public void SetIcon(Sprite sprite)
        {
            _cachedSprite = sprite;
            Icon.sprite = sprite;
            Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x4dc3450
        public void SetPerk(bool state)
        {
            Perk.gameObject.SetActive(state);
        }

        // PORTED_RVA: 0x4dc3e18
        public void SetAvailable(ModeCheckResult checkResult)
        {
            Icon.SetAlpha(checkResult == ModeCheckResult.Locked ? 0.3f : 1f);
            Icon.SetNativeSize();
            Complete.enabled = checkResult == ModeCheckResult.Available;
            Locked.enabled = checkResult == ModeCheckResult.Locked;
        }

        // PORTED_RVA: 0x4dc3dc8
        public void SetSelect(bool state)
        {
            SelectStateGroup.State = state ? 1 : 0;
        }

        // PORTED_RVA: 0x4dc6ee4
        public void SetElementalModifierActive(bool isActive)
        {
            if (ElementalModifierEnabledState != null)
            {
                ElementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4dc6f80
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (ElementalModifierIcon != null)
            {
                ElementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x4dc7018
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x4dc3480
        public void ChangeUIId(string newId)
        {
            _uIElementObject.ChangeUIId(newId);
        }

        // PORTED_RVA: 0x4dc701c
        public ModeItemContainer()
        {
        }
    }
}
