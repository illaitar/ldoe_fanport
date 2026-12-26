// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationIntDataItemComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class LocationIntDataItemComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.LocationIntObjectComponentDescription>
    {
        private global::Assets.Core.Models.DataItems.DataItem<int> _resource;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationIntDataItemObjectContainer _container;

        // PORTED_RVA: 0x4b0edd0
        public LocationIntDataItemComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.LocationIntObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationIntDataItemObjectContainer)container;
        }

        // PORTED_RVA: 0x4b0eeb0
        protected override void OnInit()
        {
            _resource = ComponentDescription.GetLocationResource(_context.LocationModel, _locationObject);
            _resource.OnChange += OnChange;
            _container.InitLocationIntDataItem(ComponentDescription.GetAmount(_context.LocationModel, _locationObject));
        }

        // PORTED_RVA: 0x4b0f03c
        private void OnChange(int oldValue, int newValue)
        {
            _container.UpdateLocationIntDataItem(oldValue, newValue, ComponentDescription.Delay);
        }

        // PORTED_RVA: 0x4b0f110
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
