// PORTED_CLASS: Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers.BehaviorCharacterAnimatorEvent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers
{
    public class BehaviorCharacterAnimatorEvent : global::UnityEngine.StateMachineBehaviour
    {
        public global::Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers.ICharacterBehaviorEvent BehaviorEvent;

        // PORTED_RVA: 0x4be33d8
        public override void OnStateEnter(global::UnityEngine.Animator animator, global::UnityEngine.AnimatorStateInfo stateInfo, int layerIndex)
        {
            BehaviorEvent?.DoEvent();
        }

        // PORTED_RVA: 0x4be3480
        public BehaviorCharacterAnimatorEvent()
        {
        }
    }
}
