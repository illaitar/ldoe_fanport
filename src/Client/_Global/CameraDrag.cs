// PORTED_CLASS: CameraDrag
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.CameraSystem;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Location.SunLight.CameraTransitions;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraDrag : MonoBehaviour, IGMPointsCameraDrag
{
    public Camera Camera;
    public Camera PointsCamera;
    public MeshCollider Collider;
    [SerializeField]
    private QualitySetterGlobalMap _qualitySetterGlobalMap;
    [SerializeField]
    private CameraTransition _focusCameraTransition;
    [SerializeField]
    private CameraTransition _selectCameraTransition;
    [SerializeField]
    private CameraTransition _unselectCameraTransition;
    [Range(0f, 1f)]
    [SerializeField]
    private float _targetZoomPosition = 0.5f;
    private float _currentZoomPosition;
    private float _lastZoomPosition;
    [SerializeField]
    private CameraParams _cameraParams;
    private Vector3 _startPos = Vector3.zero;
    private Vector3 _cameraPosition = Vector3.zero;
    private Vector3 _inputAxisVelocity;
    private Vector3 _velocity;
    private RaycastHit _hit;
    private Ray _ray;
    private LayerMask _cachedCullingMask;
    private bool _isDragged = true;
    private bool _isInited;
    private bool _isZoomStateInitialized;
    private bool _isEnable = true;
    private bool _isCameraHiding = true;
    private Transform _target;
    private GameManager _gameManager;
    private GamepadSettings _gamepadSettings;
    private PointerInitialPositionChecker _pointerInitialPositionChecker;
    private UiFrameModelView _uiFrameModelView;
    private CameraTransitionsController _cameraTransitionsController;

    // PORTED_RVA: 0x44b760c
    // PORTED_RVA: 0x44b76a8
    public event Action ZoomChanged = delegate { };

    private LoadingCameraController _loadingCamera
    {
        // PORTED_RVA: 0x44b7744
        get => _gameManager.LoadingScreenController;
    }

    // PORTED_RVA: 0x44b775c
    public void Init(GameManager manager)
    {
        if (_isInited)
        {
            return;
        }
        _gameManager = manager;
        _gamepadSettings = manager.References.GamepadSettings;
        _target = transform;
        _uiFrameModelView = _gameManager.ModelView.UiFrameModelView;
        _uiFrameModelView.OnDrawAll += OnEnableUiFrame;
        _uiFrameModelView.OnDrawOnlyUpperUi += OnDisableUiFrame;
        _cameraTransitionsController = new CameraTransitionsController();
        _cameraTransitionsController.TransitionRun += OnCameraTransitionRun;
        _cameraTransitionsController.TransitionBreak += OnCameraTransitionBreak;
        _pointerInitialPositionChecker = new PointerInitialPositionChecker();
        _cameraParams = CreateCameraParams();
        _cachedCullingMask = Camera.cullingMask;
        _targetZoomPosition = Mathf.InverseLerp(_cameraParams.MinimumCameraDistance, _cameraParams.MaximumCameraDistance, _cameraParams.DefaultDistance);
        _isInited = true;
        _isZoomStateInitialized = false;
        _loadingCamera.AttachToStack(Camera);
        AddGamepadRaycaster(Camera);
        if (PointsCamera != null && PointsCamera != Camera)
        {
            GamepadMapRaycaster.InstallOnCameraStack(PointsCamera, CanUseGamepadPointInput, _gameManager.InputController.InputModel);
        }
    }

    // PORTED_RVA: 0x44b7d94
    private void AddGamepadRaycaster(Camera camera)
    {
        GamepadMapRaycaster.InstallOnCameraStack(camera, CanUseGamepadPointInput, _gameManager.InputController.InputModel);
    }

    // PORTED_RVA: 0x44b7ae4
    private CameraParams CreateCameraParams()
    {
        IDictionary<string, object> cameraModesNode = _gameManager.References.ContentViews["camera_parameters"].ParamsNode.GetNode("camera_modes");
        Dictionary<string, CameraModeParamsDescription> modes = cameraModesNode.ToDictionary(
            x => x.Key,
            x => new CameraModeParamsDescription((IDictionary<string, object>)x.Value));
        CameraModelView cameraModelView = _gameManager.ModelView.CameraModelView;
        cameraModelView.SetGlobalMode();
        return new CameraParams(modes[cameraModelView.CurrentCameraModeId]);
    }

    // PORTED_RVA: 0x44b7e34
    private void OnEnableUiFrame()
    {
        if (_uiFrameModelView.UiCameraMode)
        {
            Camera.cullingMask = _cachedCullingMask;
        }
        if (PointsCamera != null)
        {
            PointsCamera.enabled = true;
        }
    }

    // PORTED_RVA: 0x44b7ef0
    private void OnDisableUiFrame()
    {
        if (_uiFrameModelView.UiCameraMode)
        {
            Camera.cullingMask = 0;
        }
        if (PointsCamera != null)
        {
            PointsCamera.enabled = false;
        }
    }

    // PORTED_RVA: 0x44b7f9c
    private void OnCameraTransitionRun()
    {
        Stop();
        _isEnable = false;
    }

    // PORTED_RVA: 0x44b800c
    private void OnCameraTransitionBreak()
    {
        _cameraPosition = _target.position;
        ClampCameraPosition();
        _isEnable = true;
    }

    // PORTED_RVA: 0x44b7fb4
    public void SetEnable(bool state)
    {
        if (!state)
        {
            Stop();
        }
        else
        {
            _cameraPosition = _target.position;
            ClampCameraPosition();
        }
        _isEnable = state;
    }

    // PORTED_RVA: 0x44b80d8
    private void Stop()
    {
        _isDragged = false;
        _velocity = Vector3.zero;
    }

    // PORTED_RVA: 0x44b8134
    public void Focus(Vector3 targetPosition)
    {
        _focusCameraTransition.SetPositionParameter(_target.position, targetPosition);
        _cameraTransitionsController.RunTransition(_focusCameraTransition);
    }

    // PORTED_RVA: 0x44b820c
    public void SelectTo(Vector3 targetPosition, bool saveCurrentZoom = true)
    {
        _lastZoomPosition = saveCurrentZoom ? _currentZoomPosition : _lastZoomPosition;
        _selectCameraTransition.SetPositionParameter(_target.position, targetPosition);
        _selectCameraTransition.SetZoomParameter(_currentZoomPosition);
        _cameraTransitionsController.RunTransition(_selectCameraTransition);
    }

    // PORTED_RVA: 0x44b8318
    public void Unselect()
    {
        _unselectCameraTransition.SetZoomParameter(_currentZoomPosition, _lastZoomPosition);
        _cameraTransitionsController.RunTransition(_unselectCameraTransition);
        SetEnable(true);
    }

    // PORTED_RVA: 0x44b83b4
    private void LateUpdate()
    {
        if (!_isInited)
        {
            return;
        }
        if (_cameraTransitionsController.HasActiveTransition)
        {
            var (posDelta, zoomDelta) = _cameraTransitionsController.UpdateActiveTransition();
            _cameraPosition += posDelta;
            _targetZoomPosition += zoomDelta;
        }
        _pointerInitialPositionChecker.LateUpdate();
        if (!_pointerInitialPositionChecker.PointerWasOverGameObjectOnInitialClick() && MovedByMouse())
        {
            return;
        }
        if (!MoveByGamepadStick() && !_isDragged && _velocity.sqrMagnitude > 0.01f)
        {
            _target.position += _velocity;
            _cameraPosition = _target.position;
            _velocity = Vector3.Lerp(_velocity, Vector3.zero, Time.deltaTime);
        }
        ManualUpdateTargetZoom();
        ClampCameraPosition();
        if (UpdateCameraZPosition())
        {
            UpdateShadowDistance();
            UpdateFog();
        }
    }

    // PORTED_RVA: 0x44b8cd8
    private bool CanUseGamepadMapInput()
    {
        return _isEnable && CanUseGamepadPointInput();
    }

    // PORTED_RVA: 0x44b8cec
    private bool CanUseGamepadPointInput()
    {
        InputController inputController = _gameManager.InputController;
        DialogModelView dialogsModel = _gameManager.ModelView.DialogsModel;
        if (_cameraTransitionsController.HasActiveTransition)
        {
            return false;
        }
        if (!inputController.Inited || !inputController.CanProcessExternalInput || !inputController.Gamepad.Ready)
        {
            return false;
        }
        if (inputController.InputModel.StateMachine.State != InputState.GlobalMap)
        {
            return false;
        }
        if (dialogsModel.BlockDpad || dialogsModel.IsChatShowed)
        {
            return false;
        }
        return dialogsModel.Dialogs == null || !dialogsModel.Dialogs.IsShown;
    }

    // PORTED_RVA: 0x44b88fc
    private bool MoveByGamepadStick()
    {
        if (!_isEnable || !CanUseGamepadPointInput() || _gameManager.InputController.IsPointerPressed)
        {
            return false;
        }
        Vector2 cameraPan = _gameManager.InputController.InputModel.CameraPan;
        if (cameraPan == Vector2.zero)
        {
            return false;
        }
        ResetDrag();
        _cameraPosition += GamepadMapNavigation.WorldDelta(Camera, cameraPan, Time.deltaTime, _gamepadSettings.MapPanSpeed);
        return true;
    }

    // PORTED_RVA: 0x44b8a2c
    private void ManualUpdateTargetZoom()
    {
        InputModel inputModel = _gameManager.InputController.InputModel;
        if (inputModel.CameraZoomIsGamepad && (!_isEnable || !CanUseGamepadPointInput()))
        {
            return;
        }
        float speed = inputModel.CameraZoomIsGamepad ? _gamepadSettings.MapZoomSpeed : _cameraParams.ZoomSpeedModifier;
        _targetZoomPosition = Mathf.Clamp01(_targetZoomPosition - inputModel.CameraZoom * speed * Time.deltaTime);
    }

    // PORTED_RVA: 0x44b8ae4
    private bool UpdateCameraZPosition()
    {
        float prevZoom = _currentZoomPosition;
        if (Mathf.Abs(prevZoom - _targetZoomPosition) >= 0.001f)
        {
            _currentZoomPosition = Mathf.Lerp(prevZoom, _targetZoomPosition, Time.deltaTime * _cameraParams.ZoomSpeedModifier);
        }
        else
        {
            _currentZoomPosition = _targetZoomPosition;
        }
        bool changed = !_isZoomStateInitialized || !Mathf.Approximately(_currentZoomPosition, prevZoom);
        _isZoomStateInitialized = true;
        float distance = Mathf.Lerp(_cameraParams.MinimumCameraDistance, _cameraParams.MaximumCameraDistance, Mathf.Clamp01(_currentZoomPosition));
        Camera.transform.localPosition = new Vector3(0f, 0f, -distance);
        if (changed)
        {
            ZoomChanged();
        }
        return changed;
    }

    // PORTED_RVA: 0x44b8c88
    private void UpdateFog()
    {
        _qualitySetterGlobalMap.SetFogDistanceScale(Mathf.Abs(Camera.transform.localPosition.z) / _cameraParams.FogDistance);
    }

    // PORTED_RVA: 0x44b8c68
    private void UpdateShadowDistance()
    {
        _qualitySetterGlobalMap.SetShadowDistanceByZoom(Mathf.Clamp01(_currentZoomPosition));
    }

    // PORTED_RVA: 0x44b85a8
    private bool MovedByMouse()
    {
        InputController inputController = _gameManager.InputController;
        InputModel inputModel = inputController.InputModel;
        int touchCount = Input.touchCount;
        Vector3 tapPosition = touchCount > 0 ? (Vector3)Input.GetTouch(0).position : Input.mousePosition;
        bool mouseButton = Input.GetMouseButton(0);
        bool anyFingerOverUI = TouchController.IsAnyFingerOverUIElement();
        if (touchCount >= 2)
        {
            ResetDrag();
            return false;
        }
        if (_isEnable && !_isDragged && mouseButton && !anyFingerOverUI && StartMovingToFinger(tapPosition))
        {
            return true;
        }
        if (_isDragged && !mouseButton)
        {
            _isDragged = false;
        }
        if (_isDragged && mouseButton)
        {
            MoveToFinger(tapPosition);
        }
        if (!inputModel.VirtualCursorMode
            && _gameManager.ModelView.DialogsModel.Dialogs != null
            && !_gameManager.ModelView.DialogsModel.Dialogs.IsShown
            && inputController.Inited
            && inputModel.MainDpadAxesEventSource.AxesActivated)
        {
            Vector2 axesState = inputModel.MainDpadAxesEventSource.AxesState;
            _inputAxisVelocity = Vector3.Lerp(_inputAxisVelocity, new Vector3(axesState.x, 0f, axesState.y), Time.deltaTime * 10f);
            _target.position += _inputAxisVelocity;
            _cameraPosition = _target.position;
            ClampCameraPosition();
            return false;
        }
        _inputAxisVelocity = Vector3.zero;
        return false;
    }

    // PORTED_RVA: 0x44b8e14
    private void ResetDrag()
    {
        _velocity = Vector3.zero;
        _isDragged = false;
        _inputAxisVelocity = Vector3.zero;
    }

    // PORTED_RVA: 0x44b9054
    private bool IsPointerOverUIObject(int touchIndex)
    {
        Touch touch = Input.touches[touchIndex];
        return EventSystem.current != null && !EventSystem.current.IsPointerOverGameObject(touch.fingerId);
    }

    // PORTED_RVA: 0x44b8e84
    private bool StartMovingToFinger(Vector3 tapPosition)
    {
        _isDragged = true;
        _ray = Camera.ScreenPointToRay(tapPosition);
        bool hit = Collider.Raycast(_ray, out _hit, 200f);
        if (hit)
        {
            _startPos = _hit.point;
        }
        return hit;
    }

    // PORTED_RVA: 0x44b8f24
    private void MoveToFinger(Vector3 tapPosition)
    {
        Vector3 prevPos = _target.position;
        _ray = Camera.ScreenPointToRay(tapPosition);
        if (Collider.Raycast(_ray, out _hit, 200f))
        {
            _cameraPosition = _target.position + _startPos - _hit.point;
            ClampCameraPosition();
        }
        _velocity = _target.position - prevPos;
    }

    // PORTED_RVA: 0x44b8014
    private void ClampCameraPosition()
    {
        float t = Mathf.Clamp01(_targetZoomPosition);
        float minX = Mathf.Lerp(_cameraParams.MinZoomClamp.X.Min, _cameraParams.MaxZoomClamp.X.Min, t);
        float maxX = Mathf.Lerp(_cameraParams.MinZoomClamp.X.Max, _cameraParams.MaxZoomClamp.X.Max, t);
        float minZ = Mathf.Lerp(_cameraParams.MinZoomClamp.Y.Min, _cameraParams.MaxZoomClamp.Y.Min, t);
        float maxZ = Mathf.Lerp(_cameraParams.MinZoomClamp.Y.Max, _cameraParams.MaxZoomClamp.Y.Max, t);
        _cameraPosition.y = 0f;
        _cameraPosition.x = Mathf.Clamp(_cameraPosition.x, minX, maxX);
        _cameraPosition.z = Mathf.Clamp(_cameraPosition.z, minZ, maxZ);
        _target.position = _cameraPosition;
    }

    // PORTED_RVA: 0x44b9188
    public void Dispose()
    {
        if (!_isInited)
        {
            return;
        }
        _isInited = false;
        _loadingCamera.DetachFromStack(Camera);
        _cameraTransitionsController.TransitionRun -= OnCameraTransitionRun;
        _cameraTransitionsController.TransitionBreak -= OnCameraTransitionBreak;
        _uiFrameModelView.OnDrawAll -= OnEnableUiFrame;
        _uiFrameModelView.OnDrawOnlyUpperUi -= OnDisableUiFrame;
    }

    // PORTED_RVA: 0x44b9328
    public CameraDrag()
    {
    }
}
