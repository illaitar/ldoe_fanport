// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.GasStation.ServiceLightController
using System;
using System.Collections;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.GasStation
{
    public class ServiceLightController : MonoBehaviour
    {
        public enum ShaderPropertyes
        {
            Emition = 0,
            TintColor = 1,
        }

        public AnimationCurve _curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
        public MeshRenderer _lightMesh;
        public Light _lightEmitter;
        public ParticleSystem _partSystem;
        public int _delayTime;
        public bool _nightonly;
        public int _cycleDelay = 8;
        public ShaderPropertyes ShaderProp;
        private float _emitValue;
        private Vector4 _titnColor;
        private MaterialPropertyBlock _matBlock;
        private float _defaultRange;
        private static string _emitShaderKey = "_EmitValue";
        private static string _vectorShaderKey = "_TintColor";
        private WaitForSeconds _startDelay;
        private readonly WaitForSeconds _waitForNight = new WaitForSeconds(15f);
        private readonly WaitForSeconds _iterationDelay = new WaitForSeconds(0.1f);

        // PORTED_RVA: 0x4b02360
        private void Start()
        {
            if (_matBlock == null)
            {
                _matBlock = new MaterialPropertyBlock();
            }

            _startDelay = new WaitForSeconds(_delayTime);
            _curve.preWrapMode = WrapMode.Loop;
            _curve.postWrapMode = WrapMode.Loop;
            if (_lightMesh != null)
            {
                if (ShaderProp == ShaderPropertyes.TintColor)
                {
                    _titnColor = _lightMesh.material.GetVector(_vectorShaderKey);
                }
                else if (ShaderProp == ShaderPropertyes.Emition)
                {
                    _emitValue = _lightMesh.material.GetFloat(_emitShaderKey);
                }
            }

            if (_lightEmitter != null)
            {
                _defaultRange = _lightEmitter.range;
            }

            StartCoroutine(Delay());
        }

        // PORTED_RVA: 0x4b025a0
        private IEnumerator Delay()
        {
            if (_nightonly)
            {
                while (GameManager.Instance.DayNightTimeManager.CurrentState != DayNightState.Night)
                {
                    if (_lightEmitter != null)
                    {
                        _lightEmitter.enabled = false;
                    }

                    if (_lightMesh != null)
                    {
                        SetPropertyBlockToMaterial(_emitShaderKey, 0f);
                    }

                    yield return _waitForNight;
                }
            }

            if (_lightMesh != null)
            {
                _lightMesh.SetPropertyBlock(_matBlock);
            }

            yield return _startDelay;
            StartCoroutine(Flashes());
        }

        // PORTED_RVA: 0x4b02634
        private IEnumerator Flashes()
        {
            for (int i = 0; i < _cycleDelay; i++)
            {
                float time = Time.time;
                if (_lightEmitter != null)
                {
                    _lightEmitter.enabled = _curve.Evaluate(time) >= 1f;
                    _lightEmitter.intensity = _curve.Evaluate(time);
                    _lightEmitter.range = _defaultRange + _curve.Evaluate(time);
                }

                if (_lightMesh != null)
                {
                    SetPropertyBlockToMaterial(_emitShaderKey, _curve.Evaluate(time));
                }

                if (_partSystem != null)
                {
                    _partSystem.Emit(12 - (int)Math.Round(_curve.Evaluate(time)) * 12);
                }

                yield return _iterationDelay;
            }

            StartCoroutine(Delay());
        }

        // PORTED_RVA: 0x4b026c8
        private void SetPropertyBlockToMaterial(string emitShaderKey, float setFloatMat)
        {
            if (ShaderProp == ShaderPropertyes.TintColor)
            {
                _lightMesh.GetPropertyBlock(_matBlock);
                _matBlock.SetVector(_vectorShaderKey, new Vector4(_titnColor.x, _titnColor.y, _titnColor.z, _titnColor.w * setFloatMat));
            }
            else if (ShaderProp == ShaderPropertyes.Emition)
            {
                _matBlock.SetFloat(emitShaderKey, _emitValue * setFloatMat);
            }

            _lightMesh.SetPropertyBlock(_matBlock);
        }

        // PORTED_RVA: 0x4b027c8
        public ServiceLightController()
        {
        }
    }
}
