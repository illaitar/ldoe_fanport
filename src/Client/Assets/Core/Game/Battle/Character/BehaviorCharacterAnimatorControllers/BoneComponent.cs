// PORTED_CLASS: Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers.BoneComponent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers
{
    public class BoneComponent : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform ParentTransform;
        public global::UnityEngine.Rigidbody ConnectedBody;
        public global::UnityEngine.Joint SelfJoint;

        // PORTED_RVA: 0x4be3488
        public void DetachBodyPart()
        {
            gameObject.SetActive(true);
            if (SelfJoint)
            {
                SelfJoint.connectedBody = ConnectedBody;
            }

            transform.parent = ParentTransform;
            if (ParentTransform == null)
            {
                GetComponent<global::UnityEngine.Rigidbody>().AddForce(global::UnityEngine.Vector3.right * 250f, global::UnityEngine.ForceMode.Force);
            }
        }

        // PORTED_RVA: 0x4be35f0
        public BoneComponent()
        {
        }
    }
}
