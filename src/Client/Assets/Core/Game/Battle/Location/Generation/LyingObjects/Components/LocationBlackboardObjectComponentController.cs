// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationBlackboardObjectComponentController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class LocationBlackboardObjectComponentController : LocationObjectModelComponentController<LocationBlackboardObjectComponentDescription>
    {
        private LocationObjectModel _displaced;

        // PORTED_RVA: 0x4b0e738
        public LocationBlackboardObjectComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, LocationBlackboardObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b0e7b0
        protected override void OnInit()
        {
            if (string.IsNullOrEmpty(_locationObject.LocationBlackboardKey))
            {
                return;
            }
            LocationObjectModel current = _context.LocationModel.Blackboard.GetValue<LocationObjectModel>(_locationObject.LocationBlackboardKey);
            if (current != null && current != _locationObject)
            {
                _displaced = current;
            }
            _context.LocationModel.Blackboard.SetValue(_locationObject.LocationBlackboardKey, _locationObject);
        }

        // PORTED_RVA: 0x4b0e898
        protected override void OnDispose()
        {
            LocationObjectModel displaced = _displaced;
            _displaced = null;
            if (_context == null || string.IsNullOrEmpty(_locationObject.LocationBlackboardKey))
            {
                return;
            }
            LocationObjectModel current = _context.LocationModel.Blackboard.GetValue<LocationObjectModel>(_locationObject.LocationBlackboardKey);
            if (current != _locationObject)
            {
                return;
            }
            if (displaced != null && _context.LocationModel.LocationObjects.Contains(displaced))
            {
                _context.LocationModel.Blackboard.SetValue(_locationObject.LocationBlackboardKey, displaced);
            }
            else
            {
                _context.LocationModel.Blackboard.Remove(_locationObject.LocationBlackboardKey);
            }
        }
    }
}
