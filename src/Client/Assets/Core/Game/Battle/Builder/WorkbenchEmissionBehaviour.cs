// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WorkbenchEmissionBehaviour
using System;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public sealed class WorkbenchEmissionBehaviour : MonoBehaviour
    {
        [SerializeField]
        private Renderer[] _renderers;
        [SerializeField]
        [Range(0f, 1f)]
        private float _dayEmission;
        [SerializeField]
        [Range(0f, 1f)]
        private float _nightEmission;
        [SerializeField]
        private AnimationCurve _workEmissionCurve;
        [SerializeField]
        private AnimationCurve _idleEmissionCurve;
        private static readonly int TintColor;
        private static readonly int Emission;
        private IDayNightTimeManager _dayNightTimeManager;
        private MaterialPropertyBlock _propertyBlock;
        private bool _initialized;
        private bool _working;
        private bool _visible;
        private float _curveTime;

        // PORTED_RVA: 0x4c57090
        private AnimationCurve EmissionCurve => _working ? _workEmissionCurve : _idleEmissionCurve;

        // PORTED_RVA: 0x4c579dc
        static WorkbenchEmissionBehaviour()
        {
            TintColor = Shader.PropertyToID("_TintColor");
            Emission = Shader.PropertyToID("_EmitValue");
        }

        // PORTED_RVA: 0x4c5791c
        public WorkbenchEmissionBehaviour()
        {
            _renderers = Array.Empty<Renderer>();
            _visible = true;
            _nightEmission = 0.8f;
        }

        // PORTED_RVA: 0x4c570ac
        public void Init(IDayNightTimeManager dayNightTimeManager)
        {
            Unsubscribe();
            _dayNightTimeManager = dayNightTimeManager;
            if (_propertyBlock == null)
            {
                _propertyBlock = new MaterialPropertyBlock();
            }

            _curveTime = 0f;
            _initialized = true;
            _working = false;
            Subscribe();
            RefreshEmission();
        }

        // PORTED_RVA: 0x4c57424
        public void SetWorking(bool working)
        {
            if (_working == working)
            {
                return;
            }

            _working = working;
            ResetEmissionCurve();
            RefreshEmission();
        }

        // PORTED_RVA: 0x4c57250
        private void ResetEmissionCurve()
        {
            _curveTime = 0f;
        }

        // PORTED_RVA: 0x4c57444
        public void SetVisible(bool visible)
        {
            if (_visible == visible)
            {
                return;
            }

            _visible = visible;
            RefreshEmission();
        }

        // PORTED_RVA: 0x4c57460
        public void Dispose()
        {
            Unsubscribe();
            if (!_initialized)
            {
                return;
            }

            _initialized = false;
            _working = false;
            _dayNightTimeManager = null;
            ApplyEmission(0f);
        }

        // PORTED_RVA: 0x4c5761c
        private void OnEnable()
        {
            if (!_initialized)
            {
                return;
            }

            Subscribe();
            RefreshEmission();
        }

        // PORTED_RVA: 0x4c57640
        private void OnDisable()
        {
            Unsubscribe();
            if (_initialized)
            {
                ApplyEmission(0f);
            }
        }

        // PORTED_RVA: 0x4c5766c
        private void OnDestroy()
        {
            Dispose();
        }

        // PORTED_RVA: 0x4c57670
        private void Update()
        {
            if (!_initialized || !_visible)
            {
                return;
            }

            float duration = GetCurrentCurveDuration();
            _curveTime = Mathf.Repeat(_curveTime + Time.deltaTime, duration);
            RefreshEmission();
        }

        // PORTED_RVA: 0x4c57258
        private void Subscribe()
        {
            if (_dayNightTimeManager == null || !isActiveAndEnabled)
            {
                return;
            }

            _dayNightTimeManager.OnChangeState -= OnChangeState;
            _dayNightTimeManager.OnChangeState += OnChangeState;
        }

        // PORTED_RVA: 0x4c57150
        private void Unsubscribe()
        {
            if (_dayNightTimeManager != null)
            {
                _dayNightTimeManager.OnChangeState -= OnChangeState;
            }
        }

        // PORTED_RVA: 0x4c576ec
        private float GetCurrentCurveDuration()
        {
            var curve = EmissionCurve;
            return curve[curve.length - 1].time;
        }

        // PORTED_RVA: 0x4c57768
        private void OnChangeState()
        {
            RefreshEmission();
        }

        // PORTED_RVA: 0x4c57400
        private void RefreshEmission()
        {
            if (_initialized)
            {
                ApplyEmission(GetEmission());
            }
        }

        // PORTED_RVA: 0x4c5776c
        private float GetEmission()
        {
            if (!_visible || !isActiveAndEnabled)
            {
                return 0f;
            }

            float value = EmissionCurve.Evaluate(_curveTime);
            bool isNight = _dayNightTimeManager != null &&
                (_dayNightTimeManager.CurrentState == DayNightState.Night || _dayNightTimeManager.CurrentState == DayNightState.Evening);
            return value * (isNight ? _nightEmission : _dayEmission);
        }

        // PORTED_RVA: 0x4c574a0
        private void ApplyEmission(float emission)
        {
            float clamped = Mathf.Clamp01(emission);
            for (int i = 0; i < _renderers.Length; i++)
            {
                var renderer = _renderers[i];
                if (renderer == null)
                {
                    continue;
                }

                renderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetColor(TintColor, new Color(clamped, clamped, clamped, 1f));
                _propertyBlock.SetFloat(Emission, clamped);
                renderer.SetPropertyBlock(_propertyBlock);
            }
        }
    }
}
