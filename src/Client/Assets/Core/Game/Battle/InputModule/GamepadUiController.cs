// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.GamepadUiController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public sealed class GamepadUiController : global::System.IDisposable
    {
        private enum Presentation
        {
            Hidden = 0,
            Hud = 1,
            Cursor = 2,
        }

        private readonly global::Assets.Core.Game.Battle.InputModule.InputController _owner;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.InputModule.EventsInfo _click;
        private global::Assets.Core.Game.Battle.Touch.CustomInputModule _module;
        private global::UnityEngine.GameObject _canvas;
        private global::UnityEngine.RectTransform _cursor;
        private global::UnityEngine.UI.Image _cursorImage;
        private global::UnityEngine.UI.Outline _cursorOutline;
        private bool _held;
        private global::UnityEngine.UI.Text _hudHint;
        private global::UnityEngine.RectTransform _hudHintRoot;
        private global::UnityEngine.Vector2 _hudHintPadding;
        private bool _hudHintLayoutValid;
        private bool _pressed;
        private bool _released;
        private global::Assets.Core.Game.Battle.InputModule.GamepadSettings _settings;
        private readonly global::Assets.Core.Game.Battle.InputModule.InputStateMachine _stateMachine;
        private global::Assets.Core.Game.Battle.InputModule.GamepadUiController.Presentation _presentation;
        private global::Assets.Core.Game.Battle.InputModule.GamepadUiController.Presentation _contextPresentation;
        private bool _hudContext;
        private bool _allowScroll;
        private bool _allowWorldClick;
        private bool _hudTextDirty;

        // PORTED_RVA: 0x4a9f3dc
        public bool Active { get; private set; }

        // PORTED_RVA: 0x4a9f3ec
        public global::UnityEngine.Vector2 Position { get; private set; }

        // PORTED_RVA: 0x4a9f3fc
        public global::UnityEngine.Vector2 MoveDirection { get; private set; }

        // PORTED_RVA: 0x4a9f40c
        public GamepadUiController(global::Assets.Core.Game.Battle.InputModule.InputController owner, global::Assets.Core.Manager.GameManager manager)
        {
            _hudTextDirty = true;
            _owner = owner;
            _manager = manager;
            _click = owner.InputModel.GeneralUI.PointerClick;
            _click.ButtonDownEventSource.Callback += OnDown;
            _click.ButtonUpEventSource.Callback += OnUp;
            _click.ButtonCanceledEventSource.Callback += OnCancel;
            _stateMachine = owner.InputModel.StateMachine;
            owner.InputModel.CursorModeAllowed = true;
            _stateMachine.Changed += OnInputStateChanged;
            owner.Gamepad.DeviceChanged += OnDeviceChanged;
            global::I2.Loc.LocalizationManager.OnLocalizeEvent += OnLocalize;
            OnInputStateChanged();
        }

        // PORTED_RVA: 0x4a9f794
        public void SetSettings(global::Assets.Core.Game.Battle.InputModule.GamepadSettings settings)
        {
            if (settings == null)
            {
                throw new global::System.ArgumentNullException("settings");
            }

            _settings = settings;
            _hudTextDirty = true;
            Cancel();
            if (_canvas != null)
            {
                _canvas.GetComponent<global::UnityEngine.Canvas>().sortingOrder = settings.CursorSortingOrder;
                _cursorImage.color = settings.CursorColor;
                _cursorOutline.effectColor = settings.CursorOutlineColor;
                _cursorOutline.effectDistance = settings.CursorOutlineDistance;
                _hudHintRoot.GetComponent<global::UnityEngine.UI.Image>().color = settings.HudHintBackground;
                _hudHint.color = settings.HudHintTextColor;
            }
        }

        // PORTED_RVA: 0x4a9fadc
        private void OnDown(global::UnityEngine.EventSystems.PointerEventData _)
        {
            if (Active)
            {
                _pressed = true;
                _held = true;
            }
        }

        // PORTED_RVA: 0x4a9faf4
        private void OnUp(global::UnityEngine.EventSystems.PointerEventData _)
        {
            _held = false;
            if (Active)
            {
                _released = true;
            }
        }

        // PORTED_RVA: 0x4a9fb0c
        private void OnCancel(global::UnityEngine.EventSystems.PointerEventData _)
        {
            Cancel();
        }

        // PORTED_RVA: 0x4a9f6f0
        private void OnInputStateChanged()
        {
            global::Assets.Core.Game.Battle.InputModule.InputState state = _stateMachine.State;
            _hudContext = state == global::Assets.Core.Game.Battle.InputModule.InputState.Battle ||
                          state == global::Assets.Core.Game.Battle.InputModule.InputState.Transport;
            _contextPresentation = _stateMachine.UsesCursor
                ? Presentation.Cursor
                : (_hudContext ? Presentation.Hud : Presentation.Hidden);
            _allowScroll = state != global::Assets.Core.Game.Battle.InputModule.InputState.GlobalMap &&
                           state != global::Assets.Core.Game.Battle.InputModule.InputState.Building;
            _allowWorldClick = state == global::Assets.Core.Game.Battle.InputModule.InputState.Building;
            _hudTextDirty = true;
            Cancel();
        }

        // PORTED_RVA: 0x4a9fb10
        private void OnDeviceChanged()
        {
            _hudTextDirty = true;
            Cancel();
        }

        // PORTED_RVA: 0x4a9fb1c
        private void OnLocalize()
        {
            _hudTextDirty = true;
        }

        // PORTED_RVA: 0x4a9fb28
        public void Update()
        {
            if (_settings == null)
            {
                return;
            }

            bool activated = RefreshPresentation();
            if (_presentation == Presentation.Hidden)
            {
                return;
            }

            UpdateHudHint();
            if (!Active)
            {
                return;
            }

            if (!activated)
            {
                MovePointer();
            }

            global::UnityEngine.Vector2 scroll = _allowScroll ? _owner.InputModel.CursorScroll : global::UnityEngine.Vector2.zero;
            _module.SetGamepadPointer(Position, _pressed, _released, scroll * (_settings.ScrollSpeed * global::UnityEngine.Time.unscaledDeltaTime));
            _pressed = false;
            _released = false;
        }

        // PORTED_RVA: 0x4a9fca0
        private bool RefreshPresentation()
        {
            Presentation target;
            if (!_owner.CanProcessExternalInput || !_owner.Gamepad.Ready || _owner.IsTouching)
            {
                target = Presentation.Hidden;
            }
            else if (_contextPresentation == Presentation.Hud && !_manager.IsSceneInited)
            {
                target = Presentation.Hidden;
            }
            else
            {
                target = _contextPresentation;
            }

            if (target == _presentation)
            {
                if (target == Presentation.Hidden)
                {
                    return false;
                }

                if (_canvas != null && _canvas.activeSelf && (target != Presentation.Cursor || _module != null))
                {
                    return false;
                }
            }

            Cancel();
            if (target == Presentation.Hidden)
            {
                return false;
            }

            if (target == Presentation.Cursor && !FindInputModule())
            {
                return false;
            }

            if (_canvas == null)
            {
                CreateCursor();
            }

            _presentation = target;
            Active = target == Presentation.Cursor;
            if (target == Presentation.Cursor)
            {
                Position = new global::UnityEngine.Vector2(global::UnityEngine.Screen.width / 2f, global::UnityEngine.Screen.height / 2f);
                _cursor.position = Position;
            }

            _cursor.gameObject.SetActive(Active);
            _canvas.SetActive(true);
            _owner.InputModel.SetVirtualCursorMode(Active);
            return Active;
        }

        // PORTED_RVA: 0x4aa0418
        private bool FindInputModule()
        {
            if (_module == null)
            {
                _module = global::UnityEngine.Object.FindFirstObjectByType<global::Assets.Core.Game.Battle.Touch.CustomInputModule>();
                if (_module == null)
                {
                    return false;
                }

                _module.GamepadWorldClicked += OnWorldClicked;
            }

            return true;
        }

        // PORTED_RVA: 0x4aa02e4
        private void MovePointer()
        {
            MoveDirection = _owner.InputModel.CursorMove;
            float speed = _settings.CursorSpeed * global::System.Math.Min(global::UnityEngine.Screen.width, global::UnityEngine.Screen.height);
            Position += MoveDirection * (speed * global::UnityEngine.Time.unscaledDeltaTime);
            global::UnityEngine.Rect safe = global::UnityEngine.Screen.safeArea;
            Position = new global::UnityEngine.Vector2(
                global::UnityEngine.Mathf.Clamp(Position.x, safe.xMin, safe.xMax),
                global::UnityEngine.Mathf.Clamp(Position.y, safe.yMin, safe.yMax));
            _cursor.position = Position;
            UpdateCursorAppearance();
        }

        // PORTED_RVA: 0x4aa0fe0
        private void OnWorldClicked(global::UnityEngine.Vector2 position)
        {
            if (Active && _owner.CanProcessExternalInput && _owner.Gamepad.Ready && _allowWorldClick)
            {
                global::Assets.Core.Game.Battle.Touch.TouchController.SimpleTap(
                    global::Assets.Core.Game.Battle.Touch.CustomInputModule.GamepadPointerId,
                    position);
            }
        }

        // PORTED_RVA: 0x4aa0548
        private void CreateCursor()
        {
            _canvas = new global::UnityEngine.GameObject(
                "Gamepad cursor",
                typeof(global::UnityEngine.RectTransform),
                typeof(global::UnityEngine.Canvas));
            var canvas = _canvas.GetComponent<global::UnityEngine.Canvas>();
            canvas.renderMode = global::UnityEngine.RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = _settings.CursorSortingOrder;

            var pointerGo = new global::UnityEngine.GameObject(
                "Pointer",
                typeof(global::UnityEngine.RectTransform),
                typeof(global::UnityEngine.UI.Image),
                typeof(global::UnityEngine.UI.Outline));
            pointerGo.transform.SetParent(_canvas.transform, false);
            _cursor = (global::UnityEngine.RectTransform)pointerGo.transform;
            _cursorImage = pointerGo.GetComponent<global::UnityEngine.UI.Image>();
            _cursorImage.raycastTarget = false;
            _cursorImage.preserveAspect = true;
            _cursorImage.color = _settings.CursorColor;
            _cursorOutline = pointerGo.GetComponent<global::UnityEngine.UI.Outline>();
            _cursorOutline.effectColor = _settings.CursorOutlineColor;
            _cursorOutline.effectDistance = _settings.CursorOutlineDistance;
            UpdateCursorAppearance();

            var hudGo = new global::UnityEngine.GameObject(
                "HUD cursor help",
                typeof(global::UnityEngine.RectTransform),
                typeof(global::UnityEngine.UI.Image));
            hudGo.transform.SetParent(_canvas.transform, false);
            _hudHintRoot = (global::UnityEngine.RectTransform)hudGo.transform;
            _hudHintLayoutValid = false;
            _hudTextDirty = true;
            var hudBg = hudGo.GetComponent<global::UnityEngine.UI.Image>();
            hudBg.color = _settings.HudHintBackground;
            hudBg.raycastTarget = false;

            var labelGo = new global::UnityEngine.GameObject(
                "Label",
                typeof(global::UnityEngine.RectTransform),
                typeof(global::UnityEngine.UI.Text));
            labelGo.transform.SetParent(hudGo.transform, false);
            var labelRt = (global::UnityEngine.RectTransform)labelGo.transform;
            labelRt.anchorMin = global::UnityEngine.Vector2.zero;
            labelRt.anchorMax = global::UnityEngine.Vector2.one;
            labelRt.offsetMin = global::UnityEngine.Vector2.zero;
            labelRt.offsetMax = global::UnityEngine.Vector2.zero;
            _hudHint = labelGo.GetComponent<global::UnityEngine.UI.Text>();
            _hudHint.font = global::UnityEngine.Resources.GetBuiltinResource<global::UnityEngine.Font>("LegacyRuntime.ttf");
            _hudHint.color = _settings.HudHintTextColor;
            _hudHint.alignment = global::UnityEngine.TextAnchor.MiddleCenter;
            _hudHint.raycastTarget = false;

            global::UnityEngine.Object.DontDestroyOnLoad(_canvas);
        }

        // PORTED_RVA: 0x4a9feec
        private void UpdateHudHint()
        {
            bool show = _hudContext && _manager != null && _manager.IsSceneInited && _owner.IsShortcutsEnabled;
            if (_hudHintRoot.gameObject.activeSelf != show)
            {
                _hudHintRoot.gameObject.SetActive(show);
            }

            if (!show)
            {
                return;
            }

            if (_hudTextDirty)
            {
                bool playStation = _owner.Gamepad.Device is global::UnityEngine.InputSystem.DualShock.DualShockGamepad;
                _hudHint.text = _settings.GetHudHint(playStation, _stateMachine.ManualCursor);
                _hudTextDirty = false;
                _hudHintLayoutValid = false;
            }

            int fontSize = global::UnityEngine.Mathf.Clamp(
                global::UnityEngine.Mathf.RoundToInt(_settings.HudHintFontScreenRatio * global::UnityEngine.Screen.height),
                _settings.HudHintMinFontSize,
                _settings.HudHintMaxFontSize);

            if (!_hudHintLayoutValid || _hudHint.fontSize != fontSize || _hudHintPadding != _settings.HudHintPadding)
            {
                _hudHint.fontSize = fontSize;
                _hudHintPadding = _settings.HudHintPadding;
                _hudHintRoot.sizeDelta = new global::UnityEngine.Vector2(_hudHint.preferredWidth + _hudHintPadding.x, _hudHintPadding.y + fontSize);
                _hudHintLayoutValid = true;
            }

            global::UnityEngine.Rect safe = global::UnityEngine.Screen.safeArea;
            int shortSide = global::System.Math.Min(global::UnityEngine.Screen.width, global::UnityEngine.Screen.height);
            _hudHintRoot.position = new global::UnityEngine.Vector3(
                safe.x + safe.width * 0.5f,
                safe.y + _settings.HudHintBottomScreenRatio * shortSide,
                0f);
        }

        // PORTED_RVA: 0x4aa0eec
        private void UpdateCursorAppearance()
        {
            _cursorImage.sprite = _settings.CursorIcon;
            _cursorOutline.enabled = _cursorImage.sprite == null;
            _cursor.pivot = _settings.CursorHotspot;
            _cursor.sizeDelta = _settings.CursorSize * (_held ? _settings.CursorPressedScale : 1f);
        }

        // PORTED_RVA: 0x4a9f988
        public void Cancel()
        {
            _presentation = Presentation.Hidden;
            Active = false;
            _pressed = false;
            _released = false;
            _held = false;
            MoveDirection = global::UnityEngine.Vector2.zero;
            if (_cursor != null)
            {
                UpdateCursorAppearance();
            }

            if (_module != null)
            {
                _module.CancelGamepadPointer();
            }

            _owner.InputModel.SetVirtualCursorMode(false);
            if (_canvas != null)
            {
                _canvas.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4aa10f8
        public void Dispose()
        {
            Cancel();
            _stateMachine.Changed -= OnInputStateChanged;
            _owner.Gamepad.DeviceChanged -= OnDeviceChanged;
            global::I2.Loc.LocalizationManager.OnLocalizeEvent -= OnLocalize;
            _click.ButtonDownEventSource.Callback -= OnDown;
            _click.ButtonUpEventSource.Callback -= OnUp;
            _click.ButtonCanceledEventSource.Callback -= OnCancel;
            if (_module != null)
            {
                _module.GamepadWorldClicked -= OnWorldClicked;
            }

            if (_canvas != null)
            {
                global::UnityEngine.Object.Destroy(_canvas);
            }
        }
    }
}
