// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo.LobbyElevatorLootContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo
{
    public class LobbyElevatorLootContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject HiddenObject;

        // PORTED_RVA: 0x4b03f1c
        public void InitTrigger(bool state)
        {
            HiddenObject.SetSafeActive(state);
        }

        // PORTED_RVA: 0x4b03f28
        public void UpdateTrigger(bool state)
        {
            HiddenObject.SetSafeActive(state);
        }

        // PORTED_RVA: 0x4b03f34
        public LobbyElevatorLootContainer()
        {
        }
    }
}
