// PORTED_CLASS: Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewMovement
using System;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.DogEnclosure
{
    public class DogEnclosureViewMovement : IDisposable
    {
        private readonly DogEnclosureViewContainer _instance;
        private readonly Vector3 _waypoint;
        private Vector3 _positionOld;
        private Vector3 _moveVector;
        private Vector3 _moveVectorReal;
        private Quaternion _rotationOld;
        private float _rotationVectorReal;
        private float _animationMoveSpeed;

        // PORTED_RVA: 0x4b724bc
        public DogEnclosureViewMovement(DogEnclosureViewContainer instance, Vector3 waypoint)
        {
            _instance = instance;
            _waypoint = waypoint;
        }

        // PORTED_RVA: 0x4b72514
        public bool UpdateUntilEnd()
        {
            float targetSpeed = Mathf.Clamp01(_moveVectorReal.magnitude / Time.deltaTime) * 1.5f;
            _animationMoveSpeed = Mathf.Lerp(_animationMoveSpeed, targetSpeed, Time.deltaTime * 10f);
            _instance.AnimationMoveSpeed = _animationMoveSpeed;
            _rotationVectorReal = Mathf.DeltaAngle(_rotationOld.eulerAngles.y, _instance.Transform.rotation.eulerAngles.y);
            _rotationOld = _instance.Transform.rotation;
            _instance.AnimationRotationSpeed = Mathf.Clamp(_rotationVectorReal, -1f, 1f);
            _instance.Transform.rotation = Quaternion.Lerp(_instance.Transform.rotation, Quaternion.LookRotation(_moveVector), _animationMoveSpeed * Time.deltaTime * 5f);
            float distance = Vector3.Distance(_instance.Rigidbody.position, _waypoint);
            if (distance < 0.65f)
            {
                _instance.Rigidbody.linearVelocity *= distance * 1.5f;
            }

            return distance < 0.3f;
        }

        // PORTED_RVA: 0x4b721d8
        public void FixedUpdate()
        {
            float deltaTime = Time.deltaTime;
            _moveVector = (_waypoint - _instance.Rigidbody.position).normalized;
            _instance.Rigidbody.AddForce(_moveVector * deltaTime, ForceMode.VelocityChange);
            float maxSpeed = Mathf.Clamp(45f - Mathf.Abs(_rotationVectorReal) * 15f, 0f, 45f);
            _instance.Rigidbody.linearVelocity = Vector3.ClampMagnitude(_instance.Rigidbody.linearVelocity, maxSpeed * Time.deltaTime);
            _moveVectorReal = _instance.Transform.position - _positionOld;
            _positionOld = _instance.Transform.position;
        }

        // PORTED_RVA: 0x4b72028
        public void Dispose()
        {
            _instance.AnimationMoveSpeed = 0f;
            _instance.AnimationRotationSpeed = 0f;
        }
    }
}
