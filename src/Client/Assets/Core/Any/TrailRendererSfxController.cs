// PORTED_CLASS: Assets.Core.Any.TrailRendererSfxController
using UnityEngine;

namespace Assets.Core.Any
{
    public sealed class TrailRendererSfxController : SfxController
    {
        public TrailRenderer[] Trails;
        [Header("Trail start")]
        [Min(0)]
        [Tooltip("Delay before trail emission and Fade In. Destruct Delay Time still counts from activation.")]
        public float TrailStartDelay;
        [Tooltip("Linearly fades alpha from zero to the TrailRenderer gradient. Zero shows the trail immediately.")]
        public float FadeInDuration;
        [Header("Fade after emission stops")]
        public float FadeOutDuration = 0.18f;
        public bool FadeAlpha = true;
        public bool ShrinkWidth;
        private bool _waitingForTrail;
        private float _trailStartsAt;
        private bool _emitting;
        private float _stopAt;
        private bool _fadingIn;
        private float _fadeInStartedAt;
        private float _fadeInDuration;
        private float _visibility = 1f;
        private bool _fadingOut;
        private float _fadeOutStartedAt;
        private float _fadeOutDuration;
        private bool _fadeAlpha;
        private bool _shrinkWidth;
        private float _fadeOutStartVisibility;
        private TrailAppearance[] _appearances;

        // PORTED_RVA: 0x532d694
        protected override void OnAwake()
        {
            if (Trails == null || Trails.Length == 0)
            {
                Trails = GetComponentsInChildren<TrailRenderer>(true);
            }

            foreach (TrailRenderer trail in Trails)
            {
                if (trail != null)
                {
                    trail.autodestruct = false;
                    trail.Clear();
                }
            }
        }

        // PORTED_RVA: 0x532d7ac
        protected override void StartParticles()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            CancelFade();
            CacheAppearance();
            foreach (TrailRenderer trail in Trails)
            {
                if (trail != null)
                {
                    trail.emitting = false;
                    trail.Clear();
                }
            }

            if (Particles != null)
            {
                base.StartParticles();
            }

            float now = Time.time;
            _emitting = false;
            float destructDelay = Mathf.Max(0f, DestructDelayTime);
            float startDelay = Mathf.Max(0f, TrailStartDelay);
            _stopAt = now + destructDelay;
            _trailStartsAt = now + startDelay;
            _waitingForTrail = TrailStartDelay > 0f;
            if (!_waitingForTrail)
            {
                StartTrail(now);
            }
        }

        // PORTED_RVA: 0x532db54
        private void StartTrail(float now)
        {
            _waitingForTrail = false;
            float fadeIn = Mathf.Max(0f, FadeInDuration);
            _fadeInStartedAt = now;
            _fadeInDuration = fadeIn;
            _fadingIn = fadeIn > 0f;
            _visibility = _fadingIn ? 0f : 1f;
            if (_fadingIn)
            {
                ApplyFade(0f, 1f, true, false);
            }

            foreach (TrailRenderer trail in Trails)
            {
                if (trail != null)
                {
                    trail.emitting = true;
                }
            }

            _emitting = true;
        }

        // PORTED_RVA: 0x532dd10
        public override void StopParticles()
        {
            bool wasEmitting = _emitting;
            StopEmission();
            if (wasEmitting && (FadeAlpha || ShrinkWidth))
            {
                _fadingIn = false;
                _fadeOutStartVisibility = _visibility;
                _fadeOutStartedAt = Time.time;
                _fadeAlpha = FadeAlpha;
                _shrinkWidth = ShrinkWidth;
                _fadingOut = true;
                _fadeOutDuration = Mathf.Max(0f, FadeOutDuration);
                if (_fadeOutDuration == 0f)
                {
                    FinishFade();
                }
            }
        }

        // PORTED_RVA: 0x532dd94
        private void StopEmission()
        {
            _waitingForTrail = false;
            _emitting = false;
            if (Trails != null)
            {
                foreach (TrailRenderer trail in Trails)
                {
                    if (trail != null)
                    {
                        trail.emitting = false;
                    }
                }
            }

            if (Particles != null)
            {
                base.StopParticles();
            }
        }

        // PORTED_RVA: 0x532df84
        private void Update()
        {
            if (!_waitingForTrail && !_emitting && !_fadingIn && !_fadingOut)
            {
                return;
            }

            float now = Time.time;
            if (_waitingForTrail)
            {
                if (now >= _stopAt)
                {
                    StopParticles();
                }
                else if (now >= _trailStartsAt)
                {
                    StartTrail(now);
                }
            }

            if (_fadingIn)
            {
                float t = Mathf.Clamp01((now - _fadeInStartedAt) / _fadeInDuration);
                _visibility = t;
                if (t >= 1f)
                {
                    _fadingIn = false;
                    RestoreAppearance();
                }
                else
                {
                    ApplyFade(_visibility, 1f, true, false);
                }
            }

            if (_emitting && now >= _stopAt)
            {
                StopParticles();
            }

            if (_fadingOut)
            {
                float t = Mathf.Clamp01((now - _fadeOutStartedAt) / _fadeOutDuration);
                if (t >= 1f)
                {
                    FinishFade();
                    return;
                }

                float factor = 1f - Mathf.SmoothStep(0f, 1f, t);
                float alphaMult = _fadeOutStartVisibility * (_fadeAlpha ? factor : 1f);
                ApplyFade(alphaMult, factor, _fadeAlpha || _fadeOutStartVisibility < 1f, _shrinkWidth);
            }
        }

        // PORTED_RVA: 0x532dc80
        private void ApplyFade(float alphaMultiplier, float widthMultiplier, bool alpha, bool width)
        {
            if (_appearances == null)
            {
                return;
            }

            foreach (TrailAppearance appearance in _appearances)
            {
                appearance?.Fade(alphaMultiplier, widthMultiplier, alpha, width);
            }
        }

        // PORTED_RVA: 0x532e18c
        private void OnDisable()
        {
            StopEmission();
            CancelFade();
            if (Trails != null)
            {
                foreach (TrailRenderer trail in Trails)
                {
                    if (trail != null)
                    {
                        trail.Clear();
                    }
                }
            }
        }

        // PORTED_RVA: 0x532d95c
        private void CacheAppearance()
        {
            if (_appearances == null || _appearances.Length != Trails.Length)
            {
                _appearances = new TrailAppearance[Trails.Length];
            }

            for (int i = 0; i < Trails.Length; i++)
            {
                TrailRenderer trail = Trails[i];
                if (trail == null)
                {
                    _appearances[i] = null;
                }
                else if (_appearances[i] == null || _appearances[i].Trail != trail)
                {
                    _appearances[i] = new TrailAppearance(trail);
                }
            }
        }

        // PORTED_RVA: 0x532d948
        private void CancelFade()
        {
            _fadingIn = false;
            _fadingOut = false;
            _visibility = 1f;
            RestoreAppearance();
        }

        // PORTED_RVA: 0x532e130
        private void RestoreAppearance()
        {
            if (_appearances == null)
            {
                return;
            }

            foreach (TrailAppearance appearance in _appearances)
            {
                appearance?.Restore();
            }
        }

        // PORTED_RVA: 0x532dea8
        private void FinishFade()
        {
            foreach (TrailRenderer trail in Trails)
            {
                if (trail != null)
                {
                    trail.Clear();
                }
            }

            CancelFade();
        }

        // PORTED_RVA: 0x532e26c
        private void Reset()
        {
            GameObject = gameObject;
            Transform = transform;
            Trails = GetComponentsInChildren<TrailRenderer>(true);
            DestructDelayTime = 0.2f;
        }

        // PORTED_RVA: 0x532e310
        public TrailRendererSfxController()
        {
        }
    }
}
