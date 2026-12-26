// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ScaleComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ScaleComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.Vector3ObjectComponentDescription>
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IScaleObjectContainer _container;
        private string _triggerComponentId;

        // PORTED_RVA: 0x4b1cdb4
        public ScaleComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.Vector3ObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IScaleObjectContainer)container;
        }

        // PORTED_RVA: 0x4b1ce94
        protected override void OnInit()
        {
            _container.SetScale(ComponentDescription.GetVector3());
        }

        // PORTED_RVA: 0x4b1cf60
        protected override void OnDispose()
        {
        }
    }
}
