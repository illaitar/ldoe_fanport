// PORTED_CLASS: Assets.Core.Any.Tween.SpriteFeelAnimation
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Any.Tween
{
    public class SpriteFeelAnimation : TweenAnimation, IInvertedTweenAnimation
    {
        public float From;
        public float To;
        private float _from;
        private float _to;

        [Space]
        public Image Progress;

        // PORTED_RVA: 0x53373f0
        [ContextMenu("Play")]
        public override void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = Mathf.Clamp01(From);
            _to = Mathf.Clamp01(To);
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5337410
        public void PlayInvert(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            _from = Mathf.Clamp01(To);
            _to = Mathf.Clamp01(From);
            base.Play(immediately, hostGameObject);
        }

        // PORTED_RVA: 0x5337434
        protected override void OnProcessImmediately()
        {
            Progress.fillAmount = _to;
        }

        // PORTED_RVA: 0x5337454
        protected override void OnProcessUpdate()
        {
            Progress.fillAmount = _from + (_to - _from) * EvaluateCurrentProgress();
        }

        // PORTED_RVA: 0x5337494
        protected override void PinPongReset()
        {
            float temp = _from;
            _from = _to;
            _to = temp;
        }

        // PORTED_RVA: 0x53374a4
        protected override void Reset()
        {
            _from = Mathf.Clamp01(From);
            _to = Mathf.Clamp01(To);
            Progress.fillAmount = _from;
        }

        // PORTED_RVA: 0x53374dc
        public SpriteFeelAnimation()
        {
        }
    }
}
