// PORTED_CLASS: Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers.CutsceneBehavior
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers
{
    public class CutsceneBehavior : global::UnityEngine.StateMachineBehaviour
    {
        private global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.CharacterCutsceneContainer _myContainer;
        private float _timeShift;
        private float _timeScale;
        private global::UnityEngine.Transform _myBone;

        // PORTED_RVA: 0x4be42f0
        public override void OnStateEnter(global::UnityEngine.Animator animator, global::UnityEngine.AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (!animator.TryGetComponent(out _myContainer))
            {
                Destroy(this);
            }

            _timeShift = animator.GetInteger("ClipTimeScale") / 10f;
            _timeScale = animator.GetInteger("ClipTimeShift") / 10f;
            _myBone = animator.GetBoneTransform(global::UnityEngine.HumanBodyBones.Chest);
        }

        // PORTED_RVA: 0x4be4410
        public override void OnStateIK(global::UnityEngine.Animator animator, global::UnityEngine.AnimatorStateInfo stateInfo, int layerIndex)
        {
            _myContainer.FixBoneRotation((stateInfo.length + stateInfo.normalizedTime * stateInfo.length) * (_timeScale + _timeShift), _myBone);
        }

        // PORTED_RVA: 0x4be4488
        public override void OnStateExit(global::UnityEngine.Animator animator, global::UnityEngine.AnimatorStateInfo stateInfo, int layerIndex)
        {
            _myContainer.ResetAnimatorAndDestroy();
        }

        // PORTED_RVA: 0x4be44a0
        public CutsceneBehavior()
        {
        }
    }
}
