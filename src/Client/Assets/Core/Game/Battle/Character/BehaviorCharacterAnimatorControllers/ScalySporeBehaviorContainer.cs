// PORTED_CLASS: Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers.ScalySporeBehaviorContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers
{
    public class ScalySporeBehaviorContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers.ICharacterBehaviorEvent
    {
        public global::UnityEngine.Animator Animator;
        public global::Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers.BoneComponent[] Bones;
        public global::Assets.Core.Any.SfxInstanceController[] BloodSFX;
        private global::Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers.BehaviorCharacterAnimatorEvent _behaviorEvent;

        // PORTED_RVA: 0x4be44a8
        private void Awake()
        {
            _behaviorEvent = Animator.GetBehaviour<global::Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers.BehaviorCharacterAnimatorEvent>();
            _behaviorEvent.BehaviorEvent = this;
        }

        // PORTED_RVA: 0x4be4520
        public void DoEvent()
        {
            CutBodyPart();
        }

        // PORTED_RVA: 0x4be4524
        private void CutBodyPart()
        {
            for (int i = 0; i < Bones.Length; i++)
            {
                Bones[i].DetachBodyPart();
            }

            for (int i = 0; i < BloodSFX.Length; i++)
            {
                BloodSFX[i].Play();
            }
        }

        // PORTED_RVA: 0x4be45d8
        private void OnDestroy()
        {
            for (int i = 0; i < Bones.Length; i++)
            {
                Destroy(Bones[i]);
            }
        }

        // PORTED_RVA: 0x4be4680
        public ScalySporeBehaviorContainer()
        {
        }
    }
}
