// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.CharacterCutsceneContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers
{
    public class CharacterCutsceneContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Character.CharacterContainer _characterContainer;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Character.CharacterAnimatorController _characterAnimatorController;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.AnimationCurve _rotationCurveZ;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.AnimationCurve _rotationCurveY;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.AnimationCurve _rotationCurveX;

        // PORTED_RVA: 0x4bdbff4
        public void FixBoneRotation(float myTime, global::UnityEngine.Transform myBone)
        {
            float z = _rotationCurveZ.Evaluate(myTime);
            float y = _rotationCurveY.Evaluate(myTime);
            float x = _rotationCurveX.Evaluate(myTime);
            myBone.Rotate(myBone.up, z);
            myBone.Rotate(myBone.right, x);
            myBone.Rotate(myBone.forward, y);
            _characterAnimatorController.AnimatorSetBoneLocalRotation(global::UnityEngine.HumanBodyBones.Chest, myBone.localRotation);
        }

        // PORTED_RVA: 0x4bdc0e4
        public void ResetAnimatorAndDestroy()
        {
            SwitchAnimatorController();
            Destroy(this);
        }

        // PORTED_RVA: 0x4bdc144
        private void SwitchAnimatorController()
        {
            _characterAnimatorController.SwitchAnimatorController(_characterContainer.CommonAnimatorController);
        }

        // PORTED_RVA: 0x4bdc16c
        public CharacterCutsceneContainer()
        {
        }
    }
}
