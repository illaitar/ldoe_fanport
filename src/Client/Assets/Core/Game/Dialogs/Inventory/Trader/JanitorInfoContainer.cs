// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Trader.JanitorInfoContainer
using Assets.Core.Game.UI.State;
using Assets.Core.Models.ElementalDamageRules;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Trader
{
    public sealed class JanitorInfoContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        public GameObject RootGo;
        public RectTransform RootTransform;
        [Space]
        public Image SlotIcon;
        public CustomText Unknownlabel;
        public CustomText Amountlabel;
        [Space]
        public CanvasGroup CanvasGroup;
        [Space]
        public StateGameObject MarkState;
        [Space]
        public Image Background;
        public Sprite ActiveSprite;
        public Sprite SelectSprite;
        [Space]
        [SerializeField]
        private StateElementBase _elementalModifierEnabledState;
        [SerializeField]
        private Image _elementalModifierIcon;

        // PORTED_RVA: 0x5094010
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x50940ac
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x5094144
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x5094148
        public JanitorInfoContainer()
        {
        }
    }
}
