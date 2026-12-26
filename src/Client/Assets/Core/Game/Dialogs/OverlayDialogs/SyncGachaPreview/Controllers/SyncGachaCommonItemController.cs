// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Controllers.SyncGachaCommonItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Views;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Sync.Controllers.Inventories;
using Client.Models.References;
using LdoeClient.Controllers;
using Models.Model.InventoryItem;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Controllers
{
    public class SyncGachaCommonItemController : Controller
    {
        private readonly ItemCountController _itemController;
        private readonly ItemPerkController _perkController;

        // PORTED_RVA: 0x4f2b854
        public SyncGachaCommonItemController(SyncGachaItemView view, IInventoryItemDescription item, int amount, TooltipModelView tooltip, LoadManager loadManager, References references)
        {
            var itemViewDescription = references.SyncInventoryItemViewDescriptions[item.Id];
            _itemController = new ItemCountController(view.ItemCountView, item, amount, loadManager, itemViewDescription, tooltip, false);
            _perkController = new ItemPerkController(view.ItemCountView, item);
        }

        // PORTED_RVA: 0x4f2ba10
        public override void Activate()
        {
            _itemController.Activate();
            _perkController.Activate();
        }

        // PORTED_RVA: 0x4f2ba48
        public override void Deactivate()
        {
            _itemController.Deactivate();
            _perkController.Deactivate();
        }
    }
}
