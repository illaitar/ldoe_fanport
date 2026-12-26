// PORTED_CLASS: Assets.Core.Game.Battle.Target.TargetContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Target
{
    public class TargetContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.GameObject GameObject;
        public global::UnityEngine.GameObject ManualGameObject;
        public global::UnityEngine.Animator Animator;
        public global::Assets.Core.Game.UI.State.StateElementBase State;

        // PORTED_RVA: 0x4a74bc0
        public void SetGameObjectsActiveState(bool state)
        {
            if (GameObject != null)
            {
                GameObject.SetSafeActive(state);
            }
            if (ManualGameObject != null)
            {
                ManualGameObject.SetSafeActive(state);
            }
        }

        // PORTED_RVA: 0x4a72f78
        public TargetContainer()
        {
        }
    }
}
