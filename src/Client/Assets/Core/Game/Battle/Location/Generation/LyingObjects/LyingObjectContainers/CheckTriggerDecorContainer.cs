// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.CheckTriggerDecorContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class CheckTriggerDecorContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        public global::UnityEngine.GameObject VisibleObject;
        public global::UnityEngine.GameObject InvisibleObject;

        // PORTED_RVA: 0x4aecd20
        public virtual void InitTrigger(bool state)
        {
            ResetVisibility(state);
        }

        // PORTED_RVA: 0x4aecdf0
        public virtual void UpdateTrigger(bool state)
        {
            ResetVisibility(state);
        }

        // PORTED_RVA: 0x4aecd24
        private void ResetVisibility(bool state)
        {
            if (VisibleObject != null)
            {
                VisibleObject.SetSafeActive(!state);
            }
            if (InvisibleObject != null)
            {
                InvisibleObject.SetSafeActive(state);
            }
        }

        // PORTED_RVA: 0x4aecdf4
        public CheckTriggerDecorContainer()
        {
        }
    }
}
