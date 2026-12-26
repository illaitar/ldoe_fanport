// PORTED_CLASS: Assets.Core.Any.AnimatorSetTrigger
using UnityEngine;

namespace Assets.Core.Any
{
    public class AnimatorSetTrigger : MonoBehaviour
    {
        [SerializeField]
        private Animator _animator;
        [SerializeField]
        private string _triggerName;

        // PORTED_RVA: 0x5316720
        private void Awake()
        {
            _animator.SetTrigger(_triggerName);
        }

        // PORTED_RVA: 0x5316740
        public AnimatorSetTrigger()
        {
        }
    }
}
