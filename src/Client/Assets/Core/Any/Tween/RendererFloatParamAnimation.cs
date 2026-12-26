// PORTED_CLASS: Assets.Core.Any.Tween.RendererFloatParamAnimation
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class RendererFloatParamAnimation : TweenAnimation, IInvertedTweenAnimation
    {
        public string ParamName;
        public float From;
        public float To;
        private float _from;
        private float _to;
        private MaterialPropertyBlock _propertyBlock;

        [Space]
        public Renderer AnimatedRenderer;

        // PORTED_RVA: 0x53362a8
        public float CurrentValue { get; protected set; }

        // PORTED_RVA: 0x53362b8
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _propertyBlock = new MaterialPropertyBlock();
            _from = From;
            _to = To;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5336340
        public void PlayInvert(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = To;
            _to = From;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5336350
        protected override void OnProcessImmediately()
        {
            CurrentValue = _to;
            SetValue(CurrentValue);
        }

        // PORTED_RVA: 0x5336398
        protected override void OnProcessUpdate()
        {
            CurrentValue = _from + (_to - _from) * EvaluateCurrentProgress();
            SetValue(CurrentValue);
        }

        // PORTED_RVA: 0x5336358
        private void SetValue(float value)
        {
            if (_propertyBlock == null)
            {
                return;
            }
            _propertyBlock.SetFloat(ParamName, value);
            AnimatedRenderer.SetPropertyBlock(_propertyBlock);
        }

        // PORTED_RVA: 0x53363d0
        protected override void PinPongReset()
        {
            float temp = _from;
            _from = _to;
            _to = temp;
        }

        // PORTED_RVA: 0x53363e0
        protected override void Reset()
        {
            _counter = 0f;
            _from = From;
            _to = To;
            CurrentValue = Duration > 0f
                ? _from + (_to - _from) * EvaluateCurrentProgress()
                : _from;
            SetValue(CurrentValue);
        }

        // PORTED_RVA: 0x5336434
        public RendererFloatParamAnimation()
        {
        }
    }
}
