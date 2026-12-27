// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryResourceViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public sealed class MercenaryResourceViewController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Dialogs.Barracks.MercenaryResourceViewContainer _container;
        private readonly global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewModel _viewModel;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Models.Model.Mercenaries.Token.MercenaryTokenDescription> _tokenSelection;

        // PORTED_RVA: 0x52b5de0
        public MercenaryResourceViewController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Barracks.MercenaryResourceViewContainer container, global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewModel viewModel)
        {
            _manager = manager;
            _container = container;
            _viewModel = viewModel;
            _tokenSelection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Models.Model.Mercenaries.Token.MercenaryTokenDescription>();
        }

        // PORTED_RVA: 0x52c0a48
        protected override void OnActivate()
        {
            _viewModel.MercenarySelection.Selected += OnSelectedMercenary;
        }

        // PORTED_RVA: 0x52c0aec
        private void OnSelectedMercenary(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription> self, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription olditem, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription newitem)
        {
            DisposeControllers();
            if (newitem == null)
            {
                return;
            }
            var mercenary = _manager.Player.NewMercenaries.GetMercenary(newitem.Id);
            if (mercenary.IsLeft)
            {
                return;
            }
            var tokens = _manager.Player.NewMercenaries.GetAllPossibleTokensByMercenary(mercenary.AsRight);
            int index = 0;
            foreach (var tokenDesc in tokens)
            {
                var controller = _container.TokenControllers[index];
                controller.SetVisible(true);
                controller.Init(_manager, tokenDesc, _tokenSelection);
                index++;
            }
            for (int i = index; i < _container.TokenControllers.Count; i++)
            {
                _container.TokenControllers[i].SetVisible(false);
            }
            global::Models.Model.Mercenaries.MercenaryContract.MercenaryContractDescription.Enum.TryFromId(mercenary.AsRight.Id, out var contractDesc);
            _container.ContractItemController.Init(_manager, contractDesc, mercenary.AsRight);
        }

        // PORTED_RVA: 0x52c1140
        private void DisposeControllers()
        {
            _container.ContractItemController.Dispose();
            foreach (var controller in _container.TokenControllers)
            {
                controller.Dispose();
            }
        }

        // PORTED_RVA: 0x52c1298
        protected override void OnDeactivate()
        {
            _viewModel.MercenarySelection.Selected -= OnSelectedMercenary;
            DisposeControllers();
        }
    }
}
