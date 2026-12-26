// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.PlayerTriggerComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class PlayerTriggerComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.ITriggerComponentDescription>
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer _container;
        private string _triggerComponentId;

        // PORTED_RVA: 0x4b17c1c
        public PlayerTriggerComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.ITriggerComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer)container;
        }

        // PORTED_RVA: 0x4b17cfc
        protected override void OnInit()
        {
            _triggerComponentId = ComponentDescription.GetTriggerId(_context.LocationModel, _locationObject);
            _context.Player.BoolFlags[_triggerComponentId].Changed += OnBoolFlagChanged;
            _container.InitTrigger(ComponentDescription.CheckTrigger(_context.LocationModel, _locationObject));
        }

        // PORTED_RVA: 0x4b17f64
        private void OnBoolFlagChanged()
        {
            _container.UpdateTrigger(ComponentDescription.CheckTrigger(_context.LocationModel, _locationObject));
        }

        // PORTED_RVA: 0x4b180a8
        protected override void OnDispose()
        {
            if (_context != null)
            {
                _context.Player.BoolFlags[_triggerComponentId].Changed -= OnBoolFlagChanged;
            }
        }
    }
}
