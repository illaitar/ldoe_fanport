// PORTED_CLASS: Assets.Core.Any.Tween.CounterAnimation
using TMPro;
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class CounterAnimation : TweenAnimation, IInvertedTweenAnimation
    {
        public float From;
        public float To;

        [Header("string.Format(StringFormat, _to)")]
        public string StringFormat;

        [Header("if StringFormat == null, _to.ToString(Format)")]
        public string Format;

        [Space]
        public CustomText PlusLabel;
        public CustomText Label;

        private float _from;
        private float _to;

        // PORTED_RVA: 0x5335768
        public float CurrentValue { get; protected set; }

        // PORTED_RVA: 0x5335778
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = From;
            _to = To;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5335784
        public void PlayInvert(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = To;
            _to = From;
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5335794
        public void SetCounterState(bool isEnabled)
        {
            PlusLabel.enabled = isEnabled;
            Label.enabled = isEnabled;
        }

        // PORTED_RVA: 0x53357d8
        private void SetCurrentToText()
        {
            Label.text = string.IsNullOrEmpty(StringFormat)
                ? CurrentValue.ToString(Format)
                : string.Format(StringFormat, CurrentValue);
        }

        // PORTED_RVA: 0x533586c
        protected override void OnProcessImmediately()
        {
            CurrentValue = _to;
            SetCurrentToText();
        }

        // PORTED_RVA: 0x5335878
        protected override void OnProcessUpdate()
        {
            CurrentValue = _from + (_to - _from) * EvaluateCurrentProgress();
            SetCurrentToText();
        }

        // PORTED_RVA: 0x53358b0
        protected override void PinPongReset()
        {
            float temp = _from;
            _from = _to;
            _to = temp;
        }

        // PORTED_RVA: 0x53358c0
        protected override void Reset()
        {
            _counter = 0f;
            _from = From;
            _to = To;
            CurrentValue = Duration > 0f
                ? _from + (_to - _from) * EvaluateCurrentProgress()
                : _from;
            SetCurrentToText();
        }

        // PORTED_RVA: 0x5335910
        public CounterAnimation()
        {
        }
    }
}
