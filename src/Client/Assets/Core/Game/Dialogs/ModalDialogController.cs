// PORTED_CLASS: Assets.Core.Game.Dialogs.ModalDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Dialogs;
using Client.Manager.ModelViews;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public abstract class ModalDialogController : ControllerBase, IModalWindow, IShowDialogIntention, ICancelHandler, IEventSystemHandler, ISubmitHandler
    {
        [Space]
        public GameObject Root;
        [Space]
        public Button ConfirmButton;
        public Button BackgroundButton;
        [Space]
        public Animation DialogAnimation;
        [Space]
        public bool NotCache;
        protected GameManager _manager;
        protected OverlayDialogDescription _description;
        private Coroutine _showAnimation;
        private readonly float _moveCheckPeriod = 0.1f;
        private IDictionary<string, object> _param = Consts.EmptyNode;
        private EventsInfo _anyActionEventsInfo;
        private bool _uiInputStateEntered;
        private Awaiter<global::Models.Unit.Unit> _intentionAwaiter;
        protected CancellationToken HiddenDialogToken = CancellationToken.None;
        private CancellationTokenSource _cts = new CancellationTokenSource();

        // PORTED_RVA: 0x4d2c410
        // PORTED_RVA: 0x4d2c4ac
        public event Action DialogHidden;

        // PORTED_RVA: 0x4d2c548
        // PORTED_RVA: 0x4d2c550
        public string Id { get; private set; }

        // PORTED_RVA: 0x4d2c558
        public bool CanBeUsed => !IsShow && !IsAnimate;

        // PORTED_RVA: 0x4d2c578
        // PORTED_RVA: 0x4d2c580
        public bool IsAnimate { get; private set; }

        // PORTED_RVA: 0x4d2c588
        // PORTED_RVA: 0x4d2c590
        public bool IsShow { get; private set; }

        // PORTED_RVA: 0x4d2c598
        // PORTED_RVA: 0x4d2c5a0
        public bool IsInited { get; private set; }

        // PORTED_RVA: 0x4d2c5a8
        public bool IgnoreAutoClose => _description != null && _description.IgnoreAutoClose;

        // PORTED_RVA: 0x4d2c5bc
        public WindowUiTechnology UiTechnology => _description != null ? _description.UiTechnology : WindowUiTechnology.Ugui;

        // PORTED_RVA: 0x4d2c5d4
        public WindowUiLayer UiLayer => _description != null ? _description.UiLayer : WindowUiLayer.Modal;

        // PORTED_RVA: 0x4d2c5ec
        // PORTED_RVA: 0x4d2c5f4
        public bool IsNativeCloseDisabled { get; private set; }

        // PORTED_RVA: 0x4d2c5fc
        // PORTED_RVA: 0x4d2c604
        public bool Blocked { get; set; }

        // PORTED_RVA: 0x4d2c60c
        public virtual bool BlockingDpad => true;

        // PORTED_RVA: 0x4d2c614
        public virtual bool IsDecorativeNotification => false;

        // PORTED_RVA: 0x4d2c61c
        // PORTED_RVA: 0x4d2c624
        protected bool IsFastClose { get; set; }

        // PORTED_RVA: 0x4d2c62c
        protected virtual bool IsInstantShow => false;

        // PORTED_RVA: 0x4d2c634
        protected IMainSceneController SceneController => _manager.GameSceneManager.CurrentScene.SceneController;

        // PORTED_RVA: 0x4d2c660
        protected IUiController UiController => SceneController?.UiController;

        // PORTED_RVA: 0x4d2c714
        protected virtual string AppearAnimation => "Dialog_Appear";

        // PORTED_RVA: 0x4d2c754
        protected virtual string HideAnimation => "Dialog_Hide";

        // PORTED_RVA: 0x4d2c794
        // PORTED_RVA: 0x4d2c79c
        protected string OpenDialogSoundId { get; set; }

        // PORTED_RVA: 0x4d2c7a4
        public void Init(GameManager manager)
        {
            OpenDialogSoundId = "sounds_interface_dialog_window";
            _manager = manager;
            _description = !string.IsNullOrEmpty(Id)
                ? _manager.ModelView.DialogsModel.OverlayDialogs.GetDialogModel(Id).Description
                : null;

            if (ConfirmButton != null)
            {
                ConfirmButton.onClick.AddListener(OnConfirmButtonClick);
            }

            if (BackgroundButton != null)
            {
                BackgroundButton.onClick.AddListener(OnBackgroundButtonClick);
            }

            _anyActionEventsInfo = _manager.InputController.InputSource.AnyNonUiActionEventsInfo;
            _anyActionEventsInfo.ButtonDownEventSource.Callback += OnAnyKeyPressed;

            OnInit();
            if (IsShow)
            {
                Localize();
            }

            IsFastClose = false;
            IsInited = true;
        }

        // PORTED_RVA: 0x4d2ca78
        public void SetId(string id)
        {
            Id = id;
        }

        // PORTED_RVA: 0x4d2ca80
        public void SetupParams(IDictionary<string, object> param = default)
        {
            _param = param ?? Consts.EmptyNode;
            OnSetupParams();
        }

        // PORTED_RVA: 0x4d2cb44
        protected virtual void OnSetupParams()
        {
        }

        // PORTED_RVA: 0x6740fb4
        public T GetParam<T>(string key, T def = default)
        {
            Type type = typeof(T);
            if (type == typeof(string))
            {
                return (T)(object)_param.GetString(key, (string)(object)def);
            }

            if (type == typeof(long))
            {
                return (T)(object)_param.GetLong(key, (long)(object)def);
            }

            if (type == typeof(int))
            {
                return (T)(object)_param.GetInt(key, (int)(object)def);
            }

            if (type == typeof(double))
            {
                return (T)(object)_param.GetDouble(key, (double)(object)def);
            }

            if (type == typeof(float))
            {
                return (T)(object)_param.GetFloat(key, (float)(object)def);
            }

            if (type == typeof(bool))
            {
                return (T)(object)_param.GetBool(key, (bool)(object)def);
            }

            if (type == typeof(IList<object>))
            {
                return (T)(object)_param.GetObjectList(key, (IList<object>)(object)def);
            }

            if (type == typeof(IDictionary<string, object>))
            {
                return (T)(object)_param.TryGetNode(key, (IDictionary<string, object>)(object)def);
            }

            if (type == typeof(Color32))
            {
                if (_param.ContainsKey(key))
                {
                    return (T)(object)_param.GetColor32(key);
                }
            }

            if (_param.ContainsKey(key))
            {
                return (T)_param[key];
            }

            return def;
        }

        // PORTED_RVA: 0x4d2cb48
        private void OnAnyKeyPressed(PointerEventData eventData)
        {
            if (!CanReceiveOverlayInput() || _description == null || _description.IgnoreAutoClose)
            {
                return;
            }

            OnNativeReturn();
        }

        // PORTED_RVA: 0x4d2cc00
        private void OnMoving()
        {
            if (!CanReceiveOverlayInput() || _description == null || _description.IgnoreAutoClose)
            {
                return;
            }

            OnNativeReturn();
        }

        // PORTED_RVA: 0x4d2cb8c
        private bool CanReceiveOverlayInput()
        {
            if (!IsShow)
            {
                return false;
            }

            DialogModelView dialogsModel = _manager.ModelView.DialogsModel;
            if (dialogsModel.ContainsOverlayDialog(this))
            {
                return dialogsModel.IsTopOverlayDialog(this);
            }

            return true;
        }

        // PORTED_RVA: 0x4d2cc44
        public void NativeReturn()
        {
            OnNativeReturn();
        }

        // PORTED_RVA: 0x4d2ca5c
        public void LocalizeCallback()
        {
            if (IsShow)
            {
                Localize();
            }
        }

        // PORTED_RVA: 0x4d2cc54
        public void DisableNativeClose()
        {
            IsNativeCloseDisabled = true;
        }

        // PORTED_RVA: 0x4d2cc60
        protected virtual void Localize()
        {
        }

        protected abstract void OnNativeReturn();

        // PORTED_RVA: 0x4d22a9c
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x4d2cc64
        protected virtual void OnShow()
        {
        }

        // PORTED_RVA: 0x4d2cc68
        protected virtual void OnShown()
        {
        }

        // PORTED_RVA: 0x4d2cc6c
        protected virtual void OnHide()
        {
        }

        // PORTED_RVA: 0x4d1fb80
        protected virtual void OnHidden()
        {
        }

        protected abstract IAwaiter<(bool, object)> GetResult();

        // PORTED_RVA: 0x4d244c8
        protected virtual void OnConfirmButtonClick()
        {
            PlayClickSound();
            Hide();
        }

        // PORTED_RVA: 0x4d2cc70
        protected void PlayClickSound()
        {
            if (_manager.SoundManager != null && _manager.SoundManager.IsInited)
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
            }
        }

        // PORTED_RVA: 0x4d22b3c
        protected virtual void OnBackgroundButtonClick()
        {
            Hide();
        }

        // PORTED_RVA: 0x4d20658
        protected void CallConfirmButtonClick()
        {
            if (IsShow)
            {
                OnConfirmButtonClick();
            }
        }

        // PORTED_RVA: 0x4d22abc
        protected void CallBackgroundButtonClick()
        {
            if (IsShow)
            {
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x4d24138
        public void Show()
        {
            Blocked = false;
            _cts = new CancellationTokenSource();
            HiddenDialogToken = _cts.Token;
            if (IsAnimate || IsShow)
            {
                return;
            }

            IsAnimate = true;
            IsShow = true;
            IsNativeCloseDisabled = false;
            CachedTransform.SetSiblingIndex(1000);
            Root.SetActive(true);
            _manager.ModelView.DialogsModel.AddOverlayDialog(this);
            OnShow();
            if (IsShow)
            {
                Localize();
            }

            if (_manager.SoundManager != null && _manager.SoundManager.IsInited)
            {
                _manager.SoundManager.PlaySound(OpenDialogSoundId);
            }

            if (DialogAnimation != null)
            {
                DialogAnimation[AppearAnimation].normalizedTime = IsInstantShow ? 1f : 0f;
                DialogAnimation.Play(AppearAnimation);
            }

            ShowAnimated();
            StartMoveChecking();
            EnterUiInputState();
        }

        // PORTED_RVA: 0x4d2cd5c
        private void StartMoveChecking()
        {
            _manager.InputController.InputModel.MainDpadAxesEventSource.OnAxesStartMoving += OnMoving;
        }

        // PORTED_RVA: 0x4d2cd24
        private void ShowAnimated()
        {
            StopShowAnimated();
            _showAnimation = StartCoroutine(ShowDelay());
        }

        // PORTED_RVA: 0x4d23ca0
        public void Hide()
        {
            _cts.Cancel();
            if (_manager.ModelView.DialogsModel.OverlayDialogs != null)
            {
                _manager.ModelView.DialogsModel.OverlayDialogs.CallHide(Id);
            }

            StopShowAnimated();
            StopMoveChecking();
            LeaveUiInputState();
            OnHide();
            HideTooltip();
            IsAnimate = true;
            IsShow = false;
            if (DialogAnimation != null)
            {
                DialogAnimation.Play(HideAnimation);
            }

            if (CachedGo == null)
            {
                return;
            }

            if (IsFastClose)
            {
                HiddenSequence();
                return;
            }

            StartCoroutine(HideDelay());
        }

        // PORTED_RVA: 0x4d2ce64
        private void StopShowAnimated()
        {
            if (_showAnimation == null)
            {
                return;
            }

            StopCoroutine(_showAnimation);
            _showAnimation = null;
        }

        // PORTED_RVA: 0x4d2cf14
        private void StopMoveChecking()
        {
            _manager.InputController.InputModel.MainDpadAxesEventSource.OnAxesStartMoving -= OnMoving;
        }

        // PORTED_RVA: 0x4d2cdfc
        private void EnterUiInputState()
        {
            InputStateMachine stateMachine = _manager.InputController.InputModel.StateMachine;
            if (BlockingDpad && stateMachine != null)
            {
                stateMachine.SetState(InputState.GeneralUI);
                _uiInputStateEntered = true;
            }
        }

        // PORTED_RVA: 0x4d2cfb4
        private void LeaveUiInputState()
        {
            if (!_uiInputStateEntered)
            {
                return;
            }

            _uiInputStateEntered = false;
            _manager.InputController.InputModel.StateMachine.SetPreviousState();
        }

        // PORTED_RVA: 0x4d2cffc
        private void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4d2d028
        private void HiddenSequence()
        {
            _manager.ModelView.DialogsModel.RemoveOverlayDialog(this);
            OnHidden();
            _param = Consts.EmptyNode;
            Root.SetActive(false);
            IsAnimate = false;
            DialogHidden?.Invoke();
            DialogHidden = null;
            _manager.ModelView.DialogsModel.NotifyOverlayDialogHidden(Id);
        }

        // PORTED_RVA: 0x4d2d164
        private IEnumerator HideDelay()
        {
            yield return new WaitForSeconds(GetHideAnimationDelay());
            HiddenSequence();
        }

        // PORTED_RVA: 0x4d2d1f8
        protected virtual float GetHideAnimationDelay()
        {
            return 0.5f;
        }

        // PORTED_RVA: 0x4d2cea8
        private IEnumerator ShowDelay()
        {
            yield return new WaitForSeconds(IsInstantShow ? 0f : 0.5f);
            OnShown();
            _showAnimation = null;
            IsAnimate = false;
        }

        // PORTED_RVA: 0x4d2d228
        public virtual void OnCancel(BaseEventData eventData)
        {
            if (BackgroundButton != null)
            {
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x4d2d2ac
        public virtual void OnSubmit(BaseEventData eventData)
        {
            if (ConfirmButton != null && ConfirmButton.interactable && ConfirmButton.gameObject.activeInHierarchy)
            {
                InputModel inputModel = _manager.InputController.InputModel;
                if (!inputModel.IsSubmitCommited)
                {
                    inputModel.CommitSubmit();
                    if (IsShow)
                    {
                        OnConfirmButtonClick();
                    }
                }
            }
        }

        // PORTED_RVA: 0x6744ccc
        public async IAwaiter<(bool, T)> GetResult<T>()
        {
            (bool, object) result = await GetResult();
            return (result.Item1, (T)result.Item2);
        }

        // PORTED_RVA: 0x4d2d38c
        protected virtual void OnDispose()
        {
        }

        // PORTED_RVA: 0x4d22c30
        public override void Dispose()
        {
            _cts.Cancel();
            if (IsInited)
            {
                OnDispose();
            }

            IsInited = false;
            StopAllCoroutines();
            HideTooltip();
            StopMoveChecking();
            if (IsAnimate)
            {
                HiddenSequence();
            }

            DialogHidden = null;
            if (_manager != null && _manager.ModelView.DialogsModel.ContainsOverlayDialog(this))
            {
                _manager.ModelView.DialogsModel.RemoveOverlayDialog(this);
            }

            if (ConfirmButton != null)
            {
                ConfirmButton.onClick.RemoveListener(OnConfirmButtonClick);
            }

            if (BackgroundButton != null)
            {
                BackgroundButton.onClick.RemoveListener(OnBackgroundButtonClick);
            }

            if (_anyActionEventsInfo != null)
            {
                _anyActionEventsInfo.ButtonDownEventSource.Callback -= OnAnyKeyPressed;
            }

            if (_intentionAwaiter != null && !_intentionAwaiter.IsCompleted)
            {
                _intentionAwaiter.Complete(global::Models.Unit.Unit.unit);
            }

            if (Root.activeSelf)
            {
                Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4d2d390
        public void SetVisualActive(bool isActive)
        {
            if (Root.activeSelf != isActive)
            {
                Root.SetActive(isActive);
            }
        }

        // PORTED_RVA: 0x4d2d39c
        public void DestroySelf()
        {
            Destroy(gameObject);
        }

        // PORTED_RVA: 0x4d22fbc
        protected ModalDialogController()
        {
        }
    }
}
