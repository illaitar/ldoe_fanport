// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.DpadController
using System.Collections;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class DpadController : ControllerBase
    {
        public DpadContainer DpadContainer;
        protected GameManager _manager;
        private IDpadProducer _dpadProducer;
        protected Vector2 _defaultPos;
        private Vector2 _maxPos;
        protected float _startDistance;
        private DialogModelView _dialogsModel;
        protected bool _isDpadMoveable;
        protected bool _isVisible;
        protected bool _isUiEnabled;
        private bool _isEnabled;
        private bool _isInteractable;
        private int _fingerIndex;
        private Vector2 _strtPos;
        private bool _gamePadStickStopped;
        private Coroutine _screenAreaRoutine;

        // PORTED_RVA: 0x4ce6818
        private bool IsEnabled => _isEnabled && _isVisible;

        // PORTED_RVA: 0x4ce6838
        public virtual void Init(GameManager manager, IDpadProducer dpadProducer)
        {
            _manager = manager;
            _dpadProducer = dpadProducer;
            _dialogsModel = _manager.ModelView.DialogsModel;
            DpadContainer.Background.SetAlpha(1f);
            _isUiEnabled = true;
            _isDpadMoveable = true;
            UpdateVisibility(true);
            CalculateScreenArea();
            ScheduleScreenAreaUpdate();
            Attach();
        }

        // PORTED_RVA: 0x4ce6948
        private void Attach()
        {
            _manager.OutputController.ResolutionChanged += ResolutionChanged;
            _manager.ModelView.TransportModeModelView.OnModeChange += OnTransportModeChanged;
            TouchController.OnSwipeStart += OnSwipeStart;
            TouchController.OnSwipe += OnSwipe;
            TouchController.OnSwipeEnd += OnSwipeEnd;
        }

        // PORTED_RVA: 0x4ce6b48
        private void Detach()
        {
            if (_screenAreaRoutine != null)
            {
                _manager.StopCoroutine(_screenAreaRoutine);
                _screenAreaRoutine = null;
            }

            if (_manager != null)
            {
                _manager.OutputController.ResolutionChanged -= ResolutionChanged;
                _manager.ModelView.TransportModeModelView.OnModeChange -= OnTransportModeChanged;
            }

            TouchController.OnSwipeStart -= OnSwipeStart;
            TouchController.OnSwipe -= OnSwipe;
            TouchController.OnSwipeEnd -= OnSwipeEnd;
        }

        // PORTED_RVA: 0x4ce6da8
        private void OnTransportModeChanged(bool oldState, bool newState)
        {
            UpdateVisibility();
        }

        // PORTED_RVA: 0x4ce6db8
        protected virtual void UpdateVisibility(bool force = false)
        {
            bool visible = !_manager.ModelView.TransportModeModelView.IsAciveMode && _isUiEnabled;
            if (_isVisible == visible && !force)
            {
                return;
            }

            _isVisible = visible;
            DpadContainer.DpadView.SetSafeActive(visible);
            ForceRedraw();
            ResetPosition();
        }

        // PORTED_RVA: 0x4ce6e40
        private void ForceRedraw()
        {
            DpadContainer.DpadObject.SetActive(false);
            DpadContainer.DpadObject.SetActive(true);
        }

        // PORTED_RVA: 0x4ce6ee8
        protected virtual void CalculateScreenArea()
        {
            _defaultPos = DpadContainer.DefaultPositionPoint != null
                ? GetDefaultPositionFromPoint()
                : GetDefaultPositionFromScreen();
            ResetPosition();
            _maxPos = new Vector2(Screen.width / 3f, Screen.height / 2f);
            float distance = Screen.height / 8f;
            _startDistance = distance * distance;
        }

        // PORTED_RVA: 0x4ce7010
        private Vector2 GetDefaultPositionFromPoint()
        {
            RectTransform parent = (RectTransform)DpadContainer.DpadTransform.parent;
            Vector3 localPosition = parent.InverseTransformPoint(DpadContainer.DefaultPositionPoint.position);
            return (Vector2)localPosition - parent.rect.center;
        }

        // PORTED_RVA: 0x4ce6fb8
        private Vector2 GetDefaultPositionFromScreen()
        {
            float y = Screen.width / 8f;
            float x = SystemRequirementHelper.IsLongScreen() ? y * 0.8f : y;
            Canvas canvas = DpadContainer.TargetCanvas;
            Camera worldCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, new Vector2(x, y), worldCamera, out Vector2 localPoint);
            return localPoint;
        }

        // PORTED_RVA: 0x4ce7130
        private void ResolutionChanged(Vector2Int current)
        {
            CalculateScreenArea();
            ScheduleScreenAreaUpdate();
        }

        // PORTED_RVA: 0x4ce68f0
        private void ScheduleScreenAreaUpdate()
        {
            if (_screenAreaRoutine != null)
            {
                return;
            }

            _screenAreaRoutine = _manager.StartCoroutine(UpdateScreenAreaAfterLayout());
        }

        // PORTED_RVA: 0x4ce7150
        private IEnumerator UpdateScreenAreaAfterLayout()
        {
            yield return new WaitForEndOfFrame();
            _screenAreaRoutine = null;
            CalculateScreenArea();
        }

        // PORTED_RVA: 0x4ce71e4
        public void SetUiEnabled(bool state)
        {
            _isUiEnabled = state;
            UpdateVisibility();
        }

        // PORTED_RVA: 0x4ce71fc
        public void SetEnabled(bool state)
        {
            bool prev = _isEnabled;
            _isEnabled = state;
            if (_dpadProducer == null)
            {
                return;
            }

            if (!state)
            {
                _dpadProducer.Stop();
                return;
            }

            if (prev != state)
            {
                ResetPosition();
            }
        }

        // PORTED_RVA: 0x4ce72e4
        public void SetInteractable(bool value)
        {
            _isInteractable = value;
        }

        // PORTED_RVA: 0x4ce72ec
        private void StopDpad()
        {
            ResetPosition();
            _dpadProducer.Stop();
        }

        // PORTED_RVA: 0x4ce7398
        private void OnSwipeStart(TouchControllerGesture gesture)
        {
            if (!_isEnabled || !_isInteractable || _fingerIndex != -1)
            {
                return;
            }

            if (IsWrongGesturePosition(gesture))
            {
                return;
            }

            _strtPos = CalculateStartPosition(gesture);
            _gamePadStickStopped = true;
            _fingerIndex = gesture.FingerId;
            _dpadProducer.Reset();
        }

        // PORTED_RVA: 0x4ce74d0
        protected virtual Vector2 CalculateStartPosition(TouchControllerGesture gesture)
        {
            return gesture.StartPosition;
        }

        // PORTED_RVA: 0x4ce74d8
        protected virtual bool IsWrongGesturePosition(TouchControllerGesture gesture)
        {
            if (TouchController.IsFingerOverUIElement(gesture.FingerId))
            {
                return true;
            }

            Vector2 pos = gesture.StartPosition;
            if (pos.x * pos.x + pos.y * pos.y < _startDistance || pos.x > _maxPos.x)
            {
                return true;
            }

            return pos.y > _maxPos.y;
        }

        // PORTED_RVA: 0x4ce6e88
        protected void ResetPosition()
        {
            _fingerIndex = -1;
            MoveDpad(_defaultPos);
            MoveJoystick(Vector2.zero);
        }

        // PORTED_RVA: 0x4ce75cc
        private void OnSwipe(TouchControllerGesture gesture)
        {
            if (!IsEnabled || !_isInteractable || !DpadContainer.DpadObject.activeInHierarchy ||
                _fingerIndex == -1 || _fingerIndex != gesture.FingerId || !_isVisible || _dialogsModel.BlockDpad)
            {
                return;
            }

            (Vector2 direction, float speed, Vector2 joystickPos) = CalculateSwipeData(gesture, _strtPos, DpadContainer);
            Run(direction, speed);
            MoveJoystick(joystickPos);
            if (_isDpadMoveable)
            {
                MoveDpad(DpadContainer.TargetCanvas.PositionFromMouseToRectTransform(_strtPos));
            }
        }

        // PORTED_RVA: 0x4ce77ac
        private void OnSwipeEnd(TouchControllerGesture gesture)
        {
            if (!IsEnabled || !_isInteractable || _fingerIndex == -1 || _fingerIndex != gesture.FingerId)
            {
                return;
            }

            StopDpad();
        }

        // PORTED_RVA: 0x4ce77e4
        public void CallUpdate()
        {
            if (_dpadProducer == null)
            {
                return;
            }

            if (!_isEnabled || !_isInteractable)
            {
                if (!_gamePadStickStopped)
                {
                    _dpadProducer.Stop();
                    _gamePadStickStopped = true;
                }

                return;
            }

            if (_fingerIndex != -1)
            {
                return;
            }

            InputModel inputModel = _manager.InputController.InputModel;
            DpadAxesEventSource dpadAxesEventSource = GetDpadAxesEventSource();
            if (dpadAxesEventSource.AxesActivated && !inputModel.VirtualCursorMode && (_dialogsModel.Dialogs == null || !_dialogsModel.Dialogs.IsShown))
            {
                (Vector2 direction, float speed, Vector2 joystickPos) = CalculateInputData(dpadAxesEventSource, DpadContainer);
                if (_gamePadStickStopped)
                {
                    _dpadProducer.Reset();
                }

                _gamePadStickStopped = false;
                Run(direction, speed);
                MoveJoystick(joystickPos);
                return;
            }

            if (!_gamePadStickStopped)
            {
                _dpadProducer.Stop();
                MoveJoystick(Vector2.zero);
                _gamePadStickStopped = true;
            }
        }

        // PORTED_RVA: 0x4ce7acc
        protected virtual (Vector2, float, Vector2) CalculateSwipeData(TouchControllerGesture gesture, Vector2 startPosition, DpadContainer container)
        {
            Vector2 delta = gesture.Position - startPosition;
            float radius = container.DpadTransform.sizeDelta.x * 0.5f;
            Vector2 clampedDelta = delta.normalized * Mathf.Min(delta.magnitude, radius);
            Vector2 direction = (gesture.Position - startPosition).normalized;
            float speed = clampedDelta.magnitude / radius;
            return (direction, speed, clampedDelta);
        }

        // PORTED_RVA: 0x4ce7c78
        protected virtual (Vector2, float, Vector2) CalculateInputData(DpadAxesEventSource dpadAxesEventSource, DpadContainer container)
        {
            Vector2 axesState = dpadAxesEventSource.AxesState;
            Vector2 direction = axesState.normalized;
            float speed = Mathf.Min(axesState.magnitude, 1f);
            float radius = container.DpadTransform.sizeDelta.x * 0.5f;
            float clampedRadius = Mathf.Clamp(radius * axesState.magnitude, 0f, radius);
            Vector2 joystickPos = axesState.normalized * clampedRadius;
            return (direction, speed, joystickPos);
        }

        // PORTED_RVA: 0x4ce76e4
        private void Run(Vector2 direction, float speed)
        {
            _dpadProducer.Add(direction, speed);
        }

        // PORTED_RVA: 0x4ce75a8
        private void MoveJoystick(Vector2 position)
        {
            DpadContainer.JoystickTransform.anchoredPosition = position;
        }

        // PORTED_RVA: 0x4ce7584
        private void MoveDpad(Vector2 position)
        {
            DpadContainer.DpadTransform.anchoredPosition = position;
        }

        // PORTED_RVA: 0x4ce7e2c
        protected virtual DpadAxesEventSource GetDpadAxesEventSource()
        {
            return _manager.InputController.InputModel.MainDpadAxesEventSource;
        }

        // PORTED_RVA: 0x4ce7e58
        public override void Dispose()
        {
            SetEnabled(false);
            Detach();
            _dpadProducer = null;
            _dialogsModel = null;
        }

        // PORTED_RVA: 0x4ce7e94
        public DpadController()
        {
            _isInteractable = true;
            _fingerIndex = -1;
            _gamePadStickStopped = true;
        }
    }
}
