// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationSbyteDataItemComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class LocationSbyteDataItemComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.LocationSbyteObjectComponentDescription>
    {
        protected global::Assets.Core.Models.DataItems.DataItem<sbyte> _resource;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationSbyteDataItemObjectContainer _container;

        // PORTED_RVA: 0x4b10544
        public LocationSbyteDataItemComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.LocationSbyteObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationSbyteDataItemObjectContainer)container;
        }

        // PORTED_RVA: 0x4b10624
        protected override void OnInit()
        {
            _resource = ComponentDescription.GetLocationResource(_context.LocationModel, _locationObject);
            _resource.OnChange += OnChange;
            _container.InitLocationSbyteDataItem(ComponentDescription.GetAmount(_context.LocationModel, _locationObject));
        }

        // PORTED_RVA: 0x4b107b0
        private void OnChange(sbyte oldValue, sbyte newValue)
        {
            _container.UpdateLocationSbyteDataItem(oldValue, newValue);
        }

        // PORTED_RVA: 0x4b1086c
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
