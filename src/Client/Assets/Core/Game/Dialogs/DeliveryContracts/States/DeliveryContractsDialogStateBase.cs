// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.States.DeliveryContractsDialogStateBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.DeliveryContracts.States
{
    public abstract class DeliveryContractsDialogStateBase
    {
        private bool _isActive;
        protected readonly global::Assets.Core.Manager.GameManager _manager;
        protected readonly global::Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractsViewModel _viewModel;
        protected readonly global::Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractsDialogContainer _container;
        protected readonly global::Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryViewDescription _viewDescription;

        // PORTED_RVA: 0x5204700
        protected DeliveryContractsDialogStateBase(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractsDialogContainer container, global::Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryViewDescription viewDescription, global::Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractsViewModel viewModel)
        {
            _manager = manager;
            _viewModel = viewModel;
            _container = container;
            _viewDescription = viewDescription;
        }

        // PORTED_RVA: 0x51fe3bc
        public void Init()
        {
            OnInit();
        }

        // PORTED_RVA: 0x51ff044
        public void Activate()
        {
            if (!_isActive)
            {
                _isActive = true;
                OnActivate();
                Attach();
            }
        }

        // PORTED_RVA: 0x51ff00c
        public void Deactivate()
        {
            if (_isActive)
            {
                _isActive = false;
                OnDeactivate();
                Detach();
            }
        }

        // PORTED_RVA: 0x51ff498
        public void Dispose()
        {
            OnDispose();
        }

        protected abstract void OnInit();
        protected abstract void OnActivate();
        protected abstract void OnDeactivate();
        protected abstract void Attach();
        protected abstract void Detach();
        protected abstract void OnDispose();
    }
}
