// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravoRadiationIndication
using System;
using System.Collections;
using Assets.Core.Manager.Audio;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class BunkerBravoRadiationIndication : LyingObjectContainer, ILocationLimitedResourceComponentContainer, IResourceComponentController
    {
        public Vector2 AngleFromTo;
        public Transform IndicationArrow;
        public float Duration;
        public float TremblingValue;
        public string WeakRadiationSound;
        public string StrongRadiationSound;
        public float WeakToStrongRadiationLevelPoint;

        [Space]
        public Gradient MonitorLightGradient;
        public AnimationCurve MonitorLightPower;
        public MeshRenderer MonitorLightMesh;
        public ParticleSystem ParticleSys;

        private MaterialPropertyBlock _monitorLightPropertyBlock;
        private float _targetRotation;
        private float _currentRotation;
        private float _radiationLevel;
        private Coroutine _valueCoroutine;
        private Coroutine _tremblingCoroutine;
        private YieldInstruction _waiter;
        private ISoundUnit _sound;
        private int _currentLevelSound;
        private bool _enableRadiation;

        // PORTED_RVA: 0x4aeb410
        private void UpdateRadiationLevel(double amount, double max)
        {
            _radiationLevel = (float)(amount / max);
            UpdateStatus();
        }

        // PORTED_RVA: 0x4aeb480
        private void UpdateLightColor()
        {
            float level = _enableRadiation ? _radiationLevel : 0f;
            Color color = MonitorLightGradient.Evaluate(level);
            color.a = MonitorLightPower.Evaluate((level + 1f) * Time.time);
            _monitorLightPropertyBlock.SetColor("_TintColor", color);
            MonitorLightMesh.SetPropertyBlock(_monitorLightPropertyBlock);
        }

        // PORTED_RVA: 0x4aeb564
        private void UpdateSound()
        {
            if (!_enableRadiation)
            {
                StopSound();
                _currentLevelSound = -1;
            }
            else if (_currentLevelSound != GetCurrentLevelSound(_radiationLevel))
            {
                StopSound();
                PlaySound();
            }
        }

        // PORTED_RVA: 0x4aeb674
        private int GetCurrentLevelSound(float radiationLevel)
        {
            return radiationLevel > WeakToStrongRadiationLevelPoint ? 1 : 0;
        }

        // PORTED_RVA: 0x4aeb684
        private void PlaySound()
        {
            _currentLevelSound = GetCurrentLevelSound(_radiationLevel);
            _sound = ViewContext.SoundManager.PlaySound(GetSound(_currentLevelSound), RootTransform);
        }

        // PORTED_RVA: 0x4aeb7f8
        private string GetSound(int currentLevelSound)
        {
            return currentLevelSound < 1 ? WeakRadiationSound : StrongRadiationSound;
        }

        // PORTED_RVA: 0x4aeb5bc
        private void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
                _sound = null;
            }
        }

        // PORTED_RVA: 0x4aeb810
        public void InitLocationLimitedResource(double value, double max)
        {
            _monitorLightPropertyBlock = new MaterialPropertyBlock();
            MonitorLightPower.postWrapMode = WrapMode.Loop;
            UpdateLightColor();
            UpdateRadiationLevel(value, max);
        }

        // PORTED_RVA: 0x4aeb8b8
        public void UpdateLocationLimitedResource(double oldValue, double newValue, double max)
        {
            UpdateRadiationLevel(newValue, max);
        }

        // PORTED_RVA: 0x4aeb8c8
        private void StartValueAnimate()
        {
            if (!_enableRadiation)
            {
                StopTrembling();
            }

            if (_valueCoroutine != null)
            {
                return;
            }

            StopTrembling();
            _valueCoroutine = StartCoroutine(UpdRadLvlRoutine());
        }

        // PORTED_RVA: 0x4aeb978
        private IEnumerator UpdRadLvlRoutine()
        {
            while (Math.Abs(_currentRotation - _targetRotation) > 0.5f)
            {
                _currentRotation = Mathf.Lerp(_currentRotation, _targetRotation, Duration);
                IndicationArrow.localRotation = Quaternion.Euler(0f, 0f, _currentRotation);
                yield return _waiter;
            }

            IndicationArrow.localRotation = Quaternion.Euler(0f, 0f, _targetRotation);
            _valueCoroutine = null;
            StartTrembling();
        }

        // PORTED_RVA: 0x4aeb934
        private void StopTrembling()
        {
            if (_tremblingCoroutine != null)
            {
                StopCoroutine(_tremblingCoroutine);
                _tremblingCoroutine = null;
            }
        }

        // PORTED_RVA: 0x4aeba0c
        private void StartTrembling()
        {
            if (_tremblingCoroutine == null)
            {
                _tremblingCoroutine = StartCoroutine(TremblingAnimation());
            }
        }

        // PORTED_RVA: 0x4aeba5c
        private IEnumerator TremblingAnimation()
        {
            while (true)
            {
                float offset = Random.Range(-TremblingValue, TremblingValue);
                IndicationArrow.localRotation = Quaternion.Euler(0f, 0f, _currentRotation + offset);
                if (offset > TremblingValue * 0.8)
                {
                    ParticleSys.Play();
                }

                UpdateLightColor();
                yield return _waiter;
            }
        }

        // PORTED_RVA: 0x4aeb420
        private void UpdateStatus()
        {
            float t = _enableRadiation ? _radiationLevel : 0f;
            _targetRotation = Mathf.Lerp(AngleFromTo.x, AngleFromTo.y, t);
            UpdateLightColor();
            StartValueAnimate();
            UpdateSound();
        }

        // PORTED_RVA: 0x4aebaf0
        public void InitResource(string resourceId, double value)
        {
            _enableRadiation = value == 0.0;
            UpdateStatus();
        }

        // PORTED_RVA: 0x4aebb00
        public void UpdateResource(string resourceId, double oldValue, double newValue)
        {
            _enableRadiation = newValue == 0.0;
            UpdateStatus();
        }

        // PORTED_RVA: 0x4aebb10
        public BunkerBravoRadiationIndication()
        {
            Duration = 0.3f;
            TremblingValue = 1f;
            WeakRadiationSound = "sounds_wasteland_geiger_counter_weak";
            StrongRadiationSound = "sounds_wasteland_geiger_counter";
            WeakToStrongRadiationLevelPoint = 0.5f;
            MonitorLightPower = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
            _waiter = new WaitForSeconds(0.1f);
            _currentLevelSound = -1;
        }
    }
}
