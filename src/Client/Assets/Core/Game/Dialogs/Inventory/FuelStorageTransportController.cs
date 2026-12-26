// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.FuelStorageTransportController
using System;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.Containers.FuelStorage;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class FuelStorageTransportController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly TransportModel _model;
        private readonly LimitedResource _resource;
        private readonly FuelStorageTransportDescription _description;
        private readonly FuelStorageTransportItemContainer _container;
        private const string SoundsInterfaceFuel = "sounds_interface_fuel";

        // PORTED_RVA: 0x5043d68
        public FuelStorageTransportController(GameManager manager, LimitedResource fuelStorageResource, FuelStorageTransportDescription description, FuelStorageTransportItemContainer container)
        {
            _manager = manager;
            _resource = fuelStorageResource;
            _description = description;
            _container = container;
            _model = _manager.Player.LocationObjects.Get<TransportModel>(_description.Id);
        }

        // PORTED_RVA: 0x50441e0
        protected override void OnActivate()
        {
            _container.TransportIcon.sprite = _manager.LoadManager.GetSprite(_description.Icon);
            _container.Root.SetSafeActive(true);
            UpdateAmount();
            UpdateState();
            Attach();
        }

        // PORTED_RVA: 0x504426c
        private void UpdateAmount()
        {
            double storageAmount = _resource.GetAmount();
            double fuelAmount = _model.Fuel.GetAmount();
            double maxFuel = _model.Fuel.Maximum;
            double result = maxFuel - fuelAmount;
            if (!IsFuelTankEmpty() && fuelAmount != maxFuel)
            {
                result = Math.Min(storageAmount, result);
            }

            _container.FuelAmountText.text = ((int)result).ToString();
        }

        // PORTED_RVA: 0x5044648
        private void OnStorageResourceChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateAmount();
            UpdateState();
        }

        // PORTED_RVA: 0x50443a4
        private void UpdateState()
        {
            if (!_description.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _container.TransportState.State = 0;
                return;
            }

            if (IsTransportFull())
            {
                _container.TransportState.State = 2;
            }
            else if (IsFuelTankEmpty())
            {
                _container.TransportState.State = 3;
            }
            else
            {
                _container.TransportState.State = 1;
            }
        }

        // PORTED_RVA: 0x5044660
        private bool IsTransportFull()
        {
            return _model.Fuel.Maximum - _model.Fuel.GetAmount() < 0.01f;
        }

        // PORTED_RVA: 0x5044608
        private bool IsFuelTankEmpty()
        {
            return (int)_resource.GetAmount() < 1;
        }

        // PORTED_RVA: 0x50446d0
        private void FillTransport()
        {
            if (IsTransportFull())
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_fuel");
            double fillAmount = Math.Min(_resource.GetAmount(), _model.Fuel.Maximum - _model.Fuel.GetAmount());
            _model.Fuel.AddAmount(fillAmount);
            _resource.RemoveAmount(fillAmount);
        }

        // PORTED_RVA: 0x50444f8
        private void Attach()
        {
            _resource.AmountChanged += OnStorageResourceChanged;
            _container.Button.onClick.AddListener(FillTransport);
        }

        // PORTED_RVA: 0x5044834
        private void Detach()
        {
            _resource.AmountChanged -= OnStorageResourceChanged;
            _container.Button.onClick.RemoveListener(FillTransport);
        }

        // PORTED_RVA: 0x5044944
        protected override void OnDeactivate()
        {
            Detach();
            _container.Root.SetSafeActive(false);
        }
    }
}
