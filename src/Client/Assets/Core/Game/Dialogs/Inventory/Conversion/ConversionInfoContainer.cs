// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.ConversionInfoContainer
using Assets.Core.Game.UI.State;
using Assets.Core.Models.ElementalDamageRules;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion
{
    public class ConversionInfoContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        public GameObject RootGo;
        public RectTransform RootTransform;
        [SpaceAttribute]
        public Image ResultIcon;
        public Image RaycastTarget;
        [SpaceAttribute]
        [SerializeField]
        private StateElementBase _elementalModifierEnabledState;
        [SerializeField]
        private Image _elementalModifierIcon;

        // PORTED_RVA: 0x5135efc
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x5135f98
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x5136030
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x5136034
        public ConversionInfoContainer()
        {
        }
    }
}
