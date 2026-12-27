// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdayDialogCardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Shop.RewardInfo;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class BirthdayDialogCardContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x5299de0
        private static readonly int FlipAnimation = Animator.StringToHash("FlipCard");
        private static readonly int ClaimAnimation = Animator.StringToHash("OpenCard");
        private static readonly int EndClaimAnimation = Animator.StringToHash("EndClaim");
        private static readonly int BackFlipAnimation = Animator.StringToHash("BackFlip");
        private static readonly int RerollKey = Animator.StringToHash("Reroll");
        private static readonly int OpenLastCardKey = Animator.StringToHash("OpenLastCard");
        private static readonly int ClaimedKey = Animator.StringToHash("Claimed");
        private static readonly int DefaultKey = Animator.StringToHash("Default");
        private static readonly int InShuffleKey = Animator.StringToHash("InShuffle");

        [Space]
        [SerializeField]
        private RewardCell _rewardCell;
        [SerializeField]
        private LineAnimation _toCenterAnimation;
        [SerializeField]
        private LineAnimation _fromCenterAnimation;
        [SerializeField]
        private Animator _animator;
        [SerializeField]
        private Button _cardButton;
        [SerializeField]
        private AnimatedRewardCell _glowReward;
        [SerializeField]
        private float _stayOnCenterDelay = 0.2f;
        [Space]
        [SerializeField]
        private AnimationClip _flipAnimationClip;
        [SerializeField]
        private AnimationClip _claimAnimationClip;
        [SerializeField]
        private AnimationClip _lastItemClaimAnimationClip;
        [SerializeField]
        private AnimationClip _endClaimAnimationClip;
        private readonly WaitForSeconds _backFlipWaitTime = new WaitForSeconds(0.1f);

        public RewardCell RewardCell
        {
            // PORTED_RVA: 0x5299944
            get => _rewardCell;
        }

        public Button CardButton
        {
            // PORTED_RVA: 0x529994c
            get => _cardButton;
        }

        public AnimatedRewardCell GlowReward
        {
            // PORTED_RVA: 0x5299954
            get => _glowReward;
        }

        // PORTED_RVA: 0x5299178
        public void SetClaimedState(bool isClaimed)
        {
            _animator.SetTrigger(isClaimed ? ClaimedKey : DefaultKey);
        }

        // PORTED_RVA: 0x5298950
        public void ClaimLastCardAnimation(Action animationEndedCallback)
        {
            StartCoroutine(ClaimLastAnimationRoutine(animationEndedCallback));
        }

        // PORTED_RVA: 0x5298db8
        public void StartShuffleAnimation(Action animationEndedCallback)
        {
            StopAllCoroutines();
            StartCoroutine(ShuffleAnimationRoutine(animationEndedCallback));
        }

        // PORTED_RVA: 0x5298880
        public void StartClaimAnimation(Action animationEndedCallback)
        {
            StartCoroutine(ClaimAnimationRoutine(animationEndedCallback));
        }

        // PORTED_RVA: 0x5298674
        public void StartBackFlipAnimation(Action animationEndedCallback)
        {
            StartCoroutine(BackFlipAnimationRoutine(animationEndedCallback));
        }

        // PORTED_RVA: 0x5299af4
        private IEnumerator BackFlipAnimationRoutine(Action animationEndedCallback)
        {
            _cardButton.enabled = false;
            yield return _backFlipWaitTime;
            _animator.SetTrigger(BackFlipAnimation);
            yield return new WaitForSeconds(_flipAnimationClip.length + 0.1f);
            _animator.SetBool(InShuffleKey, false);
            _animator.SetTrigger(DefaultKey);
            animationEndedCallback?.Invoke();
            _cardButton.enabled = true;
        }

        // PORTED_RVA: 0x529995c
        private IEnumerator ClaimLastAnimationRoutine(Action animationEndedCallback)
        {
            _cardButton.enabled = false;
            _animator.SetTrigger(OpenLastCardKey);
            yield return new WaitForSeconds(_lastItemClaimAnimationClip.length + _glowReward.GlowAnimationTime);
            _animator.SetTrigger(EndClaimAnimation);
            yield return new WaitForSeconds(_endClaimAnimationClip.length);
            _animator.SetBool(InShuffleKey, false);
            yield return new WaitForSeconds(0.1f);
            _animator.SetTrigger(ClaimedKey);
            animationEndedCallback?.Invoke();
            _cardButton.enabled = true;
        }

        // PORTED_RVA: 0x5299a6c
        private IEnumerator ClaimAnimationRoutine(Action animationEndedCallback)
        {
            _cardButton.enabled = false;
            _animator.SetTrigger(ClaimAnimation);
            yield return new WaitForSeconds(_claimAnimationClip.length + _glowReward.GlowAnimationTime);
            _animator.SetTrigger(EndClaimAnimation);
            yield return new WaitForSeconds(_endClaimAnimationClip.length);
            _animator.SetBool(InShuffleKey, false);
            yield return new WaitForSeconds(0.1f);
            animationEndedCallback?.Invoke();
            _cardButton.enabled = true;
        }

        // PORTED_RVA: 0x52999e4
        private IEnumerator ShuffleAnimationRoutine(Action firstStageEndedCallback)
        {
            _animator.ResetTrigger(EndClaimAnimation);
            _animator.ResetTrigger(ClaimAnimation);
            _animator.ResetTrigger(ClaimedKey);
            _animator.SetBool(InShuffleKey, true);
            _cardButton.enabled = false;
            _animator.SetTrigger(FlipAnimation);
            yield return new WaitForSeconds(_flipAnimationClip.length);
            if (_toCenterAnimation != null)
            {
                _toCenterAnimation.Play();
                yield return new WaitForSeconds(_toCenterAnimation.Duration + _stayOnCenterDelay);
                _fromCenterAnimation.Play();
                yield return new WaitForSeconds(_fromCenterAnimation.Duration);
            }
            firstStageEndedCallback?.Invoke();
            yield return new WaitForSeconds(0.1f);
            _cardButton.enabled = true;
        }

        // PORTED_RVA: 0x52982e8
        public void ResetItemAnimation(Action animationEndedCallback, Action rerollAnimationHalfPlayer)
        {
            StopAllCoroutines();
            if (_animator.GetBool(InShuffleKey))
            {
                if (_fromCenterAnimation != null)
                {
                    _fromCenterAnimation.PlayInvert(true);
                }
                _animator.ResetTrigger(BackFlipAnimation);
                _animator.ResetTrigger(FlipAnimation);
                _animator.ResetTrigger(EndClaimAnimation);
                _animator.ResetTrigger(ClaimAnimation);
                _animator.ResetTrigger(ClaimedKey);
                _animator.SetBool(InShuffleKey, false);
                SetClaimedState(false);
                rerollAnimationHalfPlayer?.Invoke();
                animationEndedCallback?.Invoke();
            }
            else
            {
                StartCoroutine(RerollAnimation(animationEndedCallback, rerollAnimationHalfPlayer));
            }
        }

        // PORTED_RVA: 0x5299c1c
        private IEnumerator RerollAnimation(Action firstStageEndedCallback, Action rerollAnimationHalfPlayer)
        {
            _animator.SetTrigger(RerollKey);
            yield return new WaitForSeconds(_flipAnimationClip.length * 0.5f);
            rerollAnimationHalfPlayer?.Invoke();
            yield return new WaitForSeconds(_flipAnimationClip.length * 0.5f);
            SetClaimedState(false);
            yield return new WaitForSeconds(0.1f);
            firstStageEndedCallback?.Invoke();
        }

        // PORTED_RVA: 0x5298cf8
        public void StopClaimAnimation()
        {
            StopAllCoroutines();
            if (_animator.GetBool(InShuffleKey))
            {
                SetClaimedState(true);
            }
            _animator.SetBool(InShuffleKey, false);
        }

        // PORTED_RVA: 0x5299ce0
        private void OnDisable()
        {
            StopAllCoroutines();
            _animator.SetBool(InShuffleKey, false);
        }

        // PORTED_RVA: 0x5299d60
        public BirthdayDialogCardContainer()
        {
        }
    }
}
