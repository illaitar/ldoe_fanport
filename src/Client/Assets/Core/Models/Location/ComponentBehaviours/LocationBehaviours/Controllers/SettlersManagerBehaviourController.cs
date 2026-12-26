// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.SettlersManagerBehaviourController
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class SettlersManagerBehaviourController : LocationBehaviourControllerBase<SettlersManagerBehaviourDescription, SimpleBehaviourContext>
    {
        private SettlersLocationComponent _incomingSettlersComponent;
        private SettlersLocationComponent _settlersComponent;
        private SettlersLocationViewComponent _settlersViewComponent;

        // PORTED_RVA: 0x5d50cc8
        public SettlersManagerBehaviourController(SettlersManagerBehaviourDescription behaviourDescription, SimpleBehaviourContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d50d28
        protected override void OnInit()
        {
            _incomingSettlersComponent = BehaviourDescription.GetIncomingSettlersComponent(BehaviourContext.BattleController.Location);
            _settlersComponent = BehaviourDescription.GetSettlersComponent(BehaviourContext.BattleController.Location);
            _settlersViewComponent = BehaviourDescription.GetSettlersViewComponent(BehaviourContext.BattleController.LocationModelView);
        }

        // PORTED_RVA: 0x5d50df8
        protected override void OnBehaviourInit()
        {
            BehaviourDescription.FillSettlersView(_incomingSettlersComponent, _settlersComponent, _settlersViewComponent);
        }

        // PORTED_RVA: 0x5d50e44
        protected override void Attach()
        {
            _incomingSettlersComponent.SettlerAdded += OnIncomingSettlerAdded;
            _incomingSettlersComponent.SettlerRemoved += OnIncomingSettlerRemoved;
            _settlersComponent.SettlerAdded += OnSettlerAdded;
            _settlersComponent.SettlerRemoved += OnSettlerRemoved;
            _settlersViewComponent.TakeSettler.Selected += OnTakeSettler;
        }

        // PORTED_RVA: 0x5d51074
        private void OnSettlerRemoved(SettlersItem settler)
        {
            BehaviourDescription.OnSettlerRemoved(_settlersViewComponent, settler);
        }

        // PORTED_RVA: 0x5d510cc
        private void OnSettlerAdded(SettlersItem settler)
        {
            BehaviourDescription.OnSettlerAdded(_settlersViewComponent, settler);
        }

        // PORTED_RVA: 0x5d51124
        private void OnDeleteSettler(Selection<SettlersItem> self, SettlersItem olditem, SettlersItem settlerId)
        {
            BehaviourDescription.RemoveSettler(_settlersComponent, settlerId);
        }

        // PORTED_RVA: 0x5d51174
        private void OnTakeSettler(Selection<SettlersItem> self, SettlersItem olditem, SettlersItem newSettlerId)
        {
            BehaviourDescription.TakeSettler(_settlersComponent, _incomingSettlersComponent, newSettlerId);
        }

        // PORTED_RVA: 0x5d511c4
        private void OnIncomingSettlerAdded(SettlersItem settler)
        {
            BehaviourDescription.OnIncomingSettlerAdded(_settlersViewComponent, settler);
        }

        // PORTED_RVA: 0x5d5121c
        private void OnIncomingSettlerRemoved(SettlersItem settler)
        {
            BehaviourDescription.OnIncomingSettlerRemoved(_settlersViewComponent, settler);
        }

        // PORTED_RVA: 0x5d51274
        protected override void Detach()
        {
            _incomingSettlersComponent.SettlerAdded -= OnIncomingSettlerAdded;
            _incomingSettlersComponent.SettlerRemoved -= OnIncomingSettlerRemoved;
            _settlersComponent.SettlerAdded -= OnSettlerAdded;
            _settlersComponent.SettlerRemoved -= OnSettlerRemoved;
            _settlersViewComponent.TakeSettler.Selected -= OnTakeSettler;
        }

        // PORTED_RVA: 0x5d514a4
        protected override void OnDisposeBehaviour()
        {
            BehaviourDescription.ClearSettlersView(_settlersViewComponent);
        }

        // PORTED_RVA: 0x5d514f4
        protected override void OnDispose()
        {
            _incomingSettlersComponent = null;
            _settlersComponent = null;
            _settlersViewComponent = null;
        }
    }
}
