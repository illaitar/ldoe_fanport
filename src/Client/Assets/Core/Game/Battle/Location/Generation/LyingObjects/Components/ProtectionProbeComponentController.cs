// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ProtectionProbeComponentController
using System.Collections.Generic;
using Assets.Core.Any.HpHud;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ProtectionProbeComponentController : LocationObjectModelComponentController<ProtectionProbeComponentDescription>
    {
        private ObjectHealthComponentDescription _healthComponent;
        private LocationSbyteObjectComponentDescription _stateComponent;
        private DataItem<int> _healthResource;
        private DataItem<sbyte> _stateResource;
        private MainUiHudLocationObjectController _hpHudController;

        // PORTED_RVA: 0x4b19680
        public ProtectionProbeComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, ProtectionProbeComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b196f8
        protected override void OnInit()
        {
            _healthComponent = _locationObject.Description.Components.Get<ObjectHealthComponentDescription>(ComponentDescription.HealthComponentId);
            _stateComponent = _locationObject.Description.Components.Get<LocationSbyteObjectComponentDescription>(ComponentDescription.StateComponentId);
            _healthResource = _healthComponent.GetLocationResource(_context.LocationModel, _locationObject);
            _stateResource = _stateComponent.GetLocationResource(_context.LocationModel, _locationObject);
            _healthResource.OnChange += OnHealthChanged;
            _stateResource.OnChange += OnStateChanged;
            _context.Player.Character.Died += OnCharacterDied;
            RestoreRepairStateIfNeeded();
            UpdateHpHud(_stateResource.GetValue());
        }

        // PORTED_RVA: 0x4b19c48
        private void OnHealthChanged(int oldValue, int newValue)
        {
            if (_hpHudController != null)
            {
                _hpHudController.UpdateHp(newValue, _healthComponent.Amount);
            }

            if (newValue <= 0 && _stateResource.GetValue() == ComponentDescription.ActiveState)
            {
                InterruptProtection();
            }
        }

        // PORTED_RVA: 0x4b19db0
        private void OnStateChanged(sbyte oldValue, sbyte newValue)
        {
            if (newValue == ComponentDescription.ActiveState)
            {
                _healthComponent.SetAmount(_context.LocationModel, _locationObject, _healthComponent.Amount);
            }

            UpdateHpHud(newValue);
        }

        // PORTED_RVA: 0x4b19e44
        private void OnCharacterDied(CharacterModel character)
        {
            InterruptProtection();
        }

        // PORTED_RVA: 0x4b19cec
        private void InterruptProtection()
        {
            if (_stateResource.GetValue() != ComponentDescription.ActiveState && !IsProducerRunning())
            {
                return;
            }

            RestoreRepairState();
            if (!string.IsNullOrEmpty(ComponentDescription.InterruptEventId))
            {
                _context.ManagerModelView.GameEventsManager.TriggerEvent(ComponentDescription.InterruptEventId);
            }

            StopProducer();
        }

        // PORTED_RVA: 0x4b199b4
        private void RestoreRepairStateIfNeeded()
        {
            if (IsProducerRunning())
            {
                RestoreRepairState();
                StopProducer();
            }
            else if (_stateResource.GetValue() == ComponentDescription.ActiveState)
            {
                RestoreRepairState();
            }
        }

        // PORTED_RVA: 0x4b19eb0
        private void RestoreRepairState()
        {
            if (_stateResource.GetValue() != ComponentDescription.IdleState)
            {
                _stateComponent.SetAmount(_context.LocationModel, _locationObject, ComponentDescription.IdleState);
            }

            if (_healthResource.GetValue() != ComponentDescription.RepairHealth)
            {
                _healthComponent.SetAmount(_context.LocationModel, _locationObject, ComponentDescription.RepairHealth);
            }
        }

        // PORTED_RVA: 0x4b19e48
        private bool IsProducerRunning()
        {
            if (string.IsNullOrEmpty(ComponentDescription.ProducerId))
            {
                return false;
            }

            ProducerManager producerManager = _context.Player.Context.ProducerManager;
            if (producerManager == null)
            {
                return false;
            }

            return producerManager.IsAnyRunning(ComponentDescription.ProducerId);
        }

        // PORTED_RVA: 0x4b19fa8
        private void StopProducer()
        {
            if (string.IsNullOrEmpty(ComponentDescription.ProducerId))
            {
                return;
            }

            ProducerManager producerManager = _context.Player.Context.ProducerManager;
            if (producerManager == null)
            {
                return;
            }

            IReadOnlyList<ProducerHandle> handles = producerManager.GetRunningHandles(ComponentDescription.ProducerId);
            foreach (ProducerHandle handle in handles)
            {
                producerManager.Stop(handle);
            }
        }

        // PORTED_RVA: 0x4b19a44
        private void UpdateHpHud(sbyte state)
        {
            if (state != ComponentDescription.ActiveState)
            {
                DisposeHpHud();
                return;
            }

            if (_hpHudController == null)
            {
                _hpHudController = _context.ManagerModelView.CacheManager.Take<MainUiHudLocationObjectController>(Manager.CacheType.Object, _healthComponent.HpBarPrefabPoolId);
                _hpHudController.Init(_context.ManagerModelView.ViewContext, _locationObjectContainer.GetTransform(), _healthComponent.HpBarOffset, _healthResource.GetValue(), _healthComponent.Amount);
            }
            else
            {
                _hpHudController.UpdateHp(_healthResource.GetValue(), _healthComponent.Amount);
            }
        }

        // PORTED_RVA: 0x4b1a334
        protected override void OnDispose()
        {
            _healthResource.OnChange -= OnHealthChanged;
            _stateResource.OnChange -= OnStateChanged;
            _context.Player.Character.Died -= OnCharacterDied;
            DisposeHpHud();
        }

        // PORTED_RVA: 0x4b1a29c
        private void DisposeHpHud()
        {
            if (_hpHudController == null)
            {
                return;
            }

            _hpHudController.Dispose();
            _hpHudController = null;
        }
    }
}
