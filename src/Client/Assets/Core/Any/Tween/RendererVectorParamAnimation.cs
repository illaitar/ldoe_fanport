// PORTED_CLASS: Assets.Core.Any.Tween.RendererVectorParamAnimation
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class RendererVectorParamAnimation : TweenAnimation, IInvertedTweenAnimation
    {
        public string ParamName;
        public Vector4 From;
        public Vector4 To;
        private Vector4 _from;
        private Vector4 _to;
        private MaterialPropertyBlock _propertyBlock;

        [Space]
        public Renderer AnimatedRenderer;

        // PORTED_RVA: 0x5336438
        public Vector4 CurrentValue { get; protected set; }

        // PORTED_RVA: 0x5336450
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _propertyBlock = new MaterialPropertyBlock();
            _from = From;
            _to = To;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x53364d8
        public void PlayInvert(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = To;
            _to = From;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x53364e4
        protected override void OnProcessImmediately()
        {
            CurrentValue = _to;
            SetValue(CurrentValue);
        }

        // PORTED_RVA: 0x5336530
        protected override void OnProcessUpdate()
        {
            CurrentValue = _from + (_to - _from) * EvaluateCurrentProgress();
            SetValue(CurrentValue);
        }

        // PORTED_RVA: 0x53364f0
        private void SetValue(Vector4 value)
        {
            if (_propertyBlock == null)
            {
                return;
            }
            _propertyBlock.SetVector(ParamName, value);
            AnimatedRenderer.SetPropertyBlock(_propertyBlock);
        }

        // PORTED_RVA: 0x533657c
        protected override void PinPongReset()
        {
            Vector4 temp = _from;
            _from = _to;
            _to = temp;
        }

        // PORTED_RVA: 0x5336590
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

        // PORTED_RVA: 0x5336600
        public RendererVectorParamAnimation()
        {
        }
    }
}
