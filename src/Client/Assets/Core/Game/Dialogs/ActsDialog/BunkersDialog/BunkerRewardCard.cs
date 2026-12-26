// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.BunkerRewardCard
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog
{
    public class BunkerRewardCard : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private StateGroup _rareState;
        [SerializeField]
        private StateGraphicColor _glowRareState;
        [SerializeField]
        private CustomText _amount;
        [SerializeField]
        private Button _button;
        [SerializeField]
        private RewardCell _rewardCell;
        [SerializeField]
        private CustomText _addedAmount;
        [SerializeField]
        private StateCustomTextColor _addedAmountColor;
        [Header("Animator")]
        [SerializeField]
        private Animator _animator;
        [Space]
        [SerializeField]
        private string _appearTrigger;
        [SerializeField]
        private string _appearAnimationName;
        [Space]
        [SerializeField]
        private string _openTrigger;
        [SerializeField]
        private string _openAnimationName;
        [Space]
        [SerializeField]
        private string _cellHideTrigger;
        [SerializeField]
        private string _cellHideAnimationName;
        [Space]
        [SerializeField]
        private string _cardHideTrigger;
        [SerializeField]
        private string _cardHideAnimationName;
        [Space]
        [SerializeField]
        private string _newCardTrigger;
        [SerializeField]
        private string _newCardAnimationName;
        [Space]
        [SerializeField]
        private string _scaleTrigger;
        [SerializeField]
        private string _scaleAnimationName;
        [Space]
        [SerializeField]
        private List<CanvasGroup> _canvasGroups;
        [SerializeField]
        private CounterAnimation _counterAnimation;

        private GameManager _manager;
        private bool _isShow;
        private bool _countAnimationRun;

        // PORTED_RVA: 0x52eda70
        // PORTED_RVA: 0x52f0260
        public event Action<int> CardClicked;

        // PORTED_RVA: 0x52ed9c8
        public void Init(GameManager manager)
        {
            _manager = manager;
            _button.onClick.AddListener(OnCardClicked);
        }

        // PORTED_RVA: 0x52ef8e4
        public void Show(int rareState, int amount = 1)
        {
            _root.SetSafeActive(true);
            _isShow = true;
            _rareState.State = rareState;
            _glowRareState.State = rareState;
            _rareState.State = rareState;
            if (amount < 1)
            {
                _amount.enabled = false;
            }
            else
            {
                _amount.enabled = true;
                _amount.text = amount.ToString();
            }
        }

        // PORTED_RVA: 0x52f4be4
        public void SetReward(SingleRewardInfo rewardInfo)
        {
            _rewardCell.Hide();
            _rewardCell.Init(_manager, rewardInfo);
            _rewardCell.Draw();
        }

        // PORTED_RVA: 0x52f4c3c
        public IEnumerator PlayAppearAnimation()
        {
            yield return PlayAnimation(_appearTrigger, _appearAnimationName);
        }

        // PORTED_RVA: 0x52f4cd0
        public IEnumerator PlayOpenAnimation()
        {
            yield return PlayAnimation(_openTrigger, _openAnimationName);
        }

        // PORTED_RVA: 0x52f4d64
        public IEnumerator PlayHideRewardAnimation()
        {
            yield return PlayAnimation(_cellHideTrigger, _cellHideAnimationName);
        }

        // PORTED_RVA: 0x52f1930
        public IEnumerator PlayHideCardAnimation()
        {
            yield return PlayAnimation(_cardHideTrigger, _cardHideAnimationName);
        }

        // PORTED_RVA: 0x52f0708
        public IEnumerator PlayNewCardAnimation()
        {
            yield return PlayAnimation(_newCardTrigger, _newCardAnimationName);
        }

        // PORTED_RVA: 0x52f2390
        public IEnumerator PlayCountAppearAnimation(int oldAmount, int newAmount)
        {
            yield return PlayAnimation(_scaleTrigger, _scaleAnimationName);
            _addedAmount.enabled = true;
            _addedAmount.text = string.Format("+{0}", newAmount - oldAmount);
            _countAnimationRun = true;
            _counterAnimation.From = oldAmount < 1 ? 1f : oldAmount;
            _counterAnimation.To = newAmount;
            _counterAnimation.AddOnFinish(_ => _countAnimationRun = false);
            _counterAnimation.Play();
            while (_countAnimationRun)
            {
                yield return null;
            }
            _addedAmount.enabled = false;
        }

        // PORTED_RVA: 0x52f4e70
        private IEnumerator PlayAnimation(string trigger, string animationName = "")
        {
            if (!_isShow)
            {
                yield break;
            }

            _animator.SetTrigger(trigger);
            while (IsAnimationNotFinished(animationName))
            {
                yield return null;
            }
        }

        // PORTED_RVA: 0x52f4f34
        private bool IsAnimationNotFinished(string animationName)
        {
            AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
            if (currentAnimatorStateInfo.IsName(animationName) && !_animator.IsInTransition(0))
            {
                return currentAnimatorStateInfo.normalizedTime <= currentAnimatorStateInfo.length;
            }

            return true;
        }

        // PORTED_RVA: 0x52ef234
        public void Hide()
        {
            StopAllCoroutines();
            _root.SetSafeActive(false);
            _isShow = false;
        }

        // PORTED_RVA: 0x52f4ff4
        private void OnCardClicked()
        {
            CardClicked?.Invoke(_rareState.State);
        }

        // PORTED_RVA: 0x52f21e4
        public void SetCanvasAlpha(float alpha)
        {
            foreach (CanvasGroup canvasGroup in _canvasGroups)
            {
                canvasGroup.alpha = alpha;
            }
        }

        // PORTED_RVA: 0x52f0310
        public void Dispose()
        {
            _button.onClick.RemoveListener(OnCardClicked);
            _rewardCell.Hide();
            StopAllCoroutines();
            _isShow = false;
        }

        // PORTED_RVA: 0x52f5038
        public BunkerRewardCard()
        {
        }
    }
}
