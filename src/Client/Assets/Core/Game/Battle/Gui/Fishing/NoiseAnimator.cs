// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Fishing.NoiseAnimator
namespace Assets.Core.Game.Battle.Gui.Fishing
{
    public class NoiseAnimator : global::Assets.Core.Game.ControllerBase
    {
        public global::UnityEngine.RectTransform AnimatedTransform;
        public float Amplitude;
        private bool _attached;
        private global::UnityEngine.Vector3 _originPosition;
        private bool _animate;
        private global::UnityEngine.Vector2 _lastShift;

        // PORTED_RVA: 0x4ca4930
        public void Init()
        {
            Attach();
            _originPosition = AnimatedTransform.anchoredPosition;
        }

        // PORTED_RVA: 0x4ca504c
        public void Animate(bool animate)
        {
            _animate = animate;
        }

        // PORTED_RVA: 0x4ca5054
        private void OnLateUpdate()
        {
            if (_animate)
            {
                global::UnityEngine.Vector2 shift = new global::UnityEngine.Vector2(
                    global::UnityEngine.Random.value * Amplitude - Amplitude * 0.5f,
                    global::UnityEngine.Random.value * Amplitude - Amplitude * 0.5f);
                AnimatedTransform.anchoredPosition += shift - _lastShift;
                _lastShift = shift;
            }
        }

        // PORTED_RVA: 0x4ca4fc0
        private void Attach()
        {
            if (!_attached)
            {
                global::Assets.Core.Any.Tween.TweeAnimationManager.OnLateUpdate += OnLateUpdate;
                _attached = true;
            }
        }

        // PORTED_RVA: 0x4ca50f0
        private void Detach()
        {
            if (_attached)
            {
                global::Assets.Core.Any.Tween.TweeAnimationManager.OnLateUpdate -= OnLateUpdate;
                _attached = false;
            }
        }

        // PORTED_RVA: 0x4ca5178
        public override void Dispose()
        {
            Detach();
            AnimatedTransform.anchoredPosition = _originPosition;
        }

        // PORTED_RVA: 0x4ca51a0
        public NoiseAnimator()
        {
        }
    }
}
