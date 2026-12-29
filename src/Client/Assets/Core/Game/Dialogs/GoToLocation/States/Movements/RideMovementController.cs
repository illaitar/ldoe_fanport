// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.RideMovementController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Transport.View;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public sealed class RideMovementController : MovementControllerBase
    {
        [SerializeField]
        private Image _transportIcon;

        [SerializeField]
        private GameObject _priceRoot;

        [SerializeField]
        private CustomText _priceLabel;

        private bool _isRide;
        private TransportModel _transportModel;
        private readonly List<IResource> _rideResources = new List<IResource>();

        // PORTED_RVA: 0x50180b4
        protected override void OnInit()
        {
            SetupTransport();
            UpdatePrice();
            AttachGlobalMapTransportChanged();
        }

        // PORTED_RVA: 0x5018324
        private void UpdatePrice()
        {
            if (_transportModel == null)
            {
                return;
            }
            int fuelPrice = Movement.GetFuelPrice(LocationDescription, _transportModel);
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan != null)
            {
                fuelPrice = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan.ChopperFuelCost;
            }
            _priceRoot.SetActive(fuelPrice != 0);
            _priceLabel.text = fuelPrice.ToString();
        }

        // PORTED_RVA: 0x50180d4
        private void SetupTransport()
        {
            _transportModel = Manager.Player.Transport.GetGlobalMapTransport();
            var rideResult = Movement.CheckRideToPoint(LocationDescription, _transportModel);
            _isRide = (int)rideResult != 3;
            SetMovementActive(_isRide);
            UpdateMoveButtonInteractable((int)rideResult == 0);
            _timeLabel.enabled = _isRide;
            SetTransportIcon(_transportModel?.Description.Id);
            if (!_isRide)
            {
                return;
            }
            if ((int)rideResult == 1)
            {
                _timeLabel.text = LocalizationManager.GetTermTranslation("ui_not_enough_fuel_label");
                return;
            }
            int timeSec = (int)(Distance / _transportModel.TransportDescription.RideSpeed);
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan != null)
            {
                var plan = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan;
                timeSec = Mathf.CeilToInt(Mathf.Clamp((float)plan.WeightedDistance * 0.35f, 1.0f, 2.0f));
            }
            _timeLabel.text = timeSec > 0 ? TextHelper.ParsTime(timeSec) : string.Empty;
        }

        // PORTED_RVA: 0x5018944
        protected override void OnSecondsRateTick()
        {
            if (_isRide)
            {
                UpdateMoveButtonInteractable(true);
            }
        }

        // PORTED_RVA: 0x5018958
        protected override async void OnMoveClick()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToCell.HasValue)
            {
                var ow = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance;
                var target = ow.PendingGoToCell.Value;
                if (ow.StartMapTravel(target, global::Client.Core.OpenWorld.OpenWorldTravelMode.Ride, out _))
                {
                    CallMovementStarted();
                }
                return;
            }
            if (!await IsMovementAllowedAsync())
            {
                return;
            }
            CrashlyticsManager.GlobalMapMovement(
                Movement.GlobalMapLocationDescription.Id,
                LocationDescription.Id,
                string.Concat("ride, transport:", _transportModel.Description.Id));
            Movement.MoveToPoint(LocationDescription);
            int fuelPrice = Movement.GetFuelPrice(_transportModel);
            Movement.Ride(_transportModel);
            Manager.AnalyticsManager.HeroChangeLocation(LocationDescription.Id, fuelPrice, _transportModel.Description.Id);
            Manager.AnalyticsManager.SendGasolineUseOnRide(_transportModel.TransportDescription.AnalyticsId, LocationDescription.Id, fuelPrice);
            CallMovementStarted();
        }

        // PORTED_RVA: 0x5018a00
        protected override bool IsMovementAvailable()
        {
            var rideResult = Movement.CheckRideToPoint(LocationDescription, _transportModel);
            return LocationDescription.RideRequirement.Check(Manager.Player) && (int)rideResult == 0;
        }

        // PORTED_RVA: 0x50183a4
        private void AttachGlobalMapTransportChanged()
        {
            foreach (TransportModel transport in Manager.Player.Transport.GetAllTransport())
            {
                IResource rideResource = transport.Resources.Get<IResource>("motorcycle_ride");
                rideResource.AmountChanged += OnCurrentTransportChange;
                _rideResources.Add(rideResource);
            }
        }

        // PORTED_RVA: 0x5018af0
        private void DetachGlobalMapTransportChanged()
        {
            foreach (IResource rideResource in _rideResources)
            {
                rideResource.AmountChanged -= OnCurrentTransportChange;
            }
            _rideResources.Clear();
        }

        // PORTED_RVA: 0x5018d20
        private void OnCurrentTransportChange(IResource resource, double oldvalue, double newvalue)
        {
            SetupTransport();
        }

        // PORTED_RVA: 0x5018880
        private void SetTransportIcon(string transportId)
        {
            if (string.IsNullOrEmpty(transportId))
            {
                return;
            }
            TransportView view = Manager.References.TransportViews[transportId];
            _transportIcon.sprite = Manager.LoadManager.GetSprite(view.GlobalMapIcon);
        }

        // PORTED_RVA: 0x5018d24
        public override void Dispose()
        {
            DetachGlobalMapTransportChanged();
            base.Dispose();
        }

        // PORTED_RVA: 0x5018d40
        public RideMovementController()
        {
        }
    }
}
