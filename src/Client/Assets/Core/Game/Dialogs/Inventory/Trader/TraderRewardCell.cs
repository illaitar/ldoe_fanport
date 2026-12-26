// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Trader.TraderRewardCell
using System;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.Trader
{
    public class TraderRewardCell : RewardCell, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private StateGroup _selectionState;

        // PORTED_RVA: 0x50912b8
        public event EventHandler ClickEvent;

        // PORTED_RVA: 0x5092fe4
        public void SetSelection(bool value)
        {
            _selectionState.State = value ? 0 : 1;
        }

        // PORTED_RVA: 0x5092ecc
        public void SetMark(bool value)
        {
            ((TraderRewardCellContainer)_container).SetMark(value);
        }

        // PORTED_RVA: 0x5092f60
        public void SetLock(bool value)
        {
            ((TraderRewardCellContainer)_container).SetLock(value);
        }

        // PORTED_RVA: 0x5094d40
        public void OnPointerClick(PointerEventData eventData)
        {
            ClickEvent?.Invoke(this, EventArgs.Empty);
        }

        // PORTED_RVA: 0x5094dc0
        public TraderRewardCell()
        {
        }
    }
}
