// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.TriggerObjectComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class TriggerObjectComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.ITriggerComponentDescription>
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer _container;
        private string _triggerComponentId;

        // PORTED_RVA: 0x4b1fcdc
        public TriggerObjectComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.ITriggerComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer)container;
        }

        // PORTED_RVA: 0x4b1fdbc
        protected override void OnInit()
        {
            _triggerComponentId = ComponentDescription.GetTriggerId(_context.LocationModel, _locationObject);
            _context.LocationModel.TriggerChanged += OnLocationTriggerChanged;
            _container.InitTrigger(ComponentDescription.CheckTrigger(_context.LocationModel, _locationObject));
        }

        // PORTED_RVA: 0x4b1fff0
        private void OnLocationTriggerChanged(string triggerId, bool value)
        {
            if (triggerId == _triggerComponentId)
            {
                _container.UpdateTrigger(value);
            }
        }

        // PORTED_RVA: 0x4b200cc
        protected override void OnDispose()
        {
            if (_context != null)
            {
                _context.LocationModel.TriggerChanged -= OnLocationTriggerChanged;
            }
        }
    }
}
