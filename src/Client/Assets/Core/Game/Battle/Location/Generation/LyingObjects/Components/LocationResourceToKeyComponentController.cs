// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationResourceToKeyComponentController
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class LocationResourceToKeyComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription>
    {
        private global::Assets.Core.Models.Resources.IResource _resource;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationResourceToKeyObjectContainer _container;
        private readonly global::System.Collections.Generic.List<string> _associationKeys;

        // PORTED_RVA: 0x4b0fe5c
        public LocationResourceToKeyComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.ResourceComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationResourceToKeyObjectContainer)container;
            _associationKeys = _context.References.ContentViews[locationObject.Description.Id].ParamsNode.GetStringList("association_keys");
        }

        // PORTED_RVA: 0x4b0ffd0
        protected override void OnInit()
        {
            _resource = _context.LocationModel.Resources.Get<global::Assets.Core.Models.Resources.IResource>(ComponentDescription.GetResourceId());
            _resource.AmountChanged += OnChange;
            _container.InitLocationResourceToKey(GetPoolId((int)_resource.GetAmount()));
        }

        // PORTED_RVA: 0x4b10338
        private void OnChange(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            _container.UpdateLocationResourceToKey(GetPoolId((int)oldValue), GetPoolId((int)newValue));
        }

        // PORTED_RVA: 0x4b10288
        private string GetPoolId(int val)
        {
            string key = _associationKeys[val];
            if (!string.IsNullOrEmpty(key))
            {
                key = _context.References.DragBoxObjectViews[key].PoolId;
            }
            return key;
        }

        // PORTED_RVA: 0x4b10440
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
