// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.States.DeliveryContractsScrollController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.States
{
    public class DeliveryContractsScrollController : DeliveryContractsDialogStateBase
    {
        private readonly ActionModel<string> _actionModel = new ActionModel<string>();
        private readonly DeliveryContractItemController[] _contracts;

        // PORTED_RVA: 0x51fe0e0
        public DeliveryContractsScrollController(GameManager manager, DeliveryContractsDialogContainer container, DeliveryViewDescription viewDescription, DeliveryContractsViewModel viewModel)
            : base(manager, container, viewDescription, viewModel)
        {
            _contracts = new DeliveryContractItemController[_viewDescription.ContractsQuantity];
        }

        // PORTED_RVA: 0x520833c
        protected override void OnInit()
        {
            InitContracts();
            _viewModel.ContractsChanged += OnContractsChanged;
        }

        // PORTED_RVA: 0x52083d0
        private void InitContracts()
        {
            if (_container.Items == null || _container.Items.Length == 0)
            {
                _container.Items = new DeliveryContractItemContainer[_viewDescription.ContractsQuantity];
                for (int i = 0; i < _viewDescription.ContractsQuantity; i++)
                {
                    GameObject go = Object.Instantiate(_container.DeliveryContractCardPrefab, Vector3.zero, Quaternion.identity);
                    go.name = string.Format("{0}_{1}", go.name, i);
                    RectTransform rect = go.transform as RectTransform;
                    rect.SetParent(_container.DeliveryContractCardParent, false);
                    rect.SetSiblingIndex(i);
                    go.SetSafeActive(i < _viewModel.ActiveContracts.Count);
                    _container.Items[i] = go.GetComponent<DeliveryContractItemContainer>();
                }
            }
            for (int i = 0; i < _viewModel.ActiveContracts.Count; i++)
            {
                DeliveryContractItemContainer itemContainer = _container.Items[i];
                DeliveryContractViewDescription contractDesc = _viewDescription.Contracts[_viewModel.ActiveContracts[i]];
                DeliveryContractItemController controller = new DeliveryContractItemController(_manager, _viewModel, _actionModel, contractDesc, itemContainer);
                controller.Init();
                _contracts[i] = controller;
            }
        }

        // PORTED_RVA: 0x5208854
        private void DisposeContracts()
        {
            for (int i = 0; i < _contracts.Length; i++)
            {
                _contracts[i]?.Dispose();
            }
        }

        // PORTED_RVA: 0x52088b4
        private void OnSelected(string newItem)
        {
            _viewModel.SelectContract(newItem);
        }

        // PORTED_RVA: 0x52088c8
        private void OnContractsChanged()
        {
            DisposeContracts();
            InitContracts();
        }

        // PORTED_RVA: 0x52088e0
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x52088e4
        protected override void OnDeactivate()
        {
        }

        // PORTED_RVA: 0x52088e8
        protected override void Attach()
        {
            _actionModel.Action += OnSelected;
        }

        // PORTED_RVA: 0x520898c
        protected override void Detach()
        {
            _actionModel.Action -= OnSelected;
        }

        // PORTED_RVA: 0x5208a30
        protected override void OnDispose()
        {
            _viewModel.ContractsChanged -= OnContractsChanged;
            DisposeContracts();
        }
    }
}
