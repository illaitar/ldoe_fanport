// PORTED_CLASS: Assets.Core.Game.Battle.Gui.ImpactVignetteController
namespace Assets.Core.Game.Battle.Gui
{
    public class ImpactVignetteController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.CanvasGroup _vignetteCanvasGroup;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.Tween.AlphaAnimation _vignetteCanvasAlphaAnimation;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private string[] _impactIds;
        [global::UnityEngine.SerializeField]
        private float _fadeInSpeed = 10f;
        [global::UnityEngine.SerializeField]
        private float _fadeOutSpeed = 1f;
        [global::UnityEngine.SerializeField]
        private float _maxImpactAmount = 5f;
        [global::UnityEngine.SerializeField]
        private float _impactTimeout = 1f;
        [global::UnityEngine.SerializeField]
        private float _impactSampleRate = 0.25f;
        [global::UnityEngine.SerializeField]
        private float[] _thresholds = new float[] { 0.2f, 0.35f, 0.5f, 0.65f, 0.8f };
        private global::Assets.Core.Models.Characters.CharacterModel _character;
        private global::System.Collections.Generic.HashSet<string> _trackedImpacts;
        private float _currentAlpha;
        private float _tickAmount;
        private float _accumulatedImpact;
        private float _timeSinceLastApply;
        private float _sampleTimer;
        private float _currentAnimTarget;

        // PORTED_RVA: 0x4c80cb4
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _character = manager.Player.Character;
            _trackedImpacts = new global::System.Collections.Generic.HashSet<string>(_impactIds);
            _accumulatedImpact = 0f;
            _timeSinceLastApply = _impactTimeout;
            _currentAlpha = 0f;
            _tickAmount = 0f;
            _sampleTimer = 0f;
            _currentAnimTarget = 0f;
            _vignetteCanvasGroup.alpha = 0f;
            SetVignetteEnabled(false);
            _character.ImpactApplied += OnImpactApplied;
        }

        // PORTED_RVA: 0x4c80e58
        private void OnImpactApplied(string impactId, float amount)
        {
            if (_trackedImpacts.Contains(impactId))
            {
                _timeSinceLastApply = 0f;
                _tickAmount += amount;
                SetVignetteEnabled(true);
                if (_tickAmount > _accumulatedImpact)
                {
                    _sampleTimer = _impactSampleRate;
                }
            }
        }

        // PORTED_RVA: 0x4c80f08
        private void Update()
        {
            if (!InitedController)
            {
                return;
            }
            _timeSinceLastApply += global::UnityEngine.Time.deltaTime;
            _sampleTimer += global::UnityEngine.Time.deltaTime;
            if (_sampleTimer >= _impactSampleRate)
            {
                _sampleTimer = 0f;
                if (_tickAmount > 0f)
                {
                    _accumulatedImpact = _tickAmount;
                    _tickAmount = 0f;
                }
                else if (_timeSinceLastApply >= _impactTimeout)
                {
                    _accumulatedImpact = 0f;
                }
            }
            float targetAlpha = global::UnityEngine.Mathf.Clamp01(_accumulatedImpact / _maxImpactAmount);
            bool isAlphaIncreasing = targetAlpha >= _currentAlpha;
            float speed = targetAlpha > _currentAlpha ? _fadeInSpeed : _fadeOutSpeed;
            _currentAlpha = global::UnityEngine.Mathf.MoveTowards(_currentAlpha, targetAlpha, speed * global::UnityEngine.Time.deltaTime);
            UpdateVignetteAlpha(isAlphaIncreasing);
            if (_currentAlpha <= 0f && _accumulatedImpact <= 0f)
            {
                SetVignetteEnabled(false);
            }
        }

        // PORTED_RVA: 0x4c8105c
        private void UpdateVignetteAlpha(bool isAlphaIncreasing)
        {
            if (isAlphaIncreasing)
            {
                AnimateToThreshold();
            }
            else
            {
                FadeOutDirect();
            }
        }

        // PORTED_RVA: 0x4c81068
        private void AnimateToThreshold()
        {
            float thresholdTarget = GetThresholdTarget(_currentAlpha);
            if (!global::UnityEngine.Mathf.Approximately(thresholdTarget, _currentAnimTarget))
            {
                if (_vignetteCanvasAlphaAnimation.IsPlaying)
                {
                    _vignetteCanvasAlphaAnimation.Stop();
                }
                _currentAnimTarget = thresholdTarget;
                _vignetteCanvasAlphaAnimation.From = _vignetteCanvasGroup.alpha;
                _vignetteCanvasAlphaAnimation.To = thresholdTarget;
                _vignetteCanvasAlphaAnimation.Play();
            }
        }

        // PORTED_RVA: 0x4c81170
        private void FadeOutDirect()
        {
            if (_vignetteCanvasAlphaAnimation.IsPlaying)
            {
                _vignetteCanvasAlphaAnimation.Stop();
            }
            _currentAnimTarget = 0f;
            _vignetteCanvasGroup.alpha = _currentAlpha;
        }

        // PORTED_RVA: 0x4c811b0
        private float GetThresholdTarget(float alpha)
        {
            for (int i = 0; i < _thresholds.Length; i++)
            {
                if (alpha < _thresholds[i])
                {
                    return _thresholds[i];
                }
            }
            return _thresholds[_thresholds.Length - 1];
        }

        // PORTED_RVA: 0x4c80e28
        private void SetVignetteEnabled(bool state)
        {
            enabled = state;
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, state);
        }

        // PORTED_RVA: 0x4c81220
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _character.ImpactApplied -= OnImpactApplied;
            _vignetteCanvasAlphaAnimation.Stop();
            SetVignetteEnabled(false);
        }

        // PORTED_RVA: 0x4c81304
        public ImpactVignetteController()
        {
        }
    }
}
