// PORTED_CLASS: Assets.Core.Game.Dialogs.AnimatedDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public abstract class AnimatedDialogController : DialogController
    {
        private enum AnimationState
        {
            NotActive = 0,
            Active = 1,
        }

        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private StateElementBase _animationState;
        [Space]
        [SerializeField]
        private Animation _dialogAnimation;
        [SerializeField]
        private string _appearAnimation = "Dialog_Appear";
        [SerializeField]
        private string _hideAnimation = "Dialog_Hide";

        private Coroutine _animationRoutine;

        // PORTED_RVA: 0x4d21294
        public bool IsAnimationComplete => _animationRoutine == null;

        // PORTED_RVA: 0x4d212a4
        protected GameObject Root => _root;

        // PORTED_RVA: 0x4d212ac
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4d212b0
        protected override void OnShow()
        {
            StopAnimationRoutine();
            _animationRoutine = StartCoroutine(ShowAnimation());
        }

        // PORTED_RVA: 0x4d21398
        protected virtual void OnShown()
        {
        }

        // PORTED_RVA: 0x4d2139c
        protected override void OnHide()
        {
            StopAnimationRoutine();
            _animationRoutine = StartCoroutine(HideAnimation());
        }

        // PORTED_RVA: 0x4d21440
        protected virtual void OnHidden()
        {
        }

        // PORTED_RVA: 0x4d213d4
        private IEnumerator HideAnimation()
        {
            _dialogAnimation.PlayFromStart(_hideAnimation);
            ActivateAnimationState();
            yield return new WaitForSeconds(_dialogAnimation.GetAnimationDuration());
            DeactivateAnimationState();
            _root.SetSafeActive(false);
            OnHidden();
            _animationRoutine = null;
        }

        // PORTED_RVA: 0x4d2132c
        private IEnumerator ShowAnimation()
        {
            _root.SetSafeActive(true);
            _dialogAnimation.PlayFromStart(_appearAnimation);
            ActivateAnimationState();
            yield return new WaitForSeconds(_dialogAnimation.GetAnimationDuration());
            DeactivateAnimationState();
            OnShown();
            _animationRoutine = null;
        }

        // PORTED_RVA: 0x4d21494
        private void ActivateAnimationState()
        {
            if (_animationState != null)
            {
                _animationState.State = (int)AnimationState.Active;
            }
        }

        // PORTED_RVA: 0x4d214b0
        private void DeactivateAnimationState()
        {
            if (_animationState != null)
            {
                _animationState.State = (int)AnimationState.NotActive;
            }
        }

        // PORTED_RVA: 0x4d212e8
        private void StopAnimationRoutine()
        {
            if (_animationRoutine != null)
            {
                StopCoroutine(_animationRoutine);
                _animationRoutine = null;
            }
        }

        // PORTED_RVA: 0x4d214cc
        protected override void OnDispose()
        {
            StopAnimationRoutine();
        }

        // PORTED_RVA: 0x4d214d0
        protected AnimatedDialogController()
        {
        }
    }
}
