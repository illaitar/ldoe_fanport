// PORTED_CLASS: Assets.Core.Game.Battle.Touch.CustomInputModule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Touch
{
    [AddComponentMenu("Event/CustomInputModule")]
    public class CustomInputModule : PointerInputModule
    {
        [Obsolete("Mode is no longer needed on input module as it handles both mouse and keyboard simultaneously.", false)]
        public enum InputMode
        {
            Mouse = 0,
            Buttons = 1,
        }

        public const int GamepadPointerId = -100;
        private bool _gamepadWorldPress;
        private Vector2 _gamepadWorldPressPosition;
        private bool _gamepadPointerActive;
        private bool _gamepadPressed;
        private bool _gamepadReleased;
        private bool _processingGamepadPointer;
        private bool _cancelGamepadPointer;
        private Vector2 _gamepadPosition;
        private Vector2 _gamepadScroll;
        private float m_PrevActionTime;
        private Vector2 m_LastMoveVector;
        private int m_ConsecutiveMoveCount;
        private Vector2 m_LastMousePosition;
        private Vector2 m_MousePosition;
        private GameObject m_CurrentFocusedGameObject;
        private PointerEventData m_InputPointerEvent;
        private readonly InputTouchesKeeper _inputTouchesKeeper;
        [SerializeField]
        private string m_HorizontalAxis;
        [SerializeField]
        private string m_VerticalAxis;
        [SerializeField]
        private string m_SubmitButton;
        [SerializeField]
        private string m_CancelButton;
        [SerializeField]
        private float m_InputActionsPerSecond;
        [SerializeField]
        private float m_RepeatDelay;
        [FormerlySerializedAs("m_AllowActivationOnMobileDevice")]
        [SerializeField]
        private bool m_ForceModuleActive;

        // PORTED_RVA: 0x4a6a478
        public event Action<Vector2> GamepadWorldClicked;

        // PORTED_RVA: 0x4a6b900
        [Obsolete("Mode is no longer needed on input module as it handles both mouse and keyboard simultaneously.", false)]
        public InputMode inputMode
        {
            get => InputMode.Mouse;
        }

        // PORTED_RVA: 0x4a6b908
        [Obsolete("allowActivationOnMobileDevice has been deprecated. Use forceModuleActive instead (UnityUpgradable) -> forceModuleActive")]
        public bool allowActivationOnMobileDevice
        {
            get => m_ForceModuleActive;
            set => m_ForceModuleActive = value;
        }

        // PORTED_RVA: 0x4a6b918
        public bool forceModuleActive
        {
            get => m_ForceModuleActive;
            set => m_ForceModuleActive = value;
        }

        // PORTED_RVA: 0x4a6b928
        public float inputActionsPerSecond
        {
            get => m_InputActionsPerSecond;
            set => m_InputActionsPerSecond = value;
        }

        // PORTED_RVA: 0x4a6b938
        public float repeatDelay
        {
            get => m_RepeatDelay;
            set => m_RepeatDelay = value;
        }

        // PORTED_RVA: 0x4a6b948
        public string horizontalAxis
        {
            get => m_HorizontalAxis;
            set => m_HorizontalAxis = value;
        }

        // PORTED_RVA: 0x4a6b958
        public string verticalAxis
        {
            get => m_VerticalAxis;
            set => m_VerticalAxis = value;
        }

        // PORTED_RVA: 0x4a6b968
        public string submitButton
        {
            get => m_SubmitButton;
            set => m_SubmitButton = value;
        }

        // PORTED_RVA: 0x4a6b978
        public string cancelButton
        {
            get => m_CancelButton;
            set => m_CancelButton = value;
        }

        // PORTED_RVA: 0x4a6d1f8
        private bool ManagedInput
        {
            get => GameManager.Instance != null && GameManager.Instance.InputController != null && GameManager.Instance.InputController.Inited;
        }

        // PORTED_RVA: 0x4a6c5f8
        private bool AllowKeyboardNavigation
        {
            get => !ManagedInput || (GameManager.Instance.InputController.CanProcessKeyboardInput && !GameManager.Instance.InputController.GamepadUi.Active);
        }

        // PORTED_RVA: 0x4a6a5d8
        public void SetGamepadPointer(Vector2 position, bool pressed, bool released, Vector2 scroll)
        {
            _gamepadPosition = position;
            _gamepadPointerActive = true;
            _gamepadScroll = scroll;
            _gamepadPressed |= pressed;
            _gamepadReleased |= released;
        }

        // PORTED_RVA: 0x4a6a604
        public void CancelGamepadPointer()
        {
            _gamepadPointerActive = false;
            _gamepadPressed = false;
            _gamepadWorldPress = false;
            _gamepadReleased = false;
            if (_processingGamepadPointer)
            {
                _cancelGamepadPointer = true;
                return;
            }
            var pointer = GetLastPointerEventData(GamepadPointerId);
            if (pointer != null)
            {
                CancelPointer(pointer);
                RemovePointerData(pointer);
            }
        }

        // PORTED_RVA: 0x4a6a674
        private void CancelPointer(PointerEventData pointer)
        {
            var canceled = new InputCanceledPointerEventData(eventSystem);
            canceled.pointerId = pointer.pointerId;
            canceled.position = pointer.position;
            canceled.button = pointer.button;
            canceled.pointerPressRaycast = pointer.pointerPressRaycast;
            canceled.pointerCurrentRaycast = pointer.pointerCurrentRaycast;
            pointer.eligibleForClick = false;
            ExecuteEvents.Execute(pointer.pointerPress, canceled, ExecuteEvents.pointerUpHandler);
            if (pointer.pointerDrag != null && pointer.dragging)
            {
                ExecuteEvents.Execute(pointer.pointerDrag, canceled, ExecuteEvents.endDragHandler);
            }
            pointer.pointerPress = null;
            pointer.rawPointerPress = null;
            pointer.pointerDrag = null;
            pointer.dragging = false;
            HandlePointerExitAndEnter(pointer, null);
        }

        // PORTED_RVA: 0x4a6a8dc
        private void ProcessGamepadPointer()
        {
            if (!_gamepadPointerActive)
            {
                return;
            }
            _processingGamepadPointer = true;
            try
            {
                bool created = GetPointerData(GamepadPointerId, out var pointerEvent, true);
                Vector2 prevPosition = created ? _gamepadPosition : pointerEvent.position;
                pointerEvent.Reset();
                pointerEvent.button = PointerEventData.InputButton.Left;
                pointerEvent.position = _gamepadPosition;
                pointerEvent.delta = _gamepadPosition - prevPosition;
                pointerEvent.scrollDelta = _gamepadScroll;
                eventSystem.RaycastAll(pointerEvent, m_RaycastResultCache);
                pointerEvent.pointerCurrentRaycast = FindFirstRaycast(m_RaycastResultCache);
                foreach (var result in m_RaycastResultCache)
                {
                    if (result.gameObject != null && result.module is GraphicRaycaster)
                    {
                        pointerEvent.pointerCurrentRaycast = result;
                        break;
                    }
                }
                m_RaycastResultCache.Clear();
                if (_gamepadPressed)
                {
                    _gamepadWorldPress = pointerEvent.pointerCurrentRaycast.gameObject == null;
                    _gamepadWorldPressPosition = pointerEvent.position;
                }
                if (pointerEvent.pointerCurrentRaycast.gameObject != null)
                {
                    _gamepadWorldPress = false;
                }
                else
                {
                    float sqrMag = (pointerEvent.position - _gamepadWorldPressPosition).sqrMagnitude;
                    if (sqrMag > 0f)
                    {
                        int threshold = eventSystem.pixelDragThreshold;
                        if (sqrMag >= (float)(threshold * threshold))
                        {
                            _gamepadWorldPress = false;
                        }
                    }
                }
                bool worldClick = false;
                if (_gamepadReleased)
                {
                    worldClick = _gamepadWorldPress;
                    _gamepadWorldPress = false;
                }
                ProcessTouchPress(pointerEvent, _gamepadPressed, _gamepadReleased);
                if (!_cancelGamepadPointer)
                {
                    ProcessMove(pointerEvent);
                    ProcessDrag(pointerEvent);
                    if (worldClick && _gamepadPointerActive)
                    {
                        GamepadWorldClicked?.Invoke(pointerEvent.position);
                    }
                    if (_gamepadScroll.sqrMagnitude > 0f)
                    {
                        ExecuteEvents.ExecuteHierarchy(pointerEvent.pointerCurrentRaycast.gameObject, pointerEvent, ExecuteEvents.scrollHandler);
                    }
                }
                _gamepadPressed = false;
                _gamepadReleased = false;
                _gamepadScroll = Vector2.zero;
            }
            finally
            {
                _processingGamepadPointer = false;
                if (_cancelGamepadPointer)
                {
                    _cancelGamepadPointer = false;
                    CancelGamepadPointer();
                }
            }
        }

        // PORTED_RVA: 0x4a6b70c
        protected CustomInputModule()
        {
            _inputTouchesKeeper = new InputTouchesKeeper();
            m_HorizontalAxis = "Horizontal";
            m_VerticalAxis = "Vertical";
            m_SubmitButton = "Submit";
            m_CancelButton = "Cancel";
            m_InputActionsPerSecond = 10f;
            m_RepeatDelay = 0.5f;
        }

        // PORTED_RVA: 0x4a6b988
        private bool ShouldIgnoreEventsOnNoFocus()
        {
            OperatingSystemFamily family = SystemInfo.operatingSystemFamily;
            return family == OperatingSystemFamily.MacOSX || family == OperatingSystemFamily.Windows || family == OperatingSystemFamily.Linux;
        }

        // PORTED_RVA: 0x4a6b9a8
        public override void UpdateModule()
        {
            if (!eventSystem.isFocused && ShouldIgnoreEventsOnNoFocus())
            {
                CancelGamepadPointer();
                if (m_InputPointerEvent != null)
                {
                    CancelPointer(m_InputPointerEvent);
                }
                m_InputPointerEvent = null;
                return;
            }
            m_LastMousePosition = m_MousePosition;
            m_MousePosition = input.mousePosition;
        }

        // PORTED_RVA: 0x4a6ba48
        private void ReleaseMouse(PointerEventData pointerEvent, GameObject currentOverGo)
        {
            ExecuteEvents.Execute(pointerEvent.pointerPress, pointerEvent, ExecuteEvents.pointerUpHandler);
            var clickHandler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);
            if (pointerEvent.pointerPress == clickHandler && pointerEvent.eligibleForClick)
            {
                ExecuteEvents.Execute(pointerEvent.pointerPress, pointerEvent, ExecuteEvents.pointerClickHandler);
            }
            if (pointerEvent.pointerDrag != null && pointerEvent.dragging)
            {
                ExecuteEvents.ExecuteHierarchy(currentOverGo, pointerEvent, ExecuteEvents.dropHandler);
            }
            pointerEvent.eligibleForClick = false;
            pointerEvent.pointerPress = null;
            pointerEvent.rawPointerPress = null;
            if (pointerEvent.pointerDrag != null && pointerEvent.dragging)
            {
                ExecuteEvents.Execute(pointerEvent.pointerDrag, pointerEvent, ExecuteEvents.endDragHandler);
            }
            pointerEvent.dragging = false;
            pointerEvent.pointerDrag = null;
            if (currentOverGo != pointerEvent.pointerEnter)
            {
                HandlePointerExitAndEnter(pointerEvent, null);
                HandlePointerExitAndEnter(pointerEvent, currentOverGo);
            }
            m_InputPointerEvent = pointerEvent;
        }

        // PORTED_RVA: 0x4a6bde4
        public override bool IsModuleSupported()
        {
            return m_ForceModuleActive || input.mousePresent || input.touchSupported;
        }

        // PORTED_RVA: 0x4a6be48
        public override bool ShouldActivateModule()
        {
            if (!base.ShouldActivateModule())
            {
                return false;
            }
            bool activate = m_ForceModuleActive;
            activate |= input.GetButtonDown(m_SubmitButton);
            activate |= input.GetButtonDown(m_CancelButton);
            activate |= !Mathf.Approximately(input.GetAxisRaw(m_HorizontalAxis), 0f);
            activate |= !Mathf.Approximately(input.GetAxisRaw(m_VerticalAxis), 0f);
            activate |= (m_MousePosition - m_LastMousePosition).sqrMagnitude > 0f;
            activate |= input.GetMouseButtonDown(0);
            if (input.touchCount > 0)
            {
                activate = true;
            }
            return activate;
        }

        // PORTED_RVA: 0x4a6c094
        public override void ActivateModule()
        {
            if (!eventSystem.isFocused && ShouldIgnoreEventsOnNoFocus())
            {
                return;
            }
            base.ActivateModule();
            m_MousePosition = input.mousePosition;
            m_LastMousePosition = input.mousePosition;
            var toSelect = eventSystem.currentSelectedGameObject;
            if (toSelect == null)
            {
                toSelect = eventSystem.firstSelectedGameObject;
            }
            eventSystem.SetSelectedGameObject(toSelect, GetBaseEventData());
        }

        // PORTED_RVA: 0x4a6c1c0
        public override void DeactivateModule()
        {
            CancelGamepadPointer();
            base.DeactivateModule();
            ClearSelection();
        }

        // PORTED_RVA: 0x4a6c1e8
        public override void Process()
        {
            if (!eventSystem.isFocused && ShouldIgnoreEventsOnNoFocus())
            {
                return;
            }
            bool usedEvent = SendUpdateEventToSelectedObject();
            if (!ProcessTouchEvents() && input.mousePresent)
            {
                ProcessMouseEvent();
            }
            if (input.touchCount > 0)
            {
                CancelGamepadPointer();
            }
            else
            {
                ProcessGamepadPointer();
            }
            if (eventSystem.sendNavigationEvents && !usedEvent && AllowKeyboardNavigation)
            {
                if (!SendMoveEventToSelectedObject())
                {
                    SendSubmitEventToSelectedObject();
                }
            }
        }

        // PORTED_RVA: 0x4a6c430
        private bool ProcessTouchEvents()
        {
            var touches = _inputTouchesKeeper.GetTouchList(input);
            for (int i = 0; i < touches.Count; i++)
            {
                UnityEngine.Touch touch = touches[i];
                if (touch.type == TouchType.Indirect)
                {
                    continue;
                }
                var pointer = GetTouchPointerEventData(touch, out bool pressed, out bool released);
                if (touch.phase == UnityEngine.TouchPhase.Canceled)
                {
                    CancelPointer(pointer);
                }
                else
                {
                    ProcessTouchPress(pointer, pressed, released);
                }
                if (!released)
                {
                    ProcessMove(pointer);
                    ProcessDrag(pointer);
                }
                else
                {
                    RemovePointerData(pointer);
                }
            }
            return touches.Count > 0;
        }

        // PORTED_RVA: 0x4a6afd8
        protected void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released)
        {
            var currentOverGo = pointerEvent.pointerCurrentRaycast.gameObject;
            if (pressed)
            {
                pointerEvent.eligibleForClick = true;
                pointerEvent.delta = Vector2.zero;
                pointerEvent.dragging = false;
                pointerEvent.useDragThreshold = true;
                pointerEvent.pressPosition = pointerEvent.position;
                pointerEvent.pointerPressRaycast = pointerEvent.pointerCurrentRaycast;
                DeselectIfSelectionChanged(currentOverGo, pointerEvent);
                if (pointerEvent.pointerEnter != currentOverGo)
                {
                    HandlePointerExitAndEnter(pointerEvent, currentOverGo);
                    pointerEvent.pointerEnter = currentOverGo;
                }
                var newPressed = ExecuteEvents.ExecuteHierarchy(currentOverGo, pointerEvent, ExecuteEvents.pointerDownHandler);
                if (newPressed == null)
                {
                    newPressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);
                }
                float time = Time.unscaledTime;
                if (newPressed == pointerEvent.lastPress)
                {
                    float diffTime = time - pointerEvent.clickTime;
                    if (diffTime < 0.3f)
                    {
                        pointerEvent.clickCount++;
                    }
                    else
                    {
                        pointerEvent.clickCount = 1;
                    }
                    pointerEvent.clickTime = time;
                }
                else
                {
                    pointerEvent.clickCount = 1;
                }
                pointerEvent.pointerPress = newPressed;
                pointerEvent.rawPointerPress = currentOverGo;
                pointerEvent.clickTime = time;
                pointerEvent.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(currentOverGo);
                if (pointerEvent.pointerDrag != null)
                {
                    ExecuteEvents.Execute(pointerEvent.pointerDrag, pointerEvent, ExecuteEvents.initializePotentialDrag);
                }
                m_InputPointerEvent = pointerEvent;
            }
            if (released)
            {
                ExecuteEvents.Execute(pointerEvent.pointerPress, pointerEvent, ExecuteEvents.pointerUpHandler);
                var clickHandler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);
                if (pointerEvent.pointerPress == clickHandler && pointerEvent.eligibleForClick)
                {
                    ExecuteEvents.Execute(pointerEvent.pointerPress, pointerEvent, ExecuteEvents.pointerClickHandler);
                }
                if (pointerEvent.pointerDrag != null && pointerEvent.dragging)
                {
                    ExecuteEvents.ExecuteHierarchy(currentOverGo, pointerEvent, ExecuteEvents.dropHandler);
                }
                pointerEvent.eligibleForClick = false;
                pointerEvent.pointerPress = null;
                pointerEvent.rawPointerPress = null;
                if (pointerEvent.pointerDrag != null && pointerEvent.dragging)
                {
                    ExecuteEvents.Execute(pointerEvent.pointerDrag, pointerEvent, ExecuteEvents.endDragHandler);
                }
                pointerEvent.dragging = false;
                pointerEvent.pointerDrag = null;
                ExecuteEvents.ExecuteHierarchy(pointerEvent.pointerEnter, pointerEvent, ExecuteEvents.pointerExitHandler);
                pointerEvent.pointerEnter = null;
                m_InputPointerEvent = pointerEvent;
            }
        }

        // PORTED_RVA: 0x4a6d144
        public override bool IsPointerOverGameObject(int pointerId)
        {
            var lastPointer = GetLastPointerEventData(pointerId);
            if (lastPointer != null)
            {
                return lastPointer.pointerEnter != null || lastPointer.pointerCurrentRaycast.gameObject != null;
            }
            return false;
        }

        // PORTED_RVA: 0x4a6c91c
        protected bool SendSubmitEventToSelectedObject()
        {
            if (eventSystem.currentSelectedGameObject == null)
            {
                return false;
            }
            var data = GetBaseEventData();
            bool submitDown = ManagedInput ? (KeyDown(Key.Enter) || KeyDown(Key.NumpadEnter)) : input.GetButtonDown(m_SubmitButton);
            if (submitDown)
            {
                ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, data, ExecuteEvents.submitHandler);
            }
            bool cancelDown = ManagedInput ? KeyDown(Key.Backspace) : input.GetButtonDown(m_CancelButton);
            if (cancelDown)
            {
                ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, data, ExecuteEvents.cancelHandler);
            }
            return data.used;
        }

        // PORTED_RVA: 0x4a6d314
        private static bool KeyDown(Key key)
        {
            return Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;
        }

        // PORTED_RVA: 0x4a6d388
        private static bool KeyHeld(Key key)
        {
            return Keyboard.current != null && Keyboard.current[key].isPressed;
        }

        // PORTED_RVA: 0x4a6d3fc
        private Vector2 GetRawMoveVector()
        {
            if (ManagedInput)
            {
                float x = (KeyHeld(Key.RightArrow) ? 1 : 0) - (KeyHeld(Key.LeftArrow) ? 1 : 0);
                float y = (KeyHeld(Key.UpArrow) ? 1 : 0) - (KeyHeld(Key.DownArrow) ? 1 : 0);
                return new Vector2(x, y);
            }
            Vector2 move = Vector2.zero;
            move.x = input.GetAxisRaw(m_HorizontalAxis);
            move.y = input.GetAxisRaw(m_VerticalAxis);
            if (input.GetButtonDown(m_HorizontalAxis))
            {
                if (move.x < 0f)
                {
                    move.x = -1f;
                }
                if (move.x > 0f)
                {
                    move.x = 1f;
                }
            }
            if (input.GetButtonDown(m_VerticalAxis))
            {
                if (move.y < 0f)
                {
                    move.y = -1f;
                }
                if (move.y > 0f)
                {
                    move.y = 1f;
                }
            }
            return move;
        }

        // PORTED_RVA: 0x4a6c6b8
        protected bool SendMoveEventToSelectedObject()
        {
            float time = Time.unscaledTime;
            Vector2 movement = GetRawMoveVector();
            if (Mathf.Approximately(movement.x, 0f) && Mathf.Approximately(movement.y, 0f))
            {
                m_ConsecutiveMoveCount = 0;
                return false;
            }
            bool similarDir = Vector2.Dot(movement, m_LastMoveVector) > 0f;
            if (similarDir && m_ConsecutiveMoveCount == 1)
            {
                if (time <= m_PrevActionTime + m_RepeatDelay)
                {
                    return false;
                }
            }
            else if (time <= m_PrevActionTime + 1f / m_InputActionsPerSecond)
            {
                return false;
            }
            var axisEventData = GetAxisEventData(movement.x, movement.y, 0.6f);
            if (axisEventData.moveDir != MoveDirection.None)
            {
                ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, axisEventData, ExecuteEvents.moveHandler);
                if (!similarDir)
                {
                    m_ConsecutiveMoveCount = 0;
                }
                m_ConsecutiveMoveCount++;
                m_PrevActionTime = time;
                m_LastMoveVector = movement;
            }
            else
            {
                m_ConsecutiveMoveCount = 0;
            }
            return axisEventData.used;
        }

        // PORTED_RVA: 0x4a6c5f0
        protected void ProcessMouseEvent()
        {
            ProcessMouseEvent(0);
        }

        // PORTED_RVA: 0x4a6d82c
        [Obsolete("This method is no longer checked, overriding it with return true does nothing!")]
        protected virtual bool ForceAutoSelect()
        {
            return false;
        }

        // PORTED_RVA: 0x4a6d568
        protected void ProcessMouseEvent(int id)
        {
            var mouseData = GetMousePointerEventData(id);
            var leftButtonData = mouseData.GetButtonState(PointerEventData.InputButton.Left).eventData;
            m_CurrentFocusedGameObject = leftButtonData.buttonData.pointerCurrentRaycast.gameObject;
            ProcessMousePress(leftButtonData);
            ProcessMove(leftButtonData.buttonData);
            ProcessDrag(leftButtonData.buttonData);
            ProcessMousePress(mouseData.GetButtonState(PointerEventData.InputButton.Right).eventData);
            ProcessDrag(mouseData.GetButtonState(PointerEventData.InputButton.Right).eventData.buttonData);
            ProcessMousePress(mouseData.GetButtonState(PointerEventData.InputButton.Middle).eventData);
            ProcessDrag(mouseData.GetButtonState(PointerEventData.InputButton.Middle).eventData.buttonData);
            if (!Mathf.Approximately(leftButtonData.buttonData.scrollDelta.sqrMagnitude, 0f))
            {
                var scrollHandler = ExecuteEvents.GetEventHandler<IScrollHandler>(leftButtonData.buttonData.pointerCurrentRaycast.gameObject);
                ExecuteEvents.ExecuteHierarchy(scrollHandler, leftButtonData.buttonData, ExecuteEvents.scrollHandler);
            }
        }

        // PORTED_RVA: 0x4a6c2e8
        protected bool SendUpdateEventToSelectedObject()
        {
            if (eventSystem.currentSelectedGameObject == null)
            {
                return false;
            }
            var data = GetBaseEventData();
            ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, data, ExecuteEvents.updateSelectedHandler);
            return data.used;
        }

        // PORTED_RVA: 0x4a6d834
        protected void ProcessMousePress(MouseButtonEventData data)
        {
            var pointerEvent = data.buttonData;
            var currentOverGo = pointerEvent.pointerCurrentRaycast.gameObject;
            if (data.PressedThisFrame())
            {
                pointerEvent.eligibleForClick = true;
                pointerEvent.delta = Vector2.zero;
                pointerEvent.dragging = false;
                pointerEvent.useDragThreshold = true;
                pointerEvent.pressPosition = pointerEvent.position;
                pointerEvent.pointerPressRaycast = pointerEvent.pointerCurrentRaycast;
                DeselectIfSelectionChanged(currentOverGo, pointerEvent);
                var newPressed = ExecuteEvents.ExecuteHierarchy(currentOverGo, pointerEvent, ExecuteEvents.pointerDownHandler);
                if (newPressed == null)
                {
                    newPressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);
                }
                float time = Time.unscaledTime;
                if (newPressed == pointerEvent.lastPress)
                {
                    float diffTime = time - pointerEvent.clickTime;
                    if (diffTime < 0.3f)
                    {
                        pointerEvent.clickCount++;
                    }
                    else
                    {
                        pointerEvent.clickCount = 1;
                    }
                    pointerEvent.clickTime = time;
                }
                else
                {
                    pointerEvent.clickCount = 1;
                }
                pointerEvent.pointerPress = newPressed;
                pointerEvent.rawPointerPress = currentOverGo;
                pointerEvent.clickTime = time;
                pointerEvent.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(currentOverGo);
                if (pointerEvent.pointerDrag != null)
                {
                    ExecuteEvents.Execute(pointerEvent.pointerDrag, pointerEvent, ExecuteEvents.initializePotentialDrag);
                }
                m_InputPointerEvent = pointerEvent;
            }
            if (data.ReleasedThisFrame())
            {
                ReleaseMouse(pointerEvent, currentOverGo);
            }
        }

        // PORTED_RVA: 0x4a6dbe0
        protected GameObject GetCurrentFocusedGameObject()
        {
            return m_CurrentFocusedGameObject;
        }
    }
}
