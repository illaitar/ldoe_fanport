// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.HordeRootsBehaviourController
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class HordeRootsBehaviourController : LocationBehaviourControllerBase<HordeRootsBehaviourDescription, SimpleBehaviourContext>
    {
        private LocationModel _location;
        private HordeRootsLocationComponent _hordeRootsComponent;
        private global::Assets.Core.Models.Arguments.Arguments _args;

        // PORTED_RVA: 0x5d4daf4
        public HordeRootsBehaviourController(HordeRootsBehaviourDescription behaviourDescription, SimpleBehaviourContext behaviourContext)
            : base(behaviourDescription, behaviourContext)
        {
        }

        // PORTED_RVA: 0x5d4db54
        protected override void OnInit()
        {
            _location = BehaviourContext.BattleController.Location;
            _hordeRootsComponent = BehaviourDescription.GetHordeRootsComponent(_location);
            _args = new global::Assets.Core.Models.Arguments.Arguments();
            _args.AddEntity("player", BehaviourContext.BattleController.Manager.Player);
            _args.AddEntity("character", BehaviourContext.BattleController.Manager.Player.Character);
            _args.Set<IEntity>("location", BehaviourContext.BattleController.Location);
        }

        // PORTED_RVA: 0x5d4dcf8
        protected override void OnBehaviourInit()
        {
            UpdateRoots();
        }

        // PORTED_RVA: 0x5d4dd7c
        protected override void Attach()
        {
            _location.LocationObjects.Added += LocationObjectsChanged;
            _location.LocationObjects.Removed += LocationObjectsChanged;
            _location.TriggerChanged += OnLocationTriggerChanged;
        }

        // PORTED_RVA: 0x5d4ded4
        private void OnLocationTriggerChanged(string triggerId, bool value)
        {
            UpdateRoots();
        }

        // PORTED_RVA: 0x5d4ded8
        private void LocationObjectsChanged(IndexedCollection<LocationObjectModel, EntityContext> collection, LocationObjectModel item)
        {
            UpdateRoots();
        }

        // PORTED_RVA: 0x5d4dcfc
        private void UpdateRoots()
        {
            BehaviourDescription.UpdateRoots(_hordeRootsComponent, BehaviourContext.BattleController.Manager.Player, _args);
        }

        // PORTED_RVA: 0x5d4dedc
        protected override void Detach()
        {
            _location.LocationObjects.Added -= LocationObjectsChanged;
            _location.LocationObjects.Removed -= LocationObjectsChanged;
            _location.TriggerChanged -= OnLocationTriggerChanged;
        }

        // PORTED_RVA: 0x5d4e034
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d4e038
        protected override void OnDispose()
        {
            _location = null;
            _hordeRootsComponent = null;
        }
    }
}
