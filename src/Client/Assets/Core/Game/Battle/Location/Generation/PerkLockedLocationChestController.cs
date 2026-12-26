// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.PerkLockedLocationChestController
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class PerkLockedLocationChestController : global::Assets.Core.Game.Battle.Location.Generation.LocationChestController
    {
        private global::Assets.Core.Game.Battle.Location.Generation.PerkLockedLocationChestContainer _perkLockedLocationChestContainer;

        // PORTED_RVA: 0x4ad6ba8
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Manager.IViewContext viewContext)
        {
            _perkLockedLocationChestContainer = (PerkLockedLocationChestContainer)Container;
            base.Init(container, locationObject, context, viewContext);
            _perkLockedLocationChestContainer.InitState(LootModel.UnlockModel.IsUnlocked);
        }

        // PORTED_RVA: 0x4ad6cbc
        public override void UpdateViewStateByLockCount(bool isInstant)
        {
            base.UpdateViewStateByLockCount(isInstant);
            if (!isInstant)
            {
                _perkLockedLocationChestContainer.UpdateState(_viewContext, true);
            }
        }

        // PORTED_RVA: 0x4ad6d08
        public PerkLockedLocationChestController()
        {
        }
    }
}
