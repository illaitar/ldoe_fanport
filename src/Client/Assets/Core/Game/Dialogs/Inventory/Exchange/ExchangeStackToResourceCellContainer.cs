// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Exchange.ExchangeStackToResourceCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.ElementalDamageRules;
using Client.UI.Common.ClickHoldController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Exchange
{
    public sealed class ExchangeStackToResourceCellContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        [Space]
        [SerializeField]
        private StateElementBase _elementalModifierEnabledState;
        [SerializeField]
        private Image _elementalModifierIcon;

        // PORTED_RVA: 0x50d47a4
        // PORTED_RVA: 0x50d47ac
        [field: SerializeField]
        public Image Icon { get; private set; }

        // PORTED_RVA: 0x50d47b4
        // PORTED_RVA: 0x50d47bc
        [field: SerializeField]
        public CustomText ProgressText { get; private set; }

        // PORTED_RVA: 0x50d47c4
        // PORTED_RVA: 0x50d47cc
        [field: SerializeField]
        public StateElementBase ProgressState { get; private set; }

        // PORTED_RVA: 0x50d47d4
        // PORTED_RVA: 0x50d47dc
        [field: SerializeField]
        public StateElementBase Size { get; private set; }

        // PORTED_RVA: 0x50d47e4
        // PORTED_RVA: 0x50d47ec
        [field: SerializeField]
        public string InProgressColor { get; private set; }

        // PORTED_RVA: 0x50d47f4
        // PORTED_RVA: 0x50d47fc
        [field: SerializeField]
        public SpriteFeelAnimation Bar { get; private set; }

        // PORTED_RVA: 0x50d4804
        // PORTED_RVA: 0x50d480c
        [field: SerializeField]
        public GuiClickController GuiClickController { get; private set; }

        // PORTED_RVA: 0x50d4814
        // PORTED_RVA: 0x50d481c
        [field: SerializeField]
        public RectTransform RectWithItemForToolTip { get; private set; }

        // PORTED_RVA: 0x50d4824
        // PORTED_RVA: 0x50d482c
        [field: SerializeField]
        public StateElementBase UnlimitedState { get; private set; }

        // PORTED_RVA: 0x50d4834
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x50d48d0
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x50d4968
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x50d496c
        public void SetSizeState(bool isBig)
        {
            Size.State = isBig ? 0 : 1;
        }

        // PORTED_RVA: 0x50d4990
        public ExchangeStackToResourceCellContainer()
        {
        }
    }
}
