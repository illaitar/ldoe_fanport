// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip.SyncInboxItemTooltipHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Models.Model.InventoryItem;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip
{
    public class SyncInboxItemTooltipHandler : IInboxItemTooltipHandler
    {
        private readonly GameManager _manager;
        private readonly RectTransform _tooltipTransform;
        private readonly string _itemId;

        // PORTED_RVA: 0x4e2725c
        public SyncInboxItemTooltipHandler(GameManager manager, RectTransform tooltipTransform, string itemId)
        {
            _manager = manager;
            _tooltipTransform = tooltipTransform;
            _itemId = itemId;
        }

        // PORTED_RVA: 0x4e27c54
        public void ShowTooltip()
        {
            IInventoryItemDescription itemDescription = _manager.SyncGameManager.UserEntityContext.References
                .Get<IInventoryItemDescription>("inventory_items")[_itemId];
            _manager.ModelView.TooltipModelView.ShowItemTooltip(itemDescription, _tooltipTransform.position, Vector3.zero);
        }

        // PORTED_RVA: 0x4e27ed8
        public void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
