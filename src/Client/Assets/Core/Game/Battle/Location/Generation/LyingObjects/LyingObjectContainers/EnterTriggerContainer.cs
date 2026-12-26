// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.EnterTriggerContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class EnterTriggerContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IScaleObjectContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.BoxCollider EnterCollider;

        // PORTED_RVA: 0x4aeea24
        public void SetScale(global::UnityEngine.Vector3 vector)
        {
            EnterCollider.size = vector;
        }

        // PORTED_RVA: 0x4aeea3c
        public EnterTriggerContainer()
        {
        }
    }
}
