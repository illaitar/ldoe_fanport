// PORTED_CLASS: Assets.Core.Any.FollowPointer
using System;
using System.Collections;
using Assets.Core.Any.Math;
using Assets.Core.Game;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Any
{
    public class FollowPointer : ControllerBase
    {
        [Space]
        public Image PointerIcon;
        public float PointerOffset = 60f;
        [Space]
        public RectTransform PointerTransform;
        public RectTransform RootTransform;
        [Space]
        public float BorderOffset = 10f;
        public RectTransform BorderRect;
        [Space]
        [SerializeField]
        private string _inputActionId;
        private static readonly FollowEmptyTarget _emptyTarget = new FollowEmptyTarget();
        private FollowTarget _followTarget = _emptyTarget;
        private bool _isEnabled;
        private bool _isFollowing;
        private bool _cachedIconsEnabled;
        private GameManager _manager;
        private Canvas _canvas;
        private Camera _camera;
        private RectTransform _canvasTransform;
        private Plane _groundPlane;
        private EventsInfo _inputDeviceEventsInfo;
        private const int Length = 4;
        private readonly Vector3[] _cornersRect = new Vector3[Length];
        private readonly Vector3[] _cornersIdle = new Vector3[Length];
        private readonly Vector3[] _corners = new Vector3[Length];
        private Transform _cameraTransform;
        private float _cameraZOnLastRecalc;
        private Coroutine _screenRectRoutine;

        // PORTED_RVA: 0x5319788
        public event Action OnStopFollow;

        // PORTED_RVA: 0x53198c0
        public bool IsCurrentlyUsed => _followTarget != _emptyTarget;

        // PORTED_RVA: 0x5319928
        public Vector3 TargetPoint => GetTargetPosition();

        // PORTED_RVA: 0x5319934
        public virtual void Init(Canvas canvas, Camera targetCamera)
        {
            _manager = GameManager.Instance;
            _canvas = canvas;
            _camera = targetCamera;
            _canvasTransform = (RectTransform)_canvas.transform;
            _cameraTransform = _camera.transform;
            _groundPlane = new Plane(Vector3.up, Vector3.zero);
            Vector3 localPos = PointerTransform.localPosition;
            localPos.y -= PointerOffset;
            PointerTransform.localPosition = localPos;
            _manager.OutputController.ResolutionChanged += ResolutionChanged;
            if (!string.IsNullOrEmpty(_inputActionId))
            {
                InitInputAction(_inputActionId);
            }

            _isEnabled = true;
            ActivateIcons(false);
        }

        // PORTED_RVA: 0x5319ce0
        private void InitInputAction(string inputActionId)
        {
            _inputDeviceEventsInfo = _manager.InputController.InputSource.GetBindingInfo(inputActionId).EventsInfo;
            _inputDeviceEventsInfo.ButtonUpEventSource.Callback += CallButtonUpEventSource;
        }

        // PORTED_RVA: 0x5319db0
        private void LateUpdate()
        {
            if (_isEnabled && _isFollowing)
            {
                CheckScreenRect();
                UpdatePosition();
            }

            OnLateUpdate();
        }

        // PORTED_RVA: 0x531a080
        private void DisposeInputAction()
        {
            if (_inputDeviceEventsInfo != null)
            {
                _inputDeviceEventsInfo.ButtonUpEventSource.Callback -= CallButtonUpEventSource;
            }
        }

        // PORTED_RVA: 0x531a11c
        public override void Dispose()
        {
            if (_screenRectRoutine != null)
            {
                _manager.StopCoroutine(_screenRectRoutine);
                _screenRectRoutine = null;
            }

            _manager.OutputController.ResolutionChanged -= ResolutionChanged;
            DisposeInputAction();
            StopFollow();
        }

        // PORTED_RVA: 0x531a358
        public void Follow(FollowTarget followTarget)
        {
            _followTarget.DisposeIfNeeded();
            _followTarget = followTarget;
            RecalculateScreenRect();
            _isFollowing = true;
            UpdatePosition();
            ScheduleScreenRectUpdate();
        }

        // PORTED_RVA: 0x531a294
        public void StopFollow()
        {
            ActivateIcons(false);
            _isFollowing = false;
            _followTarget.DisposeIfNeeded();
            _followTarget = _emptyTarget;
            CallStopFollow();
        }

        // PORTED_RVA: 0x531aa14
        public void SetEnable(bool isEnabled)
        {
            _isEnabled = isEnabled;
            ActivateIcons(isEnabled && _isFollowing);
        }

        // PORTED_RVA: 0x531aa3c
        private void BuildCurrentRect()
        {
            BorderRect.GetWorldCorners(_cornersRect);
            for (int i = 0; i < Length; i++)
            {
                _cornersRect[i] = _canvas.worldCamera.WorldToScreenPoint(_cornersRect[i]);
            }
        }

        // PORTED_RVA: 0x531a3dc
        protected void RecalculateScreenRect()
        {
            _cameraZOnLastRecalc = _cameraTransform.localPosition.z;
            BuildCurrentRect();
            for (int i = 0; i < Length; i++)
            {
                Ray ray = _camera.ScreenPointToRay(_cornersRect[i]);
                _groundPlane.Raycast(ray, out float enter);
                _cornersIdle[i] = ray.GetPoint(enter);
            }

            Ray centerRay = _camera.ScreenPointToRay(_cornersRect[2] * 0.5f);
            _groundPlane.Raycast(centerRay, out float centerEnter);
            Vector3 center = centerRay.GetPoint(centerEnter);
            for (int i = 0; i < _cornersIdle.Length; i++)
            {
                _cornersIdle[i] -= center;
            }
        }

        // PORTED_RVA: 0x531aaec
        protected virtual void ActivateIcons(bool state)
        {
            if (_cachedIconsEnabled != state)
            {
                _cachedIconsEnabled = state;
                PointerIcon.enabled = state;
            }
        }

        // PORTED_RVA: 0x531ab24
        protected virtual Vector3 GetTargetPosition()
        {
            if (!_followTarget.IsAvailable)
            {
                StopFollow();
                return Vector3.zero;
            }

            return _followTarget.GetPosition();
        }

        // PORTED_RVA: 0x531aba8
        public ValueTuple<bool, float> GetOutsideScreenSqrDistanceToPoint()
        {
            (Vector3 targetPos, Vector3 center) = GetPositions();
            bool outside = IsPointOutsideOfScreen(center, targetPos, out _);
            return (outside, (targetPos - center).sqrMagnitude);
        }

        // PORTED_RVA: 0x531aeb8
        private bool IsPointOutsideOfScreen(Vector3 playerPosition, Vector3 targetPosition, out Vector3 intersectionPosition)
        {
            return Math3D.LineRectIntersection(out intersectionPosition, playerPosition, targetPosition, _corners, BorderOffset);
        }

        // PORTED_RVA: 0x531ac98
        private ValueTuple<Vector3, Vector3> GetPositions()
        {
            Vector3 targetPos = GetTargetPosition();
            Ray centerRay = _camera.ScreenPointToRay(_cornersRect[2] * 0.5f);
            _groundPlane.Raycast(centerRay, out float enter);
            Vector3 center = centerRay.GetPoint(enter);
            for (int i = 0; i < _corners.Length; i++)
            {
                _corners[i] = center + _cornersIdle[i];
            }

            return (new Vector3(targetPos.x, 0f, targetPos.z), center);
        }

        // PORTED_RVA: 0x5319e88
        private void UpdatePosition()
        {
            (Vector3 targetPos, Vector3 center) = GetPositions();
            bool outside = IsPointOutsideOfScreen(center, targetPos, out Vector3 intersection);
            if (outside)
            {
                targetPos = intersection;
            }

            if (outside != _cachedIconsEnabled)
            {
                ActivateIcons(outside);
            }

            if (!_cachedIconsEnabled)
            {
                return;
            }

            Vector3 screenPoint = _camera.WorldToScreenPoint(targetPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasTransform, screenPoint, _canvas.worldCamera, out Vector2 localPoint);
            RootTransform.localPosition = new Vector3(localPoint.x, localPoint.y, 0f);
            float angle = (localPoint - Vector2.zero).Angle();
            RootTransform.rotation = Quaternion.Euler(0f, 0f, 360f - angle);
            OnUpdatePosition();
        }

        // PORTED_RVA: 0x5319dec
        private void CheckScreenRect()
        {
            if (System.Math.Abs(_cameraZOnLastRecalc - _cameraTransform.localPosition.z) > 0.01f)
            {
                RecalculateScreenRect();
            }
        }

        // PORTED_RVA: 0x531aed0
        private void ResolutionChanged(Vector2Int current)
        {
            RecalculateScreenRect();
            ScheduleScreenRectUpdate();
        }

        // PORTED_RVA: 0x531a9a0
        private void ScheduleScreenRectUpdate()
        {
            if (_screenRectRoutine == null)
            {
                _screenRectRoutine = _manager.StartCoroutine(UpdateScreenRectAfterLayout());
            }
        }

        // PORTED_RVA: 0x531aee8
        private IEnumerator UpdateScreenRectAfterLayout()
        {
            yield return new WaitForEndOfFrame();
            _screenRectRoutine = null;
            RecalculateScreenRect();
        }

        // PORTED_RVA: 0x531a9f8
        private void CallStopFollow()
        {
            OnStopFollow?.Invoke();
        }

        // PORTED_RVA: 0x531af7c
        private void CallButtonUpEventSource(PointerEventData eventData)
        {
            OnButtonUp(eventData);
        }

        // PORTED_RVA: 0x531af88
        protected virtual void OnButtonUp(PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x531af8c
        protected virtual void OnLateUpdate()
        {
        }

        // PORTED_RVA: 0x531af90
        protected virtual void OnUpdatePosition()
        {
        }

        // PORTED_RVA: 0x531af94
        public FollowPointer()
        {
        }
    }
}
