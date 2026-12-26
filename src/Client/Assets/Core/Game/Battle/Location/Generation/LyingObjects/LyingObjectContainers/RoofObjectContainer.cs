// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.RoofObjectContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class RoofObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public float Delay;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> RoofObjects;

        // PORTED_RVA: 0x4aefe08
        public void InitTrigger(bool state)
        {
            RoofObjectsChange(!state);
        }

        // PORTED_RVA: 0x4aeff48
        public void UpdateTrigger(bool state)
        {
            StopAllCoroutines();
            if (Delay <= 0f)
            {
                RoofObjectsChange(!state);
                return;
            }
            StartCoroutine(DelayedRoofObjectsChange(!state));
        }

        // PORTED_RVA: 0x4aeffa4
        private global::System.Collections.IEnumerator DelayedRoofObjectsChange(bool state)
        {
            yield return new global::UnityEngine.WaitForSeconds(Delay);
            RoofObjectsChange(state);
        }

        // PORTED_RVA: 0x4aefe14
        private void RoofObjectsChange(bool state)
        {
            foreach (global::UnityEngine.GameObject roofObject in RoofObjects)
            {
                roofObject.SetSafeActive(state);
            }
        }

        // PORTED_RVA: 0x4af004c
        private void OnDestroy()
        {
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x4af0054
        public RoofObjectContainer()
        {
        }
    }
}
