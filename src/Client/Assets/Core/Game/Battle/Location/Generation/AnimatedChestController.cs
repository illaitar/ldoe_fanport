// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.AnimatedChestController
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class AnimatedChestController : global::Assets.Core.Game.Battle.Location.Generation.LocationChestController
    {
        private global::Assets.Core.Game.Battle.Location.Generation.EventChestContainer _controller;

        // PORTED_RVA: 0x4ac9584
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Manager.IViewContext viewContext)
        {
            _controller = (global::Assets.Core.Game.Battle.Location.Generation.EventChestContainer)Container;
            base.Init(container, locationObject, context, viewContext);
        }

        // PORTED_RVA: 0x4ac9b80
        public override void UpdateViewStateByLockCount(bool isInstant)
        {
            _controller.Animator.SetTrigger("Opened");
        }

        // PORTED_RVA: 0x4ac9bdc
        public AnimatedChestController()
        {
        }
    }
}
