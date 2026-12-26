// PORTED_CLASS: Assets.Core.Game.Field.AnimationViews.RandomAnimationStart
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace Assets.Core.Game.Field.AnimationViews
{
    public class RandomAnimationStart : MonoBehaviour
    {
        [SerializeField]
        private Animator _animator;

        // PORTED_RVA: 0x5316598
        private void Reset()
        {
            _animator = GetComponentInChildren<Animator>();
        }

        // PORTED_RVA: 0x53165f0
        private void OnEnable()
        {
            if (_animator == null)
            {
                return;
            }

            AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(0);
            _animator.Play(state.fullPathHash, 0, Random.Range(0f, 1f));
            _animator.speed = 1f;
        }

        // PORTED_RVA: 0x53166ec
        public RandomAnimationStart()
        {
        }
    }
}
