// PORTED_CLASS: Assets.Core.Game.Battle.Target.TargetCheckerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class TargetCheckerContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject GameObject;
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.CapsuleCollider Collider;
        public global::UnityEngine.Collider ColliderUse;
        public global::UnityEngine.Rigidbody Rigidbody;

        // PORTED_RVA: 0x4a74bb8
        public TargetCheckerContainer()
        {
        }
    }
}
