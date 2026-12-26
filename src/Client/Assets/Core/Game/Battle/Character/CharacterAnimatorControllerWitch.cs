// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterAnimatorControllerWitch
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterAnimatorControllerWitch : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform Transform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.SkinnedMeshRenderer SelfLeftHandRenderer;
        public global::UnityEngine.Transform SelfLeftHandStartJoint;
        public global::Assets.Core.Any.SfxInstanceController SelfLeftHandBloodSfx;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.SkinnedMeshRenderer SelfRightHandRenderer;
        public global::UnityEngine.Transform SelfRightHandStartJoint;
        public global::Assets.Core.Any.SfxInstanceController SelfRightHandBloodSfx;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject CutLeftHandObject;
        public global::UnityEngine.Transform CutLeftHandStartJoint;
        public global::Assets.Core.Any.SfxInstanceController CutLeftHandBloodSfx;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject CutRightHandObject;
        public global::UnityEngine.Transform CutRightHandStartJoint;
        public global::Assets.Core.Any.SfxInstanceController CutRightHandBloodSfx;

        // PORTED_RVA: 0x4ba2b58
        public void OnDestroy()
        {
            DestroyHands();
        }

        // PORTED_RVA: 0x4ba2c34
        public void CutHands(global::System.Collections.Generic.List<global::UnityEngine.Vector3> cutLeftHandForce, global::System.Collections.Generic.List<global::UnityEngine.Vector3> cutRightHandForce, global::UnityEngine.Vector3 modelRotation)
        {
            CutHand(SelfLeftHandRenderer, SelfLeftHandStartJoint, SelfLeftHandBloodSfx, CutLeftHandObject, CutLeftHandStartJoint, CutLeftHandBloodSfx, cutLeftHandForce, modelRotation);
            CutHand(SelfRightHandRenderer, SelfRightHandStartJoint, SelfRightHandBloodSfx, CutRightHandObject, CutRightHandStartJoint, CutRightHandBloodSfx, cutRightHandForce, modelRotation);
        }

        // PORTED_RVA: 0x4ba2cb8
        public void CutLeftHand(global::System.Collections.Generic.List<global::UnityEngine.Vector3> cutLeftHandForce, global::UnityEngine.Vector3 modelRotation)
        {
            CutHand(SelfLeftHandRenderer, SelfLeftHandStartJoint, SelfLeftHandBloodSfx, CutLeftHandObject, CutLeftHandStartJoint, CutLeftHandBloodSfx, cutLeftHandForce, modelRotation);
        }

        // PORTED_RVA: 0x4ba2ce8
        public void CutRightHand(global::System.Collections.Generic.List<global::UnityEngine.Vector3> cutRightHandForce, global::UnityEngine.Vector3 modelRotation)
        {
            CutHand(SelfRightHandRenderer, SelfRightHandStartJoint, SelfRightHandBloodSfx, CutRightHandObject, CutRightHandStartJoint, CutRightHandBloodSfx, cutRightHandForce, modelRotation);
        }

        // PORTED_RVA: 0x4ba2b5c
        public void DestroyHands()
        {
            if (CutLeftHandObject != null)
            {
                global::UnityEngine.Object.Destroy(CutLeftHandObject);
            }

            if (CutRightHandObject != null)
            {
                global::UnityEngine.Object.Destroy(CutRightHandObject);
            }
        }

        // PORTED_RVA: 0x4ba2d18
        private void CutHand(global::UnityEngine.SkinnedMeshRenderer selfHandRenderer, global::UnityEngine.Transform selfHandStartJoint, global::Assets.Core.Any.SfxInstanceController selfHandBloodSfx, global::UnityEngine.GameObject cutHandObject, global::UnityEngine.Transform cutHandStartJoint, global::Assets.Core.Any.SfxInstanceController cutHandBloodSfx, global::System.Collections.Generic.List<global::UnityEngine.Vector3> cutHandForce, global::UnityEngine.Vector3 modelRotation)
        {
            selfHandRenderer.gameObject.SetActive(false);
            selfHandBloodSfx.Play(null);
            cutHandObject.SetActive(true);
            cutHandObject.transform.SetParent(Transform.parent);
            SetJoint(cutHandStartJoint, selfHandStartJoint, cutHandForce, modelRotation, 0);
            cutHandBloodSfx.Play(null);
        }

        // PORTED_RVA: 0x4ba2e34
        private void SetJoint(global::UnityEngine.Transform from, global::UnityEngine.Transform to, global::System.Collections.Generic.List<global::UnityEngine.Vector3> force, global::UnityEngine.Vector3 modelRotation, int counter)
        {
            from.position = to.position;
            from.rotation = to.rotation;
            global::UnityEngine.Rigidbody rigidbody = from.GetComponent<global::UnityEngine.Rigidbody>();
            if (rigidbody != null)
            {
                rigidbody.linearVelocity = counter < force.Count
                    ? global::UnityEngine.Quaternion.Euler(modelRotation) * force[counter]
                    : global::UnityEngine.Vector3.zero;
                rigidbody.angularVelocity = global::UnityEngine.Vector3.zero;
            }

            foreach (global::UnityEngine.Transform child in from)
            {
                global::UnityEngine.Transform targetChild = to.Find(child.name);
                if (targetChild != null)
                {
                    SetJoint(child, targetChild, force, modelRotation, ++counter);
                }
            }
        }

        // PORTED_RVA: 0x4ba3350
        public CharacterAnimatorControllerWitch()
        {
        }
    }
}
