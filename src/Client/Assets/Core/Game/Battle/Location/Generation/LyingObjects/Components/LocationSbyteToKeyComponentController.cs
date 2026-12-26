// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationSbyteToKeyComponentController
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class LocationSbyteToKeyComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.LocationSbyteObjectComponentDescription>
    {
        private global::Assets.Core.Models.DataItems.DataItem<sbyte> _resource;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationSbyteToKeyObjectContainer _container;
        private readonly global::System.Collections.Generic.List<string> _associationKeys;

        // PORTED_RVA: 0x4b10920
        public LocationSbyteToKeyComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.LocationSbyteObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationSbyteToKeyObjectContainer)container;
            _associationKeys = _context.References.ContentViews[locationObject.Description.Id].ParamsNode.GetStringList("association_keys");
        }

        // PORTED_RVA: 0x4b10a94
        protected override void OnInit()
        {
            _resource = ComponentDescription.GetLocationResource(_context.LocationModel, _locationObject);
            _resource.OnChange += OnChange;
            _container.InitLocationSbyteToKey(GetPoolId(ComponentDescription.GetAmount(_context.LocationModel, _locationObject)));
        }

        // PORTED_RVA: 0x4b10cdc
        private void OnChange(sbyte oldValue, sbyte newValue)
        {
            _container.UpdateLocationSbyteToKey(GetPoolId(oldValue), GetPoolId(newValue));
        }

        // PORTED_RVA: 0x4b10c2c
        private string GetPoolId(sbyte val)
        {
            string key = _associationKeys[val];
            if (!string.IsNullOrEmpty(key))
            {
                key = _context.References.DragBoxObjectViews[key].PoolId;
            }
            return key;
        }

        // PORTED_RVA: 0x4b10db8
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
