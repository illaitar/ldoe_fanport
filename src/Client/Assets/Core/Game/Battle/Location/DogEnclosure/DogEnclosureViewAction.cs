// PORTED_CLASS: Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewAction
using System;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.DogEnclosure
{
    public class DogEnclosureViewAction : IDisposable
    {
        private DogEnclosureViewContainer _instance;
        private float _timerBefore;
        private float _timerProcess;
        private float _timerAfter;
        private string _actionStart;
        private string _actionEnd;
        private bool _started;
        private bool _ended;
        private bool _usePosition;
        private Vector3 _position;
        private readonly bool _useRotation;
        private readonly Quaternion _rotation;
        private Quaternion _rotationOld;
        private string _soundId;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4b7155c
        public DogEnclosureViewAction(DogEnclosureViewContainer instance, float timerBefore, float timerProcess, float timerAfter, string actionStart, string actionEnd, string soundId)
        {
            PrepareAction(instance, timerBefore, timerProcess, timerAfter, actionStart, actionEnd, soundId);
        }

        // PORTED_RVA: 0x4b71a44
        public DogEnclosureViewAction(DogEnclosureViewContainer instance, float timerBefore, float timerProcess, float timerAfter, string actionStart, string actionEnd, string soundId, Quaternion rotation)
        {
            _useRotation = true;
            _rotation = rotation;
            PrepareAction(instance, timerBefore, timerProcess, timerAfter, actionStart, actionEnd, soundId);
        }

        // PORTED_RVA: 0x4b719c0
        private void PrepareAction(DogEnclosureViewContainer instance, float timerBefore, float timerProcess, float timerAfter, string actionStart, string actionEnd, string soundId)
        {
            _instance = instance;
            _timerBefore = timerBefore;
            _timerProcess = timerProcess;
            _timerAfter = timerAfter;
            _actionStart = actionStart;
            _actionEnd = actionEnd;
            _soundId = soundId;
        }

        // PORTED_RVA: 0x4b715d0
        public bool UpdateUntilEnd()
        {
            if (!_usePosition && _instance.Rigidbody != null)
            {
                _position = _instance.Rigidbody.position;
                _usePosition = true;
            }

            if (_timerBefore > 0f)
            {
                _timerBefore -= Time.deltaTime;
                return false;
            }

            if (!_started)
            {
                _instance.Animator.SetTrigger(_actionStart);
                if (!string.IsNullOrEmpty(_soundId))
                {
                    _sound = GameManager.Instance.SoundManager.PlaySound(_soundId, _instance.Transform);
                }

                _started = true;
            }

            if (_timerProcess > 0f)
            {
                _timerProcess -= Time.deltaTime;
                return false;
            }

            if (!_ended)
            {
                if (!string.IsNullOrEmpty(_actionEnd))
                {
                    _instance.Animator.SetTrigger(_actionEnd);
                }

                _ended = true;
            }

            if (_timerAfter > 0f)
            {
                _timerAfter -= Time.deltaTime;
                return false;
            }

            return true;
        }

        // PORTED_RVA: 0x4b71ae8
        public void FixedUpdate()
        {
            if (_instance.Rigidbody == null)
            {
                return;
            }

            if (_usePosition)
            {
                _instance.Rigidbody.MovePosition(_position);
            }

            if (_useRotation)
            {
                float delta = Mathf.DeltaAngle(_rotationOld.eulerAngles.y, _instance.Transform.rotation.eulerAngles.y);
                _instance.AnimationRotationSpeed = Mathf.Clamp(delta, -1f, 1f);
                _rotationOld = _instance.Transform.rotation;
                _instance.Rigidbody.rotation = Quaternion.Lerp(_rotationOld, _rotation, Time.deltaTime * 5f);
            }
        }

        // PORTED_RVA: 0x4b717d0
        public void Dispose()
        {
            _sound?.Stop();
            _sound = null;
        }
    }
}
