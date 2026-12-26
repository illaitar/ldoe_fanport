// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.DroneLifetimeController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class DroneLifetimeController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.UI.State.StateUnityEvent _stateUnityEvent;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _droneLifetimeStateAmount;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.IAmountObserver _droneLifetimeStateObserver;

        // PORTED_RVA: 0x4aa8904
        public DroneLifetimeController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.UI.State.StateUnityEvent stateUnityEvent, global::Assets.Core.Game.Dialogs.Drones.ClientDroneDescription clientDroneDescription)
        {
            _manager = manager;
            _stateUnityEvent = stateUnityEvent;
            _droneLifetimeStateAmount = clientDroneDescription.DroneLifetimeState;
            _droneLifetimeStateObserver = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.IAmountObserver>(
                _droneLifetimeStateAmount.Type,
                new object[] { manager.Player, _droneLifetimeStateAmount });
        }

        // PORTED_RVA: 0x4aa9d70
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x4aa9d74
        private void Attach()
        {
            _droneLifetimeStateObserver.Changed += OnDroneLifetimeStateChanged;
            _droneLifetimeStateObserver.Attach();
            _stateUnityEvent.SetState("DroneHighCharge");
        }

        // PORTED_RVA: 0x4aa9ef4
        private void OnDroneLifetimeStateChanged(global::Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.IAmountObserver observer)
        {
            double value = _droneLifetimeStateAmount.Generate(_manager.Player);
            _stateUnityEvent.State = (int)value;
        }

        // PORTED_RVA: 0x4aa9fdc
        private void Detach()
        {
            _droneLifetimeStateObserver.Detach();
            _droneLifetimeStateObserver.Changed -= OnDroneLifetimeStateChanged;
        }

        // PORTED_RVA: 0x4aaa134
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
