// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationFloatDataItemComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class LocationFloatDataItemComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.LocationFloatObjectComponentDescription>
    {
        private global::Assets.Core.Models.DataItems.DataItem<float> _resource;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationFloatDataItemObjectContainer _container;

        // PORTED_RVA: 0x4b0e9ec
        public LocationFloatDataItemComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.LocationFloatObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationFloatDataItemObjectContainer)container;
        }

        // PORTED_RVA: 0x4b0eacc
        protected override void OnInit()
        {
            _resource = ComponentDescription.GetLocationResource(_context.LocationModel, _locationObject);
            _resource.OnChange += OnChange;
            _container.InitLocationFloatDataItem(ComponentDescription.GetAmount(_context.LocationModel, _locationObject));
        }

        // PORTED_RVA: 0x4b0ec60
        private void OnChange(float oldValue, float newValue)
        {
            _container.UpdateLocationFloatDataItem(oldValue, newValue);
        }

        // PORTED_RVA: 0x4b0ed1c
        protected override void OnDispose()
        {
            if (_resource != null)
            {
                _resource.OnChange -= OnChange;
            }
            _resource = null;
        }
    }
}
