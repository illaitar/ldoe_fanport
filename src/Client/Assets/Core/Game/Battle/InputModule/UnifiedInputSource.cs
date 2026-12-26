// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.UnifiedInputSource
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public sealed class UnifiedInputSource : global::System.IDisposable
    {
        public readonly global::Assets.Core.Game.Battle.InputModule.EventsInfo AnyNonUiActionEventsInfo = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
        internal readonly global::Assets.Core.Game.Battle.InputModule.ShortcutsManager ShortcutsManager;
        private readonly global::Assets.Core.Game.Battle.InputModule.PlayerInputControls _controls;
        private readonly global::Assets.Core.Game.Battle.InputModule.InputModel _model;
        private readonly global::Assets.Core.Game.Battle.InputModule.InputController _inputController;
        private readonly global::Assets.Core.Manager.GameManager _gameManager;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.InputActionRouter> _routers = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.InputActionRouter>();
        private readonly global::System.Collections.Generic.List<global::System.Action> _unsubscribeValues = new global::System.Collections.Generic.List<global::System.Action>();
        private readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.InputModule.InputSourceLink> _bindings = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.InputModule.InputSourceLink>();
        private readonly global::Assets.Core.Game.Battle.InputModule.PinchZoomController _pinchZoomController;

        // PORTED_RVA: 0x4a9a1bc
        public global::Assets.Core.Game.Battle.InputModule.InputStateMachine InputStateMachine => _model.StateMachine;

        // PORTED_RVA: 0x4a9a1d4
        public UnifiedInputSource(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls controls, global::Assets.Core.Game.Battle.InputModule.InputController inputController, global::Assets.Core.Manager.GameManager gameManager)
        {
            _controls = controls;
            _inputController = inputController;
            _gameManager = gameManager;
            _model = inputController.InputModel;
            _pinchZoomController = new global::Assets.Core.Game.Battle.InputModule.PinchZoomController(_model);
            _pinchZoomController.Activate();
            _model.StateMachine = new global::Assets.Core.Game.Battle.InputModule.InputStateMachine(controls, inputController, this);
            ShortcutsManager = new global::Assets.Core.Game.Battle.InputModule.ShortcutsManager(inputController, this, controls.asset.actionMaps.Count * 16);

            Bind(controls.Battle.Interact, _model.Battle.Interact, true);
            Bind(controls.Battle.Attack, _model.Battle.Attack, true);
            Bind(controls.Battle.WeaponPerk, _model.Battle.WeaponPerk, true);
            Bind(controls.Battle.QuickSlot1, _model.Battle.QuickSlot1, true);
            Bind(controls.Battle.QuickSlot2, _model.Battle.QuickSlot2, true);
            Bind(controls.Battle.SwitchTarget, _model.Battle.SwitchTarget, true);
            Bind(controls.Battle.Perk, _model.Battle.Perk, true);
            Bind(controls.Battle.MovementPerk, _model.Battle.MovementPerk, true);
            Bind(controls.Battle.Building, _model.Battle.Building, true);
            Bind(controls.Battle.LevelUpPerkChoice, _model.Battle.LevelUpPerkChoice, true);
            Bind(controls.Battle.SyncSpell1, _model.Battle.SyncSpell1, true);
            Bind(controls.Battle.SyncSpell2, _model.Battle.SyncSpell2, true);
            Bind(controls.Battle.SyncSpell3, _model.Battle.SyncSpell3, true);

            Bind(controls.Transport.SpeedLimit, _model.Transport.SpeedLimit, true);
            Bind(controls.Transport.Break, _model.Transport.Break, true);
            Bind(controls.Transport.SteerRight, _model.Transport.SteerRight, true);
            Bind(controls.Transport.SteerLeft, _model.Transport.SteerLeft, true);
            Bind(controls.Transport.Gas, _model.Transport.Gas, true);
            Bind(controls.Transport.Leave, _model.Transport.Leave, true);

            Bind(controls.GlobalMap.EnterLocation, _model.GlobalMap.EnterLocation, true);
            Bind(controls.GlobalMap.CenterOnPlayer, _model.GlobalMap.CenterOnPlayer, true);
            Bind(controls.GlobalMap.Quest1, _model.GlobalMap.Quest1, true);
            Bind(controls.GlobalMap.Quest2, _model.GlobalMap.Quest2, true);
            Bind(controls.GlobalMap.Quest3, _model.GlobalMap.Quest3, true);
            Bind(controls.GlobalMap.Quest4, _model.GlobalMap.Quest4, true);
            Bind(controls.GlobalMap.Quest5, _model.GlobalMap.Quest5, true);
            Bind(controls.GlobalMap.Quest6, _model.GlobalMap.Quest6, true);
            Bind(controls.GlobalMap.Quest7, _model.GlobalMap.Quest7, true);
            Bind(controls.GlobalMap.Quest8, _model.GlobalMap.Quest8, true);
            Bind(controls.GlobalMap.Quest9, _model.GlobalMap.Quest9, true);
            Bind(controls.GlobalMap.Quest10, _model.GlobalMap.Quest10, true);
            Bind(controls.GlobalMap.SwitchCharacter, _model.GlobalMap.SwitchCharacter, true);

            Bind(controls.Inventory.Split, _model.Inventory.Split, false);
            Bind(controls.Inventory.Delete, _model.Inventory.Delete, false);
            Bind(controls.Inventory.Use, _model.Inventory.Use, false);
            Bind(controls.Inventory.TakeAll, _model.Inventory.TakeAll, false);
            Bind(controls.Inventory.PutAll, _model.Inventory.PutAll, false);
            Bind(controls.Inventory.Merge, _model.Inventory.Merge, false);
            Bind(controls.Inventory.BackpackMerge, _model.Inventory.BackpackMerge, false);

            Bind(controls.Building.SwitchCategory, _model.Building.SwitchCategory, false);
            Bind(controls.Building.HideRoof, _model.Building.HideRoof, false);

            Bind(controls.General.Settings, _model.General.Settings, true);
            Bind(controls.General.Social, _model.General.Social, true);
            Bind(controls.General.Store, _model.General.Store, true);
            Bind(controls.General.Craft, _model.General.Craft, true);
            Bind(controls.General.Inventory, _model.General.Inventory, true);
            Bind(controls.General.Quests, _model.General.Quests, true);
            Bind(controls.General.Chat, _model.General.Chat, true);
            Bind(controls.General.Season, _model.General.Season, true);
            Bind(controls.General.OpenMenu, _model.General.OpenMenu, true);
            Bind(controls.General.ToggleCursor, _model.General.ToggleCursor, true);
            Bind(controls.General.TrophyRoad, _model.General.TrophyRoad, true);
            Bind(controls.General.EndGameShop, _model.General.EndGameShop, true);

            Bind(controls.GeneralUI.Back, _model.GeneralUI.Back, false);
            Bind(controls.GeneralUI.Submit, _model.GeneralUI.Submit, false);
            Bind(controls.GeneralUI.Cancel, _model.GeneralUI.Cancel, false);
            Bind(controls.GeneralUI.Tabulate, _model.GeneralUI.Tabulate, false);
            Bind(controls.GeneralUI.Up, _model.GeneralUI.Up, false);
            Bind(controls.GeneralUI.Down, _model.GeneralUI.Down, false);
            Bind(controls.GeneralUI.Left, _model.GeneralUI.Left, false);
            Bind(controls.GeneralUI.Right, _model.GeneralUI.Right, false);
            Bind(controls.GeneralUI.PointerClick, _model.GeneralUI.PointerClick, false);
            Bind(controls.GeneralUI.ToggleCursor, _model.GeneralUI.ToggleCursor, false);

            BindValue<global::UnityEngine.Vector2>(controls.General.Move, (value, control) =>
            {
                if (control?.device is global::UnityEngine.InputSystem.Gamepad &&
                    (_model.StateMachine.State == global::Assets.Core.Game.Battle.InputModule.InputState.Transport || _model.VirtualCursorMode))
                {
                    value = global::UnityEngine.Vector2.zero;
                }

                _model.SetDpadsAxesState(value);
            });

            BindValue<global::UnityEngine.Vector2>(controls.Battle.Aim, (value, _) =>
            {
                _model.QuickButtonDpadAxesEventSource.SetAxesState(value);
            });

            BindValue<global::UnityEngine.Vector2>(controls.GlobalMap.Pan, (value, _) =>
            {
                _model.CameraPan = value;
            });

            BindValue<global::UnityEngine.Vector2>(controls.GeneralUI.CursorMove, (value, _) =>
            {
                _model.CursorMove = value;
            });

            BindValue<global::UnityEngine.Vector2>(controls.GeneralUI.CursorScroll, (value, _) =>
            {
                _model.CursorScroll = value;
            });

            BindValue<float>(controls.GlobalMap.Zoom, (value, control) =>
            {
                _model.CameraZoom = value;
                _model.CameraZoomIsGamepad = control?.device is global::UnityEngine.InputSystem.Gamepad;
                if (!_pinchZoomController.IsPinching)
                {
                    _model.SetZoomScrollDelta(value, _model.CameraZoomIsGamepad);
                }
            });

            _model.General.OpenMenu.ButtonDownEventSource.Callback += OnOpenMenu;
            _model.General.ToggleCursor.ButtonDownEventSource.Callback += OnToggleCursor;
            _model.GeneralUI.ToggleCursor.ButtonDownEventSource.Callback += OnToggleCursor;
            _model.GeneralUI.Back.ButtonDownEventSource.Callback += OnBack;
            _model.General.Settings.ButtonDownEventSource.Callback += OnMobileBack;
        }

        // PORTED_RVA: 0x4a9bd14
        private void Bind(global::UnityEngine.InputSystem.InputAction action, global::Assets.Core.Game.Battle.InputModule.EventsInfo signal, bool gameplay)
        {
            string signalId = action.actionMap.name + "/" + action.name;
            bool nativeBack = action == _controls.General.Settings || action == _controls.GeneralUI.Back;
            _bindings.Add(signalId, new global::Assets.Core.Game.Battle.InputModule.InputSourceLink(signalId, "<Key tip>", signal));
            _routers.Add(new global::Assets.Core.Game.Battle.InputModule.InputActionRouter(
                action,
                signal,
                gameplay ? AnyNonUiActionEventsInfo : null,
                control => IsAcceptableSignal(control, signalId, nativeBack)));
        }

        // PORTED_RVA: 0x4a9bfe8
        private bool IsAcceptableSignal(global::UnityEngine.InputSystem.InputControl control, string signalId, bool nativeBack)
        {
            if (control?.device is global::UnityEngine.InputSystem.Gamepad)
            {
                if (!_inputController.Gamepad.CanRead(control))
                {
                    return false;
                }

                bool isSyncScene = _gameManager != null && _gameManager.IsSyncScene;
                if (signalId == "Battle/SyncSpell1" || signalId == "Battle/SyncSpell2" || signalId == "Battle/SyncSpell3")
                {
                    return isSyncScene;
                }

                if (signalId == "General/Store" || signalId == "General/Season" || signalId == "General/TrophyRoad" || signalId == "General/EndGameShop")
                {
                    return !isSyncScene;
                }

                return true;
            }

            if (nativeBack)
            {
                return true;
            }

            return TrackKeyboardUse(control, _inputController.IsKeyboardInputEnabled);
        }

        // PORTED_RVA: 0x4a9c3fc
        private bool CanRead(global::UnityEngine.InputSystem.InputControl control)
        {
            if (control?.device is global::UnityEngine.InputSystem.Gamepad)
            {
                return _inputController.Gamepad.CanRead(control);
            }

            return TrackKeyboardUse(control, _inputController.IsKeyboardInputEnabled);
        }

        // PORTED_RVA: 0x4a9c350
        private bool TrackKeyboardUse(global::UnityEngine.InputSystem.InputControl control, bool accepted)
        {
            if (accepted && control != null && !_inputController.IsKeyboardUsed && control.device is global::UnityEngine.InputSystem.Keyboard)
            {
                _inputController.RegisterKeyboardInput();
            }

            return accepted;
        }

        // PORTED_RVA: 0x68cc600
        private void BindValue<T>(global::UnityEngine.InputSystem.InputAction action, global::System.Action<T, global::UnityEngine.InputSystem.InputControl> publish) where T : struct
        {
            void Changed(global::UnityEngine.InputSystem.InputAction.CallbackContext context)
            {
                T value = !context.canceled && CanRead(context.control) ? context.ReadValue<T>() : default;
                publish(value, context.control);
            }

            action.performed += Changed;
            action.canceled += Changed;
            _unsubscribeValues.Add(() =>
            {
                action.performed -= Changed;
                action.canceled -= Changed;
            });
        }

        // PORTED_RVA: 0x4a9c4b0
        public global::UnityEngine.InputSystem.InputAction FindAction(string id)
        {
            return _controls.asset.FindAction(id, false);
        }

        // PORTED_RVA: 0x4a9c4d8
        public global::Assets.Core.Game.Battle.InputModule.InputSourceLink GetBindingInfo(string id)
        {
            return _bindings.TryGetValue(id, out global::Assets.Core.Game.Battle.InputModule.InputSourceLink link)
                ? link
                : global::Assets.Core.Game.Battle.InputModule.InputSourceLink.EmptyLink;
        }

        // PORTED_RVA: 0x4a9c57c
        public void Update()
        {
            if (!_pinchZoomController.IsPinching)
            {
                _model.SetZoomScrollDelta(_model.CameraZoom, _model.CameraZoomIsGamepad);
            }

            _model.ResetCommits();
        }

        // PORTED_RVA: 0x4a9c5c4
        public void CancelAllActions()
        {
            foreach (global::Assets.Core.Game.Battle.InputModule.InputActionRouter router in _routers)
            {
                router.Cancel();
            }

            _model.ResetAxes();
        }

        // PORTED_RVA: 0x4a9c70c
        public void ResetAxes()
        {
            _model.ResetAxes();
        }

        // PORTED_RVA: 0x4a9c724
        private void OnToggleCursor(global::UnityEngine.EventSystems.PointerEventData _)
        {
            _model.StateMachine.ToggleCursor();
        }

        // PORTED_RVA: 0x4a9c748
        private void OnOpenMenu(global::UnityEngine.EventSystems.PointerEventData _)
        {
            _gameManager.ModelView.DialogsModel.ShowDialogAsync(new global::Assets.Core.Manager.ModelViews.DialogParams("settings", null), false);
        }

        // PORTED_RVA: 0x4a9c814
        private void OnMobileBack(global::UnityEngine.EventSystems.PointerEventData obj)
        {
            if (global::Assets.Core.Game.Battle.InputModule.NativeReturnInterceptor.TryIntercept())
            {
                return;
            }

            global::Assets.Core.Game.Dialogs.CloseAppDialogController closeAppDialog = global::Assets.Core.Manager.GameManager.Instance.ModalDialogsManager.CloseAppDialog;
            if (closeAppDialog.IsShow)
            {
                closeAppDialog.Hide();
                return;
            }

            closeAppDialog.Show();
        }

        // PORTED_RVA: 0x4a9c8a4
        private void OnBack(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (global::Assets.Core.Game.Battle.InputModule.NativeReturnInterceptor.TryIntercept())
            {
                return;
            }

            if (_model.StateMachine.ManualCursor &&
                (_model.StateMachine.State == global::Assets.Core.Game.Battle.InputModule.InputState.Battle ||
                 _model.StateMachine.State == global::Assets.Core.Game.Battle.InputModule.InputState.Transport))
            {
                _model.StateMachine.ToggleCursor();
                return;
            }

            global::Assets.Core.Manager.ModelViews.GameManagerModelView modelView = _gameManager.ModelView;
            if (modelView.DialogsModel.NativeReturn())
            {
                return;
            }

            if (_gameManager.SyncGameManager.Models.BuilderModel.IsBuilderModeEnabled)
            {
                _gameManager.SyncGameManager.Models.BuilderModel.SetBuilderMode(false);
                return;
            }

            if (modelView.BuilderModeModelView.IsBuilderMode)
            {
                modelView.BuilderModeModelView.CallCloseBuilderMode();
                return;
            }

            modelView.NativeReturnModel.NativeReturn();
        }

        // PORTED_RVA: 0x4a9cadc
        public void Dispose()
        {
            _inputController.PcInputSettings.InputRebinder.CancelRebinding();
            CancelAllActions();
            _controls.Disable();
            foreach (global::Assets.Core.Game.Battle.InputModule.InputActionRouter router in _routers)
            {
                router.Dispose();
            }

            foreach (global::System.Action unsubscribe in _unsubscribeValues)
            {
                unsubscribe();
            }

            _routers.Clear();
            _unsubscribeValues.Clear();
            _pinchZoomController.Deactivate();
            ShortcutsManager.Dispose();
            _model.StateMachine.Dispose();
            _model.General.OpenMenu.ButtonDownEventSource.Callback -= OnOpenMenu;
            _model.General.ToggleCursor.ButtonDownEventSource.Callback -= OnToggleCursor;
            _model.GeneralUI.ToggleCursor.ButtonDownEventSource.Callback -= OnToggleCursor;
            _model.GeneralUI.Back.ButtonDownEventSource.Callback -= OnBack;
            _model.General.Settings.ButtonDownEventSource.Callback -= OnMobileBack;
            AnyNonUiActionEventsInfo.Dispose();
        }
    }
}
