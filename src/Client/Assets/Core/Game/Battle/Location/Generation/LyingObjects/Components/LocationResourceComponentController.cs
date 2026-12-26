// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationResourceComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class LocationResourceComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription>
    {
        private global::Assets.Core.Models.Resources.IResource _resource;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationResourceComponentContainer _container;

        // PORTED_RVA: 0x4b0f93c
        public LocationResourceComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationResourceComponentContainer)container;
        }

        // PORTED_RVA: 0x4b0fa1c
        protected override void OnInit()
        {
            _resource = _context.LocationModel.Resources[ComponentDescription.GetResourceId()];
            _resource.AmountChanged += OnChange;
            _container.InitLocationResource(_resource.GetAmount());
        }

        // PORTED_RVA: 0x4b0fc9c
        private void OnChange(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            _container.UpdateLocationResource(oldValue, newValue);
        }

        // PORTED_RVA: 0x4b0fd58
        protected override void OnDispose()
        {
            if (_resource != null)
            {
                _resource.AmountChanged -= OnChange;
            }
            _resource = null;
        }
    }
}
