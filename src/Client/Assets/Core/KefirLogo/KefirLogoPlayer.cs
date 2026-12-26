// PORTED_CLASS: Assets.Core.KefirLogo.KefirLogoPlayer
using System;
using System.Threading;
using System.Threading.Tasks;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.KefirLogo
{
    public sealed class KefirLogoPlayer : MonoBehaviour
    {
        private enum AnimationState
        {
            Idle = 0,
            Playing = 1,
            Finished = 2,
        }

        [SerializeField]
        private Animator _animator;
        private AnimationState? _currentState;

        // PORTED_RVA: 0x5b4dbc0
        private void Awake()
        {
            SetAnimationState(AnimationState.Idle);
        }

        // PORTED_RVA: 0x5b4dc84
        public async IAwaiter<Unit> PlayOnceAsync(CancellationToken cancellationToken = default)
        {
            if (_currentState == AnimationState.Idle)
            {
                SetAnimationState(AnimationState.Playing);
                cancellationToken.Register(OnKefirLogoAnimationFinished);
                while (_currentState == AnimationState.Playing)
                {
                    await Task.Yield();
                    if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
                    {
                        SetAnimationState(AnimationState.Finished);
                    }
                }
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x5b4dd6c
        private void OnKefirLogoAnimationFinished()
        {
            SetAnimationState(AnimationState.Finished);
        }

        // PORTED_RVA: 0x5b4dbc8
        private void SetAnimationState(AnimationState state)
        {
            switch (state)
            {
                case AnimationState.Idle:
                    _animator.enabled = false;
                    break;
                case AnimationState.Playing:
                    _animator.enabled = true;
                    break;
                case AnimationState.Finished:
                    _animator.enabled = false;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            _currentState = state;
        }

        // PORTED_RVA: 0x5b4dd74
        public KefirLogoPlayer()
        {
        }
    }
}
