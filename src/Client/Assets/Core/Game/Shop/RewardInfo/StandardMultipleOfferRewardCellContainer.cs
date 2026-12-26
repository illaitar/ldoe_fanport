// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.StandardMultipleOfferRewardCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using System.Collections;
using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public sealed class StandardMultipleOfferRewardCellContainer : RewardCellContainer
    {
        [SerializeField]
        private StateElementBase _sizeState;
        [SerializeField]
        private StateElementBase _hiddenRewardState;
        [SerializeField]
        private StateElementBase _hiddenRewardRarityState;
        [SerializeField]
        private Animation _hiddenRewardGlowAnimation;
        [SerializeField]
        private float _hiddenRewardGlowPeriod = 3f;
        [SerializeField]
        private GameObject _hiddenRewardReplaceIcon;
        private Coroutine _rewardWithChoiceGlowCoroutine;
        private YieldInstruction _glowDelayWaiter;

        // PORTED_RVA: 0x48d4e1c
        // PORTED_RVA: 0x48d4e24
        [field: SerializeField]
        public Button HiddenRewardButton { get; private set; }

        // PORTED_RVA: 0x48d4ca8
        public void SetRewardSizeState(StandardMultipleOfferRewardSize size)
        {
            if (_sizeState != null)
            {
                _sizeState.State = (int)size;
            }
        }

        // PORTED_RVA: 0x48d4b18
        public void SetRewardWithChoiceState(bool isRewardWithChoice, bool isSelected, int rarity)
        {
            bool showHidden = isRewardWithChoice && !isSelected;
            if (_hiddenRewardState != null)
            {
                _hiddenRewardState.State = showHidden ? 1 : 0;
            }

            if (_hiddenRewardRarityState != null)
            {
                _hiddenRewardRarityState.State = rarity;
            }

            if (_hiddenRewardReplaceIcon != null)
            {
                _hiddenRewardReplaceIcon.SetSafeActive(isRewardWithChoice && isSelected);
            }

            SetGlowActive(showHidden);
        }

        // PORTED_RVA: 0x48d4e2c
        private void SetGlowActive(bool isActive)
        {
            if (_hiddenRewardGlowAnimation == null)
            {
                return;
            }

            if (isActive)
            {
                if (_rewardWithChoiceGlowCoroutine == null)
                {
                    _rewardWithChoiceGlowCoroutine = StartCoroutine(GlowRoutine());
                }
            }
            else if (_rewardWithChoiceGlowCoroutine != null)
            {
                StopCoroutine(_rewardWithChoiceGlowCoroutine);
                _rewardWithChoiceGlowCoroutine = null;
            }
        }

        // PORTED_RVA: 0x48d4ef8
        private void StopGlow()
        {
            if (_rewardWithChoiceGlowCoroutine != null)
            {
                StopCoroutine(_rewardWithChoiceGlowCoroutine);
                _rewardWithChoiceGlowCoroutine = null;
            }
        }

        // PORTED_RVA: 0x48d4f3c
        private IEnumerator GlowRoutine()
        {
            _glowDelayWaiter = new WaitForSeconds(_hiddenRewardGlowPeriod);
            _hiddenRewardGlowAnimation.PlayFromStart();
            yield return _glowDelayWaiter;

            while (true)
            {
                _hiddenRewardGlowAnimation.Play();
                yield return _glowDelayWaiter;
            }
        }

        // PORTED_RVA: 0x48d4fd0
        private void OnDisable()
        {
            StopGlow();
        }

        // PORTED_RVA: 0x48d4fd4
        public StandardMultipleOfferRewardCellContainer()
        {
        }
    }
}
