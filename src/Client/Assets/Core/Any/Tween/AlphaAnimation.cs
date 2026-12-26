// PORTED_CLASS: Assets.Core.Any.Tween.AlphaAnimation
using System.Collections.Generic;
using Assets.Core.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Any.Tween
{
    public class AlphaAnimation : TweenAnimation, IInvertedTweenAnimation
    {
        public float From;
        public float To;
        private float _from;
        private float _to;

        [Space]
        public bool TweenGroup;
        public CanvasGroup CanvasGroup;

        [Space]
        public List<Graphic> ImageList;

        // PORTED_RVA: 0x5334ad8
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = From;
            _to = To;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5334bf4
        public void PlayInvert(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = To;
            _to = From;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5334c04
        public void ResetProgress()
        {
            _counter = 0f;
        }

        // PORTED_RVA: 0x5334c0c
        protected override void OnProcessImmediately()
        {
            SetAlpha(_to);
        }

        // PORTED_RVA: 0x5334c1c
        protected override void OnProcessUpdate()
        {
            SetAlpha(_from + (_to - _from) * Curve.Evaluate(_counter / Duration));
        }

        // PORTED_RVA: 0x5334c74
        protected virtual void SetAlpha(float currentAlpha)
        {
            if (TweenGroup)
            {
                CanvasGroup.alpha = currentAlpha;
                return;
            }
            foreach (Graphic graphic in ImageList)
            {
                graphic.SetAlpha(currentAlpha);
            }
        }

        // PORTED_RVA: 0x5334ddc
        protected override void PinPongReset()
        {
            float temp = _from;
            _from = _to;
            _to = temp;
        }

        // PORTED_RVA: 0x5334dec
        protected override void Reset()
        {
            _from = From;
            _to = To;
            SetAlpha(_from);
        }

        // PORTED_RVA: 0x5334e08
        public AlphaAnimation()
        {
        }
    }
}
