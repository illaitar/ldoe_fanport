// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ExpandingActsItemContainer
using System;
using System.Collections;
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public abstract class ExpandingActsItemContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private RectTransform _rect;
        [SerializeField]
        private Button _changeStateButton;
        [SerializeField]
        private StateGroup _changeStateButtonState;
        [SerializeField]
        private Localize _changeStateButtonText;
        [Header("Animator")]
        [SerializeField]
        private Animator _animator;
        [SerializeField]
        private string _immediateOpenTrigger;
        [SerializeField]
        private string _immediateCloseTrigger;
        [SerializeField]
        private string _immediateLockTrigger;
        [SerializeField]
        private string _openTrigger;
        [SerializeField]
        private AnimationClip _openClip;
        [SerializeField]
        private string _closeTrigger;
        private Coroutine _expandingItemWaiter;

        // PORTED_RVA: 0x52ddf74
        public Button CloseOpenButton => _changeStateButton;

        // PORTED_RVA: 0x52ddf7c
        public RectTransform Rect => _rect;

        // PORTED_RVA: 0x52ddf84
        public Animator Animator => _animator;

        // PORTED_RVA: 0x52ddf8c
        public string ImmediateOpenTrigger => _immediateOpenTrigger;

        // PORTED_RVA: 0x52ddf94
        public string ImmediateCloseTrigger => _immediateCloseTrigger;

        // PORTED_RVA: 0x52ddf9c
        public string ImmediateLockTrigger => _immediateLockTrigger;

        // PORTED_RVA: 0x52ddfa4
        public string ExpandTrigger => _openTrigger;

        // PORTED_RVA: 0x52ddfac
        public float ExpandAnimationTime => _openClip == null ? 0f : _openClip.length;

        // PORTED_RVA: 0x52de034
        public string CloseTrigger => _closeTrigger;

        // PORTED_RVA: 0x52d8db4
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x52de03c
        public void UpdateChangeStateButton(int state, string term = "")
        {
            _changeStateButtonState.State = state;
            if (!string.IsNullOrEmpty(term))
            {
                _changeStateButtonText.SetTerm(term);
            }
        }

        // PORTED_RVA: 0x52de09c
        public void StartAnimation(Action onExpanded)
        {
            StopAnimation();
            _expandingItemWaiter = StartCoroutine(ExpandItem(onExpanded));
        }

        // PORTED_RVA: 0x52de128
        private IEnumerator ExpandItem(Action onExpanded)
        {
            _animator.SetTrigger(_openTrigger);
            yield return new WaitForSeconds(ExpandAnimationTime);
            onExpanded?.Invoke();
        }

        // PORTED_RVA: 0x52de0e4
        public void StopAnimation()
        {
            if (_expandingItemWaiter != null)
            {
                StopCoroutine(_expandingItemWaiter);
                _expandingItemWaiter = null;
            }
        }

        // PORTED_RVA: 0x52d5940
        protected ExpandingActsItemContainer()
        {
        }
    }
}
