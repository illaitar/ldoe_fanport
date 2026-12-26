// PORTED_CLASS: Assets.Core.Any.Tween.ColorAnimation
using System.Collections.Generic;
using Assets.Core.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Any.Tween
{
    public class ColorAnimation : TweenAnimation, IInvertedTweenAnimation
    {
        public Color From;
        public Color To;
        private Color _from;
        private Color _to;

        [Space]
        public List<Graphic> ImageList;

        // PORTED_RVA: 0x53353a8
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = From;
            _to = To;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x53353bc
        public void PlayInvert(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = To;
            _to = From;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x53353d0
        protected override void OnProcessImmediately()
        {
            SetColor(_to);
        }

        // PORTED_RVA: 0x53353e4
        protected override void OnProcessUpdate()
        {
            SetColor(_from + (_to - _from) * Curve.Evaluate(_counter / Duration));
        }

        // PORTED_RVA: 0x5335454
        protected virtual void SetColor(Color currentColor)
        {
            foreach (Graphic graphic in ImageList)
            {
                graphic.TrySetPreparedColor(currentColor);
            }
        }

        // PORTED_RVA: 0x53355a8
        protected override void PinPongReset()
        {
            Color temp = _from;
            _from = _to;
            _to = temp;
        }

        // PORTED_RVA: 0x53355c4
        protected override void Reset()
        {
            _from = From;
            _to = To;
            SetColor(_from);
        }

        // PORTED_RVA: 0x53355e8
        public ColorAnimation()
        {
        }
    }
}
