// PORTED_CLASS: Assets.Core.Any.Tween.BaseNumberAnimation
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public abstract class BaseNumberAnimation : TweenAnimation, IInvertedTweenAnimation
    {
        public float From;
        public float To;
        private float _from;
        private float _to;

        // PORTED_RVA: 0x5335288
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = From;
            _to = To;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5335294
        public void PlayInvert(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = To;
            _to = From;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x53352a4
        protected override void OnProcessImmediately()
        {
            SetNumber(_to);
        }

        // PORTED_RVA: 0x53352b4
        protected override void OnProcessUpdate()
        {
            SetNumber(_from + (_to - _from) * EvaluateCurrentProgress());
        }

        // PORTED_RVA: 0x5335318
        protected override void PinPongReset()
        {
            float temp = _from;
            _from = _to;
            _to = temp;
        }

        // PORTED_RVA: 0x5335328
        protected override void Reset()
        {
            _from = From;
            _to = To;
            SetNumber(_from);
        }

        protected abstract void SetNumber(float value);

        // PORTED_RVA: 0x533533c
        protected BaseNumberAnimation()
        {
        }
    }
}
