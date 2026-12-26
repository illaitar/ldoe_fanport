// PORTED_CLASS: Assets.Core.Any.AnimatorStateMachineBehaviourEventAtTime
using System;
using UnityEngine;

namespace Assets.Core.Any
{
    public class AnimatorStateMachineBehaviourEventAtTime : StateMachineBehaviour
    {
        [SerializeField]
        private float _normalizedTime;
        private bool _called;

        // PORTED_RVA: 0x5316748
        public event Action<AnimatorStateInfo> StateEvent;

        // PORTED_RVA: 0x53168a8
        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            base.OnStateEnter(animator, stateInfo, layerIndex);
            _called = false;
        }

        // PORTED_RVA: 0x53168e0
        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            base.OnStateUpdate(animator, stateInfo, layerIndex);
            if (StateEvent != null && !_called && stateInfo.normalizedTime >= _normalizedTime)
            {
                StateEvent.Invoke(stateInfo);
                _called = true;
            }
        }

        // PORTED_RVA: 0x5316980
        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            base.OnStateExit(animator, stateInfo, layerIndex);
            _called = false;
        }

        // PORTED_RVA: 0x53169b8
        public AnimatorStateMachineBehaviourEventAtTime()
        {
        }
    }
}
