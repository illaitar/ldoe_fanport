// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip.InboxItemTooltipController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip
{
    public class InboxItemTooltipController : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        private IInboxItemTooltipHandler _handler;

        // PORTED_RVA: 0x4e26ba4
        public void Init(GameManager manager, IInboxItemControllerDataProvider itemDataProvider)
        {
            _handler = BuildTooltipHandler(itemDataProvider, manager, transform as RectTransform);
        }

        // PORTED_RVA: 0x4e270ac
        public void Dispose()
        {
        }

        // PORTED_RVA: 0x4e270b0
        public void OnPointerDown(PointerEventData eventData)
        {
            _handler.ShowTooltip();
        }

        // PORTED_RVA: 0x4e27150
        public void OnPointerUp(PointerEventData eventData)
        {
            _handler.HideTooltip();
        }

        // PORTED_RVA: 0x4e26c34
        private static IInboxItemTooltipHandler BuildTooltipHandler(IInboxItemControllerDataProvider itemDataProvider, GameManager manager, RectTransform tooltipTransform)
        {
            if (itemDataProvider is InboxItemControllerDataProvider inboxItemDataProvider)
            {
                return new InboxItemTooltipHandler(manager, tooltipTransform, inboxItemDataProvider);
            }
            if (itemDataProvider is SyncFreeInboxItemControllerDataProvider freeDataProvider)
            {
                return new SyncInboxItemTooltipHandler(manager, tooltipTransform, freeDataProvider.Item.Description.InventoryItemDescription.Id);
            }
            if (itemDataProvider is SyncInboxItemControllerDataProvider syncItemDataProvider)
            {
                return new SyncInboxItemTooltipHandler(manager, tooltipTransform, syncItemDataProvider.Item.Id);
            }
            if (itemDataProvider is SyncGachaInboxItemControllerDataProvider gachaDataProvider)
            {
                return new SyncGachaTooltipHandler(manager, tooltipTransform, gachaDataProvider);
            }
            if (itemDataProvider is SyncRewardsBoxesControllerDataProvider boxesDataProvider)
            {
                return new SyncRewardsBoxesTooltipHandler(manager, tooltipTransform, boxesDataProvider);
            }
            if (itemDataProvider is SyncCumulativePackInboxItemControllerDataProvider cumulativeDataProvider)
            {
                return new SyncCumulativePackInboxItemTooltipHandler(manager, tooltipTransform, cumulativeDataProvider);
            }
            return new EmptyInboxTooltipHandler();
        }

        // PORTED_RVA: 0x4e276cc
        public InboxItemTooltipController()
        {
        }
    }
}
