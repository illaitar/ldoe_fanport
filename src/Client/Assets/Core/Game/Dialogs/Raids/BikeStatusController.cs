// PORTED_CLASS: Assets.Core.Game.Dialogs.Raids.BikeStatusController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Transport;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Raids
{
    public class BikeStatusController : ControllerBase
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private AlphaAnimation _alphaAnimation;
        [Space]
        [SerializeField]
        private CustomText _fuelAmount;
        [SerializeField]
        private CustomText _durabilityAmount;
        [Space]
        [SerializeField]
        private CustomText _moduleDurabilityAmount;
        [SerializeField]
        private Image _moduleImage;
        [SerializeField]
        private StateElementBase _moduleActiveState;
        private IState _driveState;
        private LimitedResource _fuel;
        private LimitedResource _health;
        private IInventoryCell _moduleCell;
        private IDurabilityInventoryStack _durabilityModuleStack;
        private GameManager _manager;
        private TransportStatusDescription _description;
        private bool _transportListen;

        // PORTED_RVA: 0x4ec5c10
        public void Init(GameManager manager)
        {
            _manager = manager;
            _description = new TransportStatusDescription(_manager.References.ContentViews["transport_status"].ParamsNode);
            _driveState = _manager.Player.Character.States["drive"];
            _driveState.Changed += DriveStateOnChanged;
            _manager.Player.Transport.CurrentTransportChanged += CurrentTransportOnChanged;
            _root.SetSafeActive(_driveState.Activated);
            UpdateState(_driveState.Activated, false);
        }

        // PORTED_RVA: 0x4ec69e0
        private void InitTransport()
        {
            TransportModel currentTransport = GetCurrentTransport();
            if (_transportListen || currentTransport == null)
            {
                return;
            }

            _transportListen = true;
            _fuel = currentTransport.Fuel;
            _fuel.AmountChanged += FuelOnAmountChanged;
            UpdateFuelAmount();

            _health = (LimitedResource)currentTransport.Health;
            _health.AmountChanged += HealthOnAmountChanged;
            UpdateHealthAmount();

            _moduleCell = currentTransport.ModuleBox.Single;
            _moduleCell.Changed += OnModuleCellChanged;
            UpdateModule();
        }

        // PORTED_RVA: 0x4ec710c
        private void FuelOnAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateFuelAmount();
            _manager.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("gasoline", Math.Abs((float)(newvalue - oldvalue)));
        }

        // PORTED_RVA: 0x4ec71d4
        private void HealthOnAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateHealthAmount();
        }

        // PORTED_RVA: 0x4ec71d8
        private void OnModuleCellChanged(IInventoryCell cell)
        {
            UpdateModule();
        }

        // PORTED_RVA: 0x4ec71dc
        private void DriveStateOnChanged(IState state)
        {
            UpdateState(state.Activated);
        }

        // PORTED_RVA: 0x4ec7294
        private void CurrentTransportOnChanged()
        {
            if (!_driveState.Activated)
            {
                return;
            }

            DisposeTransport();
            if (_alphaAnimation != null)
            {
                _alphaAnimation.Stop();
            }

            InitTransport();
            _root.SetSafeActive(_transportListen);
        }

        // PORTED_RVA: 0x4ec6830
        private void UpdateState(bool state, bool animate = true)
        {
            if (_alphaAnimation != null)
            {
                _alphaAnimation.Stop();
            }

            if (state)
            {
                InitTransport();
                if (_transportListen)
                {
                    if (animate && _alphaAnimation != null)
                    {
                        _alphaAnimation.Play();
                    }

                    _root.SetSafeActive(true);
                    return;
                }
            }
            else
            {
                DisposeTransport();
                if (animate && _alphaAnimation != null)
                {
                    _alphaAnimation.PlayInvert();
                    _alphaAnimation.AddOnFinish(_ => _root.SetSafeActive(false));
                    return;
                }
            }

            _root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4ec6d68
        private void UpdateFuelAmount()
        {
            _fuelAmount.text = (_fuel.GetAmount() / (float)_fuel.Maximum).ToString("P0");
        }

        // PORTED_RVA: 0x4ec6e20
        private void UpdateHealthAmount()
        {
            _durabilityAmount.text = (_health.GetAmount() / (float)_health.Maximum).ToString("P0");
        }

        // PORTED_RVA: 0x4ec6ed8
        private void UpdateModule()
        {
            if (_durabilityModuleStack != null)
            {
                _durabilityModuleStack.DurabilityChanged -= OnModuleDurabilityChanged;
            }

            _durabilityModuleStack = null;
            if (_moduleCell.Stack is IDurabilityInventoryStack durabilityStack)
            {
                _durabilityModuleStack = durabilityStack;
                _durabilityModuleStack.DurabilityChanged += OnModuleDurabilityChanged;
            }

            UpdateModuleIcon();
            UpdateModuleDurability();
        }

        // PORTED_RVA: 0x4ec79f8
        private void OnModuleDurabilityChanged(IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            UpdateModuleDurability();
        }

        // PORTED_RVA: 0x4ec7864
        private void UpdateModuleDurability()
        {
            _moduleDurabilityAmount.text = _durabilityModuleStack == null
                ? string.Empty
                : ((float)_durabilityModuleStack.Durability / _durabilityModuleStack.GetMaximumDurability()).ToString("P0");
        }

        // PORTED_RVA: 0x4ec75e8
        private void UpdateModuleIcon()
        {
            TransportModel currentTransport = GetCurrentTransport();
            if (currentTransport?.TransportType != "atv"
                && _moduleCell.Stack != null
                && _description.TryGetIconIdAndColor(_moduleCell.Stack.Id, out string iconId, out Color color))
            {
                _moduleActiveState.State = 1;
                _moduleImage.sprite = _manager.LoadManager.GetSprite(iconId);
                _moduleImage.color = color;
                return;
            }

            _moduleActiveState.State = 0;
        }

        // PORTED_RVA: 0x4ec7360
        private void DisposeTransport()
        {
            if (!_transportListen)
            {
                return;
            }

            _transportListen = false;
            if (_fuel != null)
            {
                _fuel.AmountChanged -= FuelOnAmountChanged;
            }

            if (_health != null)
            {
                _health.AmountChanged -= HealthOnAmountChanged;
            }

            if (_moduleCell != null)
            {
                _moduleCell.Changed -= OnModuleCellChanged;
            }

            if (_durabilityModuleStack != null)
            {
                _durabilityModuleStack.DurabilityChanged -= OnModuleDurabilityChanged;
            }
        }

        // PORTED_RVA: 0x4ec6c98
        private TransportModel GetCurrentTransport()
        {
            TransportModel transport = _manager.Player.Character.Transport;
            if (transport != null)
            {
                return transport;
            }

            string current = _manager.Player.Transport.Current;
            return string.IsNullOrEmpty(current) ? null : _manager.Player.Transport.TryGet<TransportModel>(current);
        }

        // PORTED_RVA: 0x4ec7aec
        public override void Dispose()
        {
            if (_driveState != null)
            {
                _driveState.Changed -= DriveStateOnChanged;
            }

            if (_manager != null)
            {
                _manager.Player.Transport.CurrentTransportChanged -= CurrentTransportOnChanged;
            }

            DisposeTransport();
            if (_alphaAnimation != null)
            {
                _alphaAnimation.StopAndReset();
            }
        }

        // PORTED_RVA: 0x4ec7cdc
        public BikeStatusController()
        {
        }
    }
}
