// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.FakeTriggerComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class FakeTriggerComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.FakeTriggerComponentDescription>
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer _container;

        // PORTED_RVA: 0x4b0b9c8
        public FakeTriggerComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.FakeTriggerComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer)container;
        }

        // PORTED_RVA: 0x4b0baa8
        protected override void OnInit()
        {
            ComponentDescription.SetTrigger(_context.LocationModel, _locationObject, false);
            ComponentDescription.TriggerChanged += OnTriggerChanged;
            _container.InitTrigger(ComponentDescription.CheckTrigger(_context.LocationModel, _locationObject));
        }

        // PORTED_RVA: 0x4b0bbf8
        private void OnTriggerChanged(bool value)
        {
            _container.UpdateTrigger(value);
        }

        // PORTED_RVA: 0x4b0bca4
        protected override void OnDispose()
        {
            ComponentDescription.TriggerChanged -= OnTriggerChanged;
        }
    }
}
