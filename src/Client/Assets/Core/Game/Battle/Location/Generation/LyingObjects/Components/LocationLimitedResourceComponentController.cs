// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationLimitedResourceComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class LocationLimitedResourceComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription>
    {
        private global::Assets.Core.Models.Resources.LimitedResource _resource;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationLimitedResourceComponentContainer _container;

        // PORTED_RVA: 0x4b0f1c4
        public LocationLimitedResourceComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationLimitedResourceComponentContainer)container;
        }

        // PORTED_RVA: 0x4b0f2a4
        protected override void OnInit()
        {
            _resource = _context.LocationModel.Resources.Get<global::Assets.Core.Models.Resources.LimitedResource>(ComponentDescription.GetResourceId());
            _resource.AmountChanged += OnChange;
            _container.InitLocationLimitedResource(_resource.GetAmount(), _resource.Maximum);
        }

        // PORTED_RVA: 0x4b0f4c4
        private void OnChange(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            _container.UpdateLocationLimitedResource(oldValue, newValue, _resource.Maximum);
        }

        // PORTED_RVA: 0x4b0f5a0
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
