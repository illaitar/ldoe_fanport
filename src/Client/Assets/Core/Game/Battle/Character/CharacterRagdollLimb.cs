// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterRagdollLimb
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    [global::System.Serializable]
    public class CharacterRagdollLimb
    {
        public global::UnityEngine.CharacterJoint MainLimbJoint;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform CutLimbTransform;
        public global::UnityEngine.Rigidbody CutLimbRigidbody;
        public global::UnityEngine.Collider CutLimbCollider;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Any.SfxInstanceController> LimbBloodSfx = new global::System.Collections.Generic.List<global::Assets.Core.Any.SfxInstanceController>();
        private global::UnityEngine.Transform _characterTransform;
        private global::UnityEngine.Rigidbody _mainLimbConnectedBody;
        private global::UnityEngine.Transform _cutLimbParentTransform;
        private global::UnityEngine.Vector3 _cutLimbLocalPosition;
        private global::UnityEngine.Quaternion _cutLimbLocalRotation;
        private global::UnityEngine.Vector3 _cutLimbLocalScale;

        // PORTED_RVA: 0x4bbce24
        public void Init(global::UnityEngine.Transform cutLimbsContainer)
        {
            _characterTransform = cutLimbsContainer;
            _mainLimbConnectedBody = MainLimbJoint.connectedBody;
            _cutLimbParentTransform = CutLimbTransform.parent;
            _cutLimbLocalPosition = CutLimbTransform.localPosition;
            _cutLimbLocalRotation = CutLimbTransform.localRotation;
            _cutLimbLocalScale = CutLimbTransform.localScale;
            CutLimb(false);
            foreach (global::Assets.Core.Any.SfxInstanceController sfx in LimbBloodSfx)
            {
                sfx.Stop(0f);
            }
        }

        // PORTED_RVA: 0x4bbd010
        public void CutLimb(bool cut)
        {
            if (cut)
            {
                MainLimbJoint.connectedBody = CutLimbRigidbody;
                CutLimbTransform.parent = _characterTransform;
                foreach (global::Assets.Core.Any.SfxInstanceController sfx in LimbBloodSfx)
                {
                    sfx.Play(null);
                }
            }
            else
            {
                MainLimbJoint.connectedBody = _mainLimbConnectedBody;
                CutLimbTransform.parent = _cutLimbParentTransform;
                CutLimbTransform.localPosition = _cutLimbLocalPosition;
                CutLimbTransform.localRotation = _cutLimbLocalRotation;
                CutLimbTransform.localScale = _cutLimbLocalScale;
            }

            SetLimbPhysics(cut);
        }

        // PORTED_RVA: 0x4bbd208
        public void SetLimbPhysics(bool enablePhysics)
        {
            CutLimbRigidbody.isKinematic = !enablePhysics;
            CutLimbRigidbody.useGravity = enablePhysics;
            CutLimbCollider.enabled = enablePhysics;
        }

        // PORTED_RVA: 0x4bbd264
        public CharacterRagdollLimb()
        {
        }
    }
}
