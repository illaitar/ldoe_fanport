// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.PlacerRootRatatorController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager.ModelViews;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class PlacerRootRatatorController : ControllerBase, IDragHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
    {
        public RectTransform Root;
        public bool YRotation = true;
        private const float Sensivity = 0.5f;
        private float _currentHRotation;
        private float _currentVRotation;
        private RotationLimits _rotationLimits;
        private CameraModelView _cameraModelView;
        private bool _init;

        // PORTED_RVA: 0x4db1744
        public void Init(CameraModelView cameraModelView, RotationLimits? rotationLimits = null)
        {
            _cameraModelView = cameraModelView;
            _rotationLimits = rotationLimits ?? RotationLimits.Default;
            _init = true;
        }

        // PORTED_RVA: 0x4db181c
        public void SetRotation(Quaternion rotation)
        {
            Root.localRotation = rotation;
        }

        // PORTED_RVA: 0x4db1844
        public void OnPointerDown(PointerEventData eventData)
        {
            _currentHRotation = 0f;
            _currentVRotation = 0f;
        }

        // PORTED_RVA: 0x4db1858
        public void OnDrag(PointerEventData eventData)
        {
            Vector2 delta = eventData.delta * 0.5f;
            _currentHRotation = delta.x;
            _currentVRotation = delta.y;
        }

        // PORTED_RVA: 0x4db1898
        public void OnPointerUp(PointerEventData eventData)
        {
            _currentHRotation = 0f;
            _currentVRotation = 0f;
        }

        // PORTED_RVA: 0x4db18b0
        private void Update()
        {
            if (!_init)
            {
                return;
            }

            Vector3 worldDelta = _cameraModelView.InverseTransformDirection(new Vector3(-_currentVRotation, -_currentHRotation, 0f));
            Vector3 axis = Root.InverseTransformDirection(worldDelta);
            Root.Rotate(axis);
            Vector3 euler = Root.eulerAngles;
            float clampedY = YRotation ? NormalizeAngle(euler.y, _rotationLimits.YRotation.x, _rotationLimits.YRotation.y) : euler.y;
            float clampedZ = NormalizeAngle(euler.z, _rotationLimits.XRotation.x, _rotationLimits.XRotation.y);
            Root.rotation = Quaternion.Euler(0f, clampedY, clampedZ);
            _currentHRotation = 0f;
            _currentVRotation = 0f;
        }

        // PORTED_RVA: 0x4db1a68
        private float NormalizeAngle(float angle, float min, float max)
        {
            if (angle < 0f || angle > 360f)
            {
                if (angle >= 0f)
                {
                    if (angle > 360f)
                    {
                        angle -= 360f;
                    }
                }
                else
                {
                    angle += 360f;
                }
            }

            float from360 = Mathf.Abs(360f - angle);
            if (angle > 180f)
            {
                if (from360 > Mathf.Abs(min))
                {
                    angle = min;
                }
            }
            else if (angle > max)
            {
                angle = max;
            }

            return angle;
        }

        // PORTED_RVA: 0x4db1b50
        public override void Dispose()
        {
            _init = false;
        }

        // PORTED_RVA: 0x4db1b58
        public PlacerRootRatatorController()
        {
        }
    }
}
