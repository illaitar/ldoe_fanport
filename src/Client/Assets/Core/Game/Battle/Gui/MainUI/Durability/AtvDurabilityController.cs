// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Durability.AtvDurabilityController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;

namespace Assets.Core.Game.Battle.Gui.MainUI.Durability
{
    public class AtvDurabilityController : IDurabilityController
    {
        private const float AtvBrokenTrigger = 0.15f;
        private const string AtvWheelsEquipTag = "atv_wheels_equip";
        private const string RamTagToken = "atv_armor_equip";
        private TransportModel _currentAtvTransport;
        private readonly HashSet<IDurabilityInventoryStack> _atvModuleStacks;
        private GameManager _manager;
        private CharacterModelView _characterModelView;
        private DurabilityContainer _container;

        // PORTED_RVA: 0x4ce203c
        public void Init(GameManager manager, CharacterModelView characterModelView, DurabilityContainer container)
        {
            _manager = manager;
            _characterModelView = characterModelView;
            _container = container;
            _characterModelView.Model.TransportChanged += OnTransportChanged;
            UpdateAtvDurabilityStates();
        }

        // PORTED_RVA: 0x4ce21e0
        private void OnTransportChanged()
        {
            UpdateAtvDurabilityStates();
        }

        // PORTED_RVA: 0x4ce211c
        private void UpdateAtvDurabilityStates()
        {
            TransportModel transport = _characterModelView.Model.Transport;
            if (transport == null || transport.TransportType != "atv")
            {
                UnbindAtvTransport();
                _container.HideAtvGroup();
                return;
            }

            if (_currentAtvTransport != transport)
            {
                BindAtvTransport(transport);
            }

            ApplyAtvStates();
        }

        // PORTED_RVA: 0x4ce25b8
        private void BindAtvTransport(TransportModel transport)
        {
            UnbindAtvTransport();
            _currentAtvTransport = transport;
            _currentAtvTransport.ModuleBox.StackAdded += OnAtvModuleStackChanged;
            _currentAtvTransport.ModuleBox.StackRemoved += OnAtvModuleStackChanged;
            _currentAtvTransport.Health.AmountChanged += HealthOnAmountChanged;
            RefreshAtvDurabilityStackSubscriptions();
        }

        // PORTED_RVA: 0x4ce21e4
        private void UnbindAtvTransport()
        {
            if (_currentAtvTransport != null)
            {
                _currentAtvTransport.ModuleBox.StackAdded -= OnAtvModuleStackChanged;
                _currentAtvTransport.ModuleBox.StackRemoved -= OnAtvModuleStackChanged;
                _currentAtvTransport.Health.AmountChanged -= HealthOnAmountChanged;
            }

            foreach (IDurabilityInventoryStack stack in _atvModuleStacks)
            {
                stack.DurabilityChanged -= OnAtvModuleDurabilityChanged;
            }

            _atvModuleStacks.Clear();
            _currentAtvTransport = null;
        }

        // PORTED_RVA: 0x4ce2c5c
        private void OnAtvModuleStackChanged(IInventoryCell cell, IInventoryStack stack)
        {
            RefreshAtvDurabilityStackSubscriptions();
            ApplyAtvStates();
        }

        // PORTED_RVA: 0x4ce2c74
        private void HealthOnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            ApplyAtvStates();
        }

        // PORTED_RVA: 0x4ce28b8
        private void RefreshAtvDurabilityStackSubscriptions()
        {
            foreach (IDurabilityInventoryStack stack in _atvModuleStacks)
            {
                stack.DurabilityChanged -= OnAtvModuleDurabilityChanged;
            }

            _atvModuleStacks.Clear();
            if (_currentAtvTransport == null)
            {
                return;
            }

            foreach (IInventoryCell cell in _currentAtvTransport.ModuleBox.Cells)
            {
                if (cell.Stack is IDurabilityInventoryStack durabilityStack)
                {
                    durabilityStack.DurabilityChanged += OnAtvModuleDurabilityChanged;
                    _atvModuleStacks.Add(durabilityStack);
                }
            }
        }

        // PORTED_RVA: 0x4ce2c78
        private void OnAtvModuleDurabilityChanged(IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            ApplyAtvStates();
        }

        // PORTED_RVA: 0x4ce278c
        private void ApplyAtvStates()
        {
            if (_currentAtvTransport == null)
            {
                _container.HideAtvGroup();
                return;
            }

            IDurabilityInventoryStack wheelsModule = GetWheelsModule(_currentAtvTransport);
            IDurabilityInventoryStack ramModule = GetRamModule(_currentAtvTransport);
            _container.SetAtvArmorState(IsLowAtvModuleDurability((LimitedResource)_currentAtvTransport.Health) ? 1 : 0);
            _container.SetAtvWheelsState(IsLowAtvModuleDurability(wheelsModule) ? 1 : 0);
            _container.SetAtvRamState(IsLowAtvModuleDurability(ramModule) ? 1 : 0);
        }

        // PORTED_RVA: 0x4ce2c7c
        private IDurabilityInventoryStack GetWheelsModule(TransportModel transport)
        {
            foreach (IInventoryCell cell in transport.ModuleBox.Cells)
            {
                if (cell is TagInventoryCell tagCell && tagCell.Tag == AtvWheelsEquipTag)
                {
                    return cell.Stack as IDurabilityInventoryStack;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4ce2e1c
        private IDurabilityInventoryStack GetRamModule(TransportModel transport)
        {
            foreach (IInventoryCell cell in transport.ModuleBox.Cells)
            {
                if (cell.Stack is IDurabilityInventoryStack durabilityStack && IsRamStack(durabilityStack))
                {
                    return durabilityStack;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4ce3154
        private bool IsRamStack(IDurabilityInventoryStack stack)
        {
            return stack.GetDescription().Tags != null && stack.GetDescription().Tags.Contains(RamTagToken);
        }

        // PORTED_RVA: 0x4ce2fd0
        private bool IsLowAtvModuleDurability(IDurabilityInventoryStack stack)
        {
            if (stack == null)
            {
                return false;
            }

            int maximumDurability = stack.GetMaximumDurability();
            if (maximumDurability <= 0)
            {
                return false;
            }

            return (float)stack.Durability / (float)maximumDurability < AtvBrokenTrigger;
        }

        // PORTED_RVA: 0x4ce2f48
        private bool IsLowAtvModuleDurability(LimitedResource limitedResource)
        {
            return limitedResource.GetAmount() / (double)limitedResource.Maximum < AtvBrokenTrigger;
        }

        // PORTED_RVA: 0x4ce32ac
        public void Dispose()
        {
            _characterModelView.Model.TransportChanged -= OnTransportChanged;
            UnbindAtvTransport();
        }

        // PORTED_RVA: 0x4ce3344
        public AtvDurabilityController()
        {
            _atvModuleStacks = new HashSet<IDurabilityInventoryStack>();
        }
    }
}
