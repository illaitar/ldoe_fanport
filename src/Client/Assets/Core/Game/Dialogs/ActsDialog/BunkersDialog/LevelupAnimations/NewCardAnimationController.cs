// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.LevelupAnimations.NewCardAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.LevelupAnimations
{
    public class NewCardAnimationController : ControllerBase
    {
        [SerializeField]
        private NewCardAnimationContainer _container;
        private int _animationCount;
        private bool _isShown;
        private Vector3 _defaultPosition;
        private Vector3 _defaultScale;
        private float _defaultRotate;

        // PORTED_RVA: 0x52edb20
        public void Init()
        {
            if (!InitedController)
            {
                CallInited();
            }
        }

        // PORTED_RVA: 0x52fbffc
        protected override void OnAwake()
        {
            base.OnAwake();
            _defaultPosition = _container.Transform.localPosition;
            _defaultScale = _container.Transform.localScale;
            _defaultRotate = _container.Transform.localRotation.eulerAngles.z;
        }

        // PORTED_RVA: 0x52f1434
        public IEnumerator Appear(int rare)
        {
            if (_isShown || _animationCount > 0)
            {
                yield break;
            }

            _isShown = true;
            _container.Root.SetSafeActive(true);
            _container.Transform.localPosition = _defaultPosition;
            _container.Transform.localRotation = Quaternion.Euler(0f, 0f, _defaultRotate);
            _container.Transform.localScale = _defaultScale;
            _container.RareState.State = rare;
            _animationCount = 1;
            _container.SetCanvasAlpha(0f);
            _container.AppearAnimation.AddOnFinish(_ => _animationCount--);
            _container.AppearAnimation.Play();
            while (_animationCount > 0)
            {
                yield return null;
            }
        }

        // PORTED_RVA: 0x52ef688
        public float CalcDuration(float targetX)
        {
            return Mathf.Abs(targetX - _defaultPosition.x) / _container.MoveSpeed;
        }

        // PORTED_RVA: 0x52f210c
        public IEnumerator MoveTo(float x, float targetRotation)
        {
            if (!_isShown || _animationCount > 0)
            {
                yield break;
            }

            _animationCount = 3;
            float duration = CalcDuration(x);
            _container.MoveAnimation.From = _defaultPosition;
            _container.MoveAnimation.To = new Vector3(x, _defaultPosition.y, 0f);
            _container.MoveAnimation.Duration = duration;
            _container.MoveAnimation.AddOnFinish(_ => _animationCount--);
            _container.MoveAnimation.Play();

            _container.RotateAnimation.Angles = targetRotation - _defaultRotate;
            _container.RotateAnimation.Axis = Vector3.forward;
            _container.RotateAnimation.Duration = duration;
            _container.RotateAnimation.AddOnFinish(_ => _animationCount--);
            _container.RotateAnimation.Play();

            _container.ScaleAnimation.From = _defaultScale;
            _container.ScaleAnimation.Duration = duration;
            _container.ScaleAnimation.AddOnFinish(_ => _animationCount--);
            _container.ScaleAnimation.Play();

            while (_animationCount > 0)
            {
                yield return null;
            }
        }

        // PORTED_RVA: 0x52f2324
        public IEnumerator AnimationHide()
        {
            if (!_isShown || _animationCount > 0)
            {
                yield break;
            }

            _isShown = false;
            _animationCount = 1;
            _container.AppearAnimation.AddOnFinish(_ => _animationCount--);
            _container.AppearAnimation.PlayInvert();
            while (_animationCount > 0)
            {
                yield return null;
            }

            _container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x52edb34
        public void Hide()
        {
            if (_container.Root.activeSelf)
            {
                _container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x52fc100
        public override void Dispose()
        {
            if (InitedController)
            {
                CallDisposed();
            }
        }

        // PORTED_RVA: 0x52fc114
        public NewCardAnimationController()
        {
        }
    }
}
