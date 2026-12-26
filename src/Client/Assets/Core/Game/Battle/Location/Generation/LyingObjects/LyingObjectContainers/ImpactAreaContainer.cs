// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ImpactAreaContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class ImpactAreaContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ICharacterTriggerContainer
    {
        // PORTED_RVA: 0x4aeee6c
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ImpactAreaTriggerObserver EnterExitTriggerObserver { get; private set; }

        // PORTED_RVA: 0x4aeee7c
        public ImpactAreaContainer()
        {
        }
    }
}
