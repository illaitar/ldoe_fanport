// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TransportDialog
using System.Linq;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TransportDialog : TransportDialogBase
    {
        private TransportContainer _bikeContainer;
        private IInventoryCell _bikeDragBoxCell;

        public override string DialogId
        {
            // PORTED_RVA: 0x50829f0
            get => "transport";
        }

        // PORTED_RVA: 0x5082a30
        protected override void OnShow()
        {
            base.OnShow();
            _bikeContainer = (TransportContainer)_container;
            _bikeDragBoxCell = _transportModel.DragBoxInventories.Cells.First();
            _bikeContainer.TransportCargoCellController.Init(Manager, _bikeDragBoxCell, _battleController.BattleContext, _characterModel, _transportModel);
            _bikeContainer.TransportCargoCellController.Container.TakeCargoButton.onClick.AddListener(OnTakeCargoPressed);
        }

        // PORTED_RVA: 0x5082c50
        protected override void OnHide()
        {
            base.OnHide();
            _bikeContainer.TransportCargoCellController.Container.TakeCargoButton.onClick.RemoveListener(OnTakeCargoPressed);
            _bikeContainer.TransportCargoCellController.Dispose();
            _bikeDragBoxCell = null;
        }

        // PORTED_RVA: 0x5082d2c
        protected override void OnDispose()
        {
            if (_bikeContainer != null)
            {
                _bikeContainer.TransportCargoCellController.Dispose();
            }
            _bikeDragBoxCell = null;
            base.OnDispose();
        }

        // PORTED_RVA: 0x5082dc8
        private void OnTakeCargoPressed()
        {
            string resolverId = Manager.References.ContentViews["transport_cargo_cell_panel"].ParamsNode.GetString("take_cargo_button_resolver");
            ILocationActionResolver resolver = Manager.References.LocationActionResolversDescriptions[resolverId];
            _transportModel.SetSelectedDragBoxCell(_bikeDragBoxCell);
            if (resolver.Check(_battleController.BattleContext, _characterModel, _transportModel.TransportDragBoxModel, new Reasoner()))
            {
                resolver.Resolve(_battleController.BattleContext, _characterModel, _transportModel.TransportDragBoxModel);
            }
            _transportModel.ClearSelectedDragBoxCell();
            OnCloseClick();
        }

        // PORTED_RVA: 0x508313c
        protected override string GetStatsDialogId()
        {
            return "motorcycle_mods_stats";
        }

        // PORTED_RVA: 0x508317c
        public TransportDialog()
        {
        }
    }
}
