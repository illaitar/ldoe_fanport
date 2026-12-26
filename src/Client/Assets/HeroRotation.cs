// PORTED_CLASS: Assets.HeroRotation
using System;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets
{
    public class HeroRotation : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public Transform Root;
        public float Speed;
        public Action OnClickModel;
        private Vector2 _prevPos;
        private float _avrSpeed;
        private bool isDrag;
        private double _time;
        private Vector3 _clickMousePosition;
        [SerializeField]
        private Vector3 _targetRotation = Vector3.zero;
        [SerializeField]
        private float _rotationSpeed = 1f;
        [SerializeField]
        private bool _needRotateToTargetRotation = true;
        [SerializeField]
        private Vector3 _rotationAxis = Vector3.up;
        private bool _hasLimits;
        private float _rotationMin;
        private float _rotationMax;

        // PORTED_RVA: 0x53c6f6c
        public Vector3 TargetRotation
        {
            set => _targetRotation = value;
        }

        // PORTED_RVA: 0x53c6f78
        public float RotationSpeed
        {
            set => _rotationSpeed = value;
        }

        // PORTED_RVA: 0x53c6f80
        public void OnPointerDown(PointerEventData eventData)
        {
            isDrag = true;
            _clickMousePosition = Input.mousePosition;
            _prevPos = _clickMousePosition;
            _time = DateTimeExtension.ConvertToUnixTimestamp(DateTime.Now);
            GameManager.Instance.InputController.FreezeCursor();
        }

        // PORTED_RVA: 0x53c707c
        public void OnPointerUp(PointerEventData eventData)
        {
            isDrag = false;
            if (DateTimeExtension.ConvertToUnixTimestamp(DateTime.Now) - _time <= 0.15f)
            {
                OnClickModel?.Invoke();
            }
            GameManager.Instance.InputController.UnfreezeCursor();
        }

        // PORTED_RVA: 0x53c7184
        public void SetToDefault()
        {
            _hasLimits = false;
            _avrSpeed = 0f;
            _rotationMin = 0f;
            _rotationMax = 0f;
            Root.localRotation = Quaternion.Euler(_targetRotation);
        }

        // PORTED_RVA: 0x53c71f4
        private void Update()
        {
            if (isDrag)
            {
                Vector3 mousePos = Input.mousePosition;
                float dpadX = GameManager.Instance.Context.InputModel.MainDpadAxesEventSource.AxesState.x;
                _avrSpeed = ((_prevPos.x - mousePos.x) + dpadX * 4f) * Speed;
                _avrSpeed = Clamp(_avrSpeed, GetAxisValue());
                Root.Rotate(_rotationAxis, _avrSpeed);
                _prevPos = mousePos;
                return;
            }

            _avrSpeed = Mathf.Lerp(_avrSpeed, 0f, Time.deltaTime * 2f);
            _avrSpeed = Clamp(_avrSpeed, GetAxisValue());
            if (Mathf.Abs(_avrSpeed) > 1f)
            {
                Root.Rotate(_rotationAxis, _avrSpeed);
            }
            else if (_needRotateToTargetRotation)
            {
                Root.localRotation = Quaternion.Lerp(Root.localRotation, Quaternion.Euler(_targetRotation), Time.deltaTime * _rotationSpeed);
            }
        }

        // PORTED_RVA: 0x53c76dc
        private float Clamp(float avrSpeed, float axisValue)
        {
            if (!_hasLimits)
            {
                return avrSpeed;
            }

            if (axisValue > 90f)
            {
                axisValue -= 360f;
            }

            return avrSpeed > 0f
                ? Mathf.Min(avrSpeed, _rotationMax - axisValue)
                : Mathf.Max(avrSpeed, _rotationMin - axisValue);
        }

        // PORTED_RVA: 0x53c7460
        private float GetAxisValue()
        {
            if (_rotationAxis == Vector3.up || _rotationAxis == Vector3.down)
            {
                return Root.localEulerAngles.y;
            }
            if (_rotationAxis == Vector3.left || _rotationAxis == Vector3.right)
            {
                return Root.localEulerAngles.x;
            }
            if (_rotationAxis == Vector3.forward || _rotationAxis == Vector3.back)
            {
                return Root.localEulerAngles.z;
            }
            return 0f;
        }

        // PORTED_RVA: 0x53c77c4
        public void SetRotationLimits(float min, float max)
        {
            _rotationMin = min;
            _rotationMax = max;
            _hasLimits = true;
        }

        // PORTED_RVA: 0x53c6ec4
        public HeroRotation()
        {
        }
    }
}
