// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip.InboxItemTooltipHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInboxItem;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip
{
    public class InboxItemTooltipHandler : IInboxItemTooltipHandler
    {
        private readonly IShopInboxItem _inboxItem;
        private readonly GameManager _manager;
        private readonly RectTransform _tooltipTransform;

        // PORTED_RVA: 0x4e271f4
        public InboxItemTooltipHandler(GameManager manager, RectTransform tooltipTransform, InboxItemControllerDataProvider inboxItemControllerDataProvider)
        {
            _inboxItem = inboxItemControllerDataProvider.Item;
            _manager = manager;
            _tooltipTransform = tooltipTransform;
        }

        // PORTED_RVA: 0x4e276d4
        public void ShowTooltip()
        {
            string stackId = _inboxItem.Description.StackId;
            if (string.IsNullOrEmpty(stackId))
            {
                return;
            }
            if (!_manager.References.InventoryStacks.TryGetValue(stackId, out InventoryStackDescription stackDescription))
            {
                return;
            }
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(
                stackDescription.Type,
                stackDescription.Id,
                stackDescription,
                _inboxItem.GetCloneInitData());
            _manager.ModelView.TooltipModelView.ShowInventoryStackTooltip(stack, _tooltipTransform.position, Vector3.zero);
        }

        // PORTED_RVA: 0x4e27a50
        public void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
