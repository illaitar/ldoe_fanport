// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.PerkLockedLocationChestContainer
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class PerkLockedLocationChestContainer : global::Assets.Core.Game.Battle.Location.Generation.LocationChestContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationSbyteDataItemObjectContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Location.Generation.LockerObjectContainer Locker;

        // PORTED_RVA: 0x4ad6b54
        public void InitLocationSbyteDataItem(sbyte value)
        {
            Locker.InitType(value);
        }

        // PORTED_RVA: 0x4ad6b6c
        public void UpdateLocationSbyteDataItem(sbyte oldValue, sbyte newValue)
        {
        }

        // PORTED_RVA: 0x4ad6b70
        public void InitState(bool state)
        {
            Locker.InitState(state);
        }

        // PORTED_RVA: 0x4ad6b88
        public void UpdateState(global::Assets.Core.Manager.IViewContext viewContext, bool state)
        {
            Locker.UpdateState(viewContext, state);
        }

        // PORTED_RVA: 0x4ad6ba0
        public PerkLockedLocationChestContainer()
        {
        }
    }
}
