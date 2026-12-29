// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.UiButtonControllerBase
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Extensions;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public abstract class UiButtonControllerBase : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public PushButtonContainer Container;
        private List<IUiButtonEventSource> PointerDownSources;
        private List<IUiButtonEventSource> PointerUpSources;
        protected GameManager Manager;
        protected IMainSceneController SceneController;
        protected IButtonViewModel _buttonViewModel;
        private IUiButtonEventSource _cancelSource;
        private int? _pressOwner;
        private bool _pushedState;
        protected bool _isPressed;

        // PORTED_RVA: 0x4d0e528
        // PORTED_RVA: 0x4d0e5d8
        public event EventHandler<bool> OnVisibleChangeEvent;

        // PORTED_RVA: 0x4d0e688
        // PORTED_RVA: 0x4d0e738
        public event EventHandler<bool> OnEnableChangeEvent;

        public abstract string KeyId { get; }

        // PORTED_RVA: 0x4d0e4f0
        public virtual string InputActionId => string.Empty;

        // PORTED_RVA: 0x4d0e508
        // PORTED_RVA: 0x4d0e510
        protected EnableButtonStatusListener EnableStatusListener { get; set; } = new EnableButtonStatusListener();

        // PORTED_RVA: 0x4d0e518
        // PORTED_RVA: 0x4d0e520
        protected EnableButtonStatusListener VisibleStatusListener { get; set; } = new EnableButtonStatusListener();

        // PORTED_RVA: 0x4d0e7e8
        // PORTED_RVA: 0x4d0e7f0
        public bool IsVisible { get; private set; }

        // PORTED_RVA: 0x4d0e7f8
        // PORTED_RVA: 0x4d0e800
        public bool IsEnable { get; private set; }

        // PORTED_RVA: 0x4d0fd00
        // PORTED_RVA: 0x4d0fd08
        public bool PushedState
        {
            get => _pushedState;
            protected set
            {
                if (_pushedState == value)
                {
                    return;
                }

                _pushedState = value;
                if (value)
                {
                    StateActivated();
                }
                else
                {
                    StateDeactivated();
                }
            }
        }

        // PORTED_RVA: 0x4d0e808
        public void Init(GameManager manager, IButtonViewModel viewModel)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            Manager = manager;
            _buttonViewModel = viewModel;
            SceneController = Manager.GameSceneManager.CurrentScene.SceneController;

            EventsInfo eventsInfo = Manager.InputController.InputSource.GetBindingInfo(InputActionId).EventsInfo;
            if (eventsInfo != null)
            {
                _cancelSource = eventsInfo.ButtonCanceledEventSource;
                PointerUpSources = new List<IUiButtonEventSource> { eventsInfo.ButtonUpEventSource };
                PointerDownSources = new List<IUiButtonEventSource> { eventsInfo.ButtonDownEventSource };
            }

            if (enabled)
            {
                AttachEventSources();
            }

            EnableStatusListener = new EnableButtonStatusListener();
            EnableStatusListener.Init(Manager);
            EnableStatusListener.OnEnableChanged += OnButtonStatusChanged;

            VisibleStatusListener = new EnableButtonStatusListener();
            VisibleStatusListener.Init(Manager);
            VisibleStatusListener.OnEnableChanged += OnVisibleChanged;

            ButtonDescription description = Manager.References.ButtonDescriptions[KeyId];
            foreach (EnableStatusDescription descr in description.StatusDescriptions)
            {
                IEnableStatusChecker checker = FactoryManager.Factory.Build<IEnableStatusChecker>(descr.Type);
                checker.Init(Manager, descr);
                EnableStatusListener.AddStatusChecker(checker);
            }

            foreach (EnableStatusDescription descr in description.VisibleStatusDescriptions)
            {
                IEnableStatusChecker checker = FactoryManager.Factory.Build<IEnableStatusChecker>(descr.Type);
                checker.Init(Manager, descr);
                VisibleStatusListener.AddStatusChecker(checker);
            }

            EnableStatusListener.CheckAll();
            VisibleStatusListener.CheckAll();

            SetButtonEnable(EnableStatusListener.Enabled);
            SetButtonVisible(VisibleStatusListener.Enabled);

            if (Container.ButtonText != null)
            {
                Container.ButtonText.Prepare();
            }

            if (Container.ShortcutTip != null)
            {
                Container.ShortcutTip.Init(Manager.InputController.InputSource, InputActionId);
            }

            Manager.ModelView.SecondsRate.OnTick += OnTick;
            OnInit();
        }

        // PORTED_RVA: 0x4d0f7cc
        private void OnButtonStatusChanged(bool status)
        {
            SetButtonEnable(EnableStatusListener.UiEnabled);
            if (!status && _pushedState)
            {
                _pushedState = false;
            }
        }

        // PORTED_RVA: 0x4d0f560
        private void SetButtonEnable(bool state)
        {
            if (VisibleStatusListener.Enabled && Container.Group != null)
            {
                Container.Group.alpha = GetEnabledAlpha(state);
                Container.Group.blocksRaycasts = state;
                Container.Group.interactable = state;
                IsEnable = state;
                OnEnableChangeEvent?.Invoke(this, state);
            }

            OnSetButtonEnable(state);
        }

        // PORTED_RVA: 0x4d0a26c
        protected static float GetEnabledAlpha(bool state)
        {
            return state ? 1f : 0.3f;
        }

        // PORTED_RVA: 0x4d0f818
        private void OnVisibleChanged(bool state)
        {
            SetButtonVisible(state);
        }

        // PORTED_RVA: 0x4d0f684
        private void SetButtonVisible(bool state)
        {
            bool alwaysVisible = Manager.References.ButtonDescriptions[KeyId].VisibleStatusDescriptions.Count == 0;
            bool visible = alwaysVisible | state;
            if (this is BuilderButtonContoller
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && SceneController is global::Assets.Core.Game.Battle.BattleController bc
                && bc.CanBuild())
            {
                visible = true;
            }
            if (Container.Group != null)
            {
                Container.Root.SetSafeActive(visible);
                IsVisible = visible;
                OnVisibleChangeEvent?.Invoke(this, visible);
            }

            OnSetButtonEnable(visible);
        }

        // PORTED_RVA: 0x4d0523c
        protected virtual void OnSetButtonEnable(bool state)
        {
        }

        protected abstract void OnInit();

        // PORTED_RVA: 0x4d0f81c
        private void OnEnable()
        {
            if (!InitedController)
            {
                return;
            }

            EnableStatusListener.CheckAll();
            VisibleStatusListener.CheckAll();
            SetButtonEnable(EnableStatusListener.Enabled);
            SetButtonVisible(VisibleStatusListener.Enabled);
            AttachEventSources();
            OnUpdate();
        }

        // PORTED_RVA: 0x4d0f89c
        private void Update()
        {
            if (InitedController)
            {
                OnUpdate();
            }
        }

        // PORTED_RVA: 0x4d0f8b4
        protected virtual void OnUpdate()
        {
        }

        // PORTED_RVA: 0x4d0f8b8
        private void OnTick()
        {
            EnableStatusListener.CheckAll();
            VisibleStatusListener.CheckAll();
        }

        // PORTED_RVA: 0x4d0f8e8
        private void OnDisable()
        {
            if (InitedController)
            {
                if (_isPressed)
                {
                    _pressOwner = null;
                    _pushedState = false;
                    _isPressed = false;
                    OnCancel();
                }

                DetachEventSource();
                SelfOnDisable();
            }

            _pushedState = false;
        }

        // PORTED_RVA: 0x4d0fcfc
        protected virtual void SelfOnDisable()
        {
        }

        // PORTED_RVA: 0x4d0f1ac
        public void AttachEventSources()
        {
            DetachEventSource();
            if (_cancelSource != null)
            {
                _cancelSource.Callback += OnExternalCanceled;
            }

            if (PointerUpSources != null)
            {
                foreach (IUiButtonEventSource source in PointerUpSources)
                {
                    source.Callback += OnPointerUp;
                }
            }

            if (PointerDownSources != null)
            {
                foreach (IUiButtonEventSource source in PointerDownSources)
                {
                    source.Callback += OnPointerDown;
                }
            }
        }

        // PORTED_RVA: 0x4d0f944
        public void DetachEventSource()
        {
            if (_cancelSource != null)
            {
                _cancelSource.Callback -= OnExternalCanceled;
            }

            if (PointerUpSources != null)
            {
                foreach (IUiButtonEventSource source in PointerUpSources)
                {
                    source.Callback -= OnPointerUp;
                }
            }

            if (PointerDownSources != null)
            {
                foreach (IUiButtonEventSource source in PointerDownSources)
                {
                    source.Callback -= OnPointerDown;
                }
            }
        }

        // PORTED_RVA: 0x4d08890
        public void UnPress()
        {
            if (!_isPressed)
            {
                return;
            }

            _pressOwner = null;
            _pushedState = false;
            _isPressed = false;
            OnCancel();
        }

        // PORTED_RVA: 0x4d0fd50
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!CheckCanBePerformed() || _isPressed)
            {
                return;
            }

            EnableStatusListener.CheckAll();
            if (!InitedController || !EnableStatusListener.Enabled)
            {
                return;
            }

            if (Container.Root != null && !Container.Root.activeSelf)
            {
                return;
            }

            CrashlyticsManager.BattleScreenUseButtonLog(string.Format("'{0}'", GetType()));
            _isPressed = true;
            _pressOwner = eventData != null ? eventData.pointerId : int.MinValue;
            OnDown(eventData);
        }

        protected abstract void OnDown(PointerEventData eventData);

        // PORTED_RVA: 0x4d0ff00
        public void OnPointerUp(PointerEventData eventData)
        {
            int pointerId;
            if (eventData == null)
            {
                if (!_isPressed)
                {
                    return;
                }

                pointerId = int.MinValue;
            }
            else if (eventData is InputCanceledPointerEventData)
            {
                if (_pressOwner.HasValue && eventData.pointerId == _pressOwner.Value && _isPressed)
                {
                    _pressOwner = null;
                    _pushedState = false;
                    _isPressed = false;
                    OnCancel();
                }

                return;
            }
            else
            {
                if (!_isPressed)
                {
                    return;
                }

                pointerId = eventData.pointerId;
            }

            if (!_pressOwner.HasValue || pointerId != _pressOwner.Value)
            {
                return;
            }

            _pressOwner = null;
            _isPressed = false;
            if (CheckCanBePerformed())
            {
                OnUp(eventData);
            }
            else
            {
                OnCancel();
            }
        }

        // PORTED_RVA: 0x4d1002c
        private void OnExternalCanceled(PointerEventData _)
        {
            if (_pressOwner.HasValue && _pressOwner.Value == int.MinValue && _isPressed)
            {
                _pressOwner = null;
                _pushedState = false;
                _isPressed = false;
                OnCancel();
            }
        }

        // PORTED_RVA: 0x4d05240
        public void CancelPress()
        {
            if (!_isPressed)
            {
                return;
            }

            _pressOwner = null;
            _pushedState = false;
            _isPressed = false;
            OnCancel();
        }

        // PORTED_RVA: 0x4d100b4
        protected virtual void OnCancel()
        {
        }

        protected abstract void OnUp(PointerEventData eventData);

        // PORTED_RVA: 0x4d100b8
        protected virtual bool CheckCanBePerformed()
        {
            return InitedController && (Manager.GameSceneManager.CurrentScene?.IsShown ?? false);
        }

        // PORTED_RVA: 0x4d100e0
        public sealed override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            if (_isPressed)
            {
                _pressOwner = null;
                _pushedState = false;
                _isPressed = false;
                OnCancel();
            }

            CallDisposed();
            _pushedState = false;
            EnableStatusListener.OnEnableChanged -= OnButtonStatusChanged;
            VisibleStatusListener.OnEnableChanged -= OnVisibleChanged;
            Manager.ModelView.SecondsRate.OnTick -= OnTick;

            if (Container.ButtonText != null)
            {
                Container.ButtonText.Release();
            }

            if (Container.ShortcutTip != null)
            {
                Container.ShortcutTip.Dispose();
            }

            DetachEventSource();
            EnableStatusListener.Dispose();
            VisibleStatusListener.Dispose();
            OnDispose();
            SceneController = null;
        }

        protected abstract void OnDispose();

        // PORTED_RVA: 0x4d0fd4c
        private void StateChanged(bool state)
        {
        }

        // PORTED_RVA: 0x4d10374
        protected virtual void StateActivated()
        {
        }

        // PORTED_RVA: 0x4d10378
        protected virtual void StateDeactivated()
        {
        }

        // PORTED_RVA: 0x4d1037c
        protected UiButtonControllerBase()
        {
        }
    }
}
