// PORTED_CLASS: Assets.Core.Any.Tween.ScrollAnimation
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Any.Tween
{
    public class ScrollAnimation : TweenAnimation, IInvertedTweenAnimation
    {
        public float From;
        public float To;
        private float _from;
        private float _to;

        [Space]
        public ScrollRect ScrollRect;

        // PORTED_RVA: 0x5336ffc
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = Mathf.Clamp01(From);
            _to = Mathf.Clamp01(To);
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x533701c
        public void PlayInvert(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = Mathf.Clamp01(To);
            _to = Mathf.Clamp01(From);
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5337040
        protected override void OnProcessImmediately()
        {
            ScrollRect.horizontalNormalizedPosition = _to;
        }

        // PORTED_RVA: 0x5337060
        protected override void OnProcessUpdate()
        {
            ScrollRect.horizontalNormalizedPosition = _from + (_to - _from) * EvaluateCurrentProgress();
        }

        // PORTED_RVA: 0x53370a0
        protected override void PinPongReset()
        {
            float temp = _from;
            _from = _to;
            _to = temp;
        }

        // PORTED_RVA: 0x53370b0
        protected override void Reset()
        {
            _from = Mathf.Clamp01(From);
            _to = Mathf.Clamp01(To);
            ScrollRect.horizontalNormalizedPosition = _from;
        }

        // PORTED_RVA: 0x53370e8
        public ScrollAnimation()
        {
        }
    }
}
