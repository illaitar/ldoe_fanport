// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.PerkLockedDoorContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class PerkLockedDoorContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SimpleDoorContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationSbyteDataItemObjectContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Location.Generation.LockerObjectContainer Locker;

        // PORTED_RVA: 0x4aef7dc
        public void InitLocationSbyteDataItem(sbyte value)
        {
            Locker.InitType(value);
        }

        // PORTED_RVA: 0x4aef7f8
        public void UpdateLocationSbyteDataItem(sbyte oldValue, sbyte newValue)
        {
        }

        // PORTED_RVA: 0x4aef7fc
        public override void InitTrigger(bool state)
        {
            SetOpened(state);
            if (state)
            {
                OpenAnimation(true);
            }
            else
            {
                CloseAnimation(true);
            }
            Locker.InitState(state);
        }

        // PORTED_RVA: 0x4aef8b4
        public override void UpdateTrigger(bool state)
        {
            base.UpdateTrigger(state);
            Locker.UpdateState(ViewContext, state);
        }

        // PORTED_RVA: 0x4aefabc
        public PerkLockedDoorContainer()
        {
        }
    }
}
