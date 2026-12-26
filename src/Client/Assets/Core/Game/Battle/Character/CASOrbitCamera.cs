// PORTED_CLASS: Assets.Core.Game.Battle.Character.CASOrbitCamera
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CASOrbitCamera : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::CASCameraSettings _settings;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _camaraTransform;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _target;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _targetPanel;
        private float _x;
        private float _y;
        private float _distance;
        private global::UnityEngine.Vector3 _lastButtonClick;
        private global::UnityEngine.Vector3 _lastButtonPanClick;
        private bool _resetCamera;
        private bool _isPointerOverPanel;
        private bool _isDragging;

        // PORTED_RVA: 0x4bc0a60
        private void Start()
        {
            _resetCamera = false;
            _distance = _settings.defaultZoom;
            _x = _settings.defaultRotation.x;
            _y = _settings.defaultRotation.y;
        }

        // PORTED_RVA: 0x4bc0a88
        private void LateUpdate()
        {
            if (_target == null)
            {
                return;
            }

            if (_resetCamera)
            {
                global::UnityEngine.Camera.main.orthographic = _settings.othographic;
                global::UnityEngine.Camera.main.orthographicSize = _settings.defaultZoom;
                global::UnityEngine.Camera.main.fieldOfView = _settings.FOV;
                _x = _settings.defaultRotation.x;
                _y = _settings.defaultRotation.y;
                _camaraTransform.position = _settings.defaultPosition;
                _resetCamera = false;
                return;
            }

            if (global::UnityEngine.Input.GetMouseButtonDown(1) && _isPointerOverPanel)
            {
                _isDragging = true;
                _lastButtonClick = global::UnityEngine.Input.mousePosition;
            }

            if (global::UnityEngine.Input.GetMouseButtonUp(1))
            {
                _isDragging = false;
            }

            UpdateOrbitCamera();
            UpdatePanCamera();
            float scrollY = global::UnityEngine.Input.mouseScrollDelta.y;
            float orthoSize = global::UnityEngine.Camera.main.orthographicSize;
            if (_isPointerOverPanel)
            {
                if (_settings.othographic)
                {
                    global::UnityEngine.Camera.main.orthographicSize = global::UnityEngine.Mathf.Clamp(
                        orthoSize - scrollY * global::UnityEngine.Time.deltaTime * _settings.zoomSpeed,
                        _settings.minZoom,
                        _settings.maxZoom);
                }
                else
                {
                    _distance = global::UnityEngine.Mathf.Clamp(
                        _distance - scrollY * global::UnityEngine.Time.deltaTime * _settings.zoomSpeed,
                        _settings.minZoom,
                        _settings.maxZoom);
                }
            }

            global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.Euler(_x, _y, 0f);
            global::UnityEngine.Vector3 offset = rotation * new global::UnityEngine.Vector3(0f, 0f, -_distance);
            global::UnityEngine.Vector3 position = offset + _target.position + _settings.lookAtPosition;
            _camaraTransform.rotation = rotation;
            _camaraTransform.position = position;
        }

        // PORTED_RVA: 0x4bc0dbc
        private void UpdateOrbitCamera()
        {
            if (!global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.LeftShift) && _isDragging && global::UnityEngine.Input.GetMouseButtonDown(1))
            {
                _lastButtonClick = global::UnityEngine.Input.mousePosition;
            }

            if (!global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.LeftShift) && _isDragging && global::UnityEngine.Input.GetMouseButton(1))
            {
                global::UnityEngine.Vector3 mousePosition = global::UnityEngine.Input.mousePosition;
                float deltaY = mousePosition.y - _lastButtonClick.y;
                _lastButtonClick = mousePosition;
                if (_settings.allowXRotation)
                {
                    _x -= _settings.cameraSpeedX * deltaY * global::UnityEngine.Time.deltaTime;
                }

                _x = ClampAngle(_x, -90f, 90f);
            }
        }

        // PORTED_RVA: 0x4bc0ed4
        private void UpdatePanCamera()
        {
            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.LeftShift) && _isDragging && global::UnityEngine.Input.GetMouseButtonDown(1))
            {
                _lastButtonPanClick = global::UnityEngine.Input.mousePosition;
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.LeftShift) && _isDragging && global::UnityEngine.Input.GetMouseButton(1))
            {
                global::UnityEngine.Vector3 mousePosition = global::UnityEngine.Input.mousePosition;
                float deltaY = mousePosition.y - _lastButtonPanClick.y;
                _lastButtonPanClick = mousePosition;
                float moveY = deltaY * global::UnityEngine.Time.deltaTime * _settings.panningSpeedY;
                _target.Translate(0f, moveY, 0f);
            }
        }

        // PORTED_RVA: 0x4bc0fb8
        private float ClampAngle(float angle, float min, float max)
        {
            if (angle < -360f)
            {
                angle += 360f;
            }

            if (angle > 360f)
            {
                angle -= 360f;
            }

            return global::UnityEngine.Mathf.Clamp(angle, min, max);
        }

        // PORTED_RVA: 0x4bc0ff4
        public void SetCameraSettings(global::CASCameraSettings settings)
        {
            _settings = settings;
            _resetCamera = true;
            _isPointerOverPanel = true;
        }

        // PORTED_RVA: 0x4bc1024
        private bool IsPointerOverUIObject(global::UnityEngine.GameObject target)
        {
            global::UnityEngine.EventSystems.PointerEventData eventData = new global::UnityEngine.EventSystems.PointerEventData(global::UnityEngine.EventSystems.EventSystem.current)
            {
                position = global::UnityEngine.Input.mousePosition
            };
            global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> results = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();
            global::UnityEngine.EventSystems.EventSystem.current.RaycastAll(eventData, results);
            foreach (global::UnityEngine.EventSystems.RaycastResult result in results)
            {
                if (result.gameObject == target)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4bc1018
        public void AllowScroll()
        {
            _isPointerOverPanel = true;
        }

        // PORTED_RVA: 0x4bc1270
        public void DisableScroll()
        {
            _isPointerOverPanel = false;
        }

        // PORTED_RVA: 0x4bc1278
        public CASOrbitCamera()
        {
        }
    }
}
