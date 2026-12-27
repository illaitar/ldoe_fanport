// PORTED_CLASS: Assets.Core.Game.Dialogs.DialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Threading;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Features.InfoView;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public abstract class DialogController : ControllerBase
    {
        protected GameManager Manager;
        protected string PrevDialogName;
        protected DialogsController DialogsController;
        protected Player Player;
        protected IDictionary<string, object> _param = new Dictionary<string, object>();
        protected CancellationToken HiddenDialogToken = CancellationToken.None;
        protected InfoDialogDescription InfoDialogDescription;

        private CancellationTokenSource _cts = new CancellationTokenSource();
        private Button _infoButton;

        // PORTED_RVA: 0x4d24ce8
        // PORTED_RVA: 0x4d24cf0
        public bool IsShow { get; private set; }

        // PORTED_RVA: 0x4d24cf8
        // PORTED_RVA: 0x4d24d00
        public bool IsShowComplete { get; private set; }

        // PORTED_RVA: 0x4d24d08
        // PORTED_RVA: 0x4d24d10
        public DialogDescription DialogDescription { get; private set; }

        public abstract string DialogId { get; }

        // PORTED_RVA: 0x4d24d18
        protected IMainSceneController SceneController => DialogsController != null ? DialogsController.SceneController : null;

        // PORTED_RVA: 0x4d24d30
        protected IUiController UiController => DialogsController?.SceneController?.UiController;

        // PORTED_RVA: 0x4d24de8
        public void Init(GameManager gameManager, DialogsController dialogsController, DialogDescription dialogDescription)
        {
            if (InitedController)
            {
                return;
            }

            Manager = gameManager;
            DialogsController = dialogsController;
            DialogDescription = dialogDescription;
            Player = Manager.Player;
            OnInit();
            CallInited();
        }

        // PORTED_RVA: 0x4d24e94
        public IAwaiter<Unit> Warmup()
        {
            return OnWarmup();
        }

        // PORTED_RVA: 0x4d24ea0
        public void SetContentActive(bool active)
        {
            GetRoot().SetSafeActive(active);
        }

        // PORTED_RVA: 0x4d24ec8
        protected virtual async IAwaiter<Unit> OnWarmup()
        {
            return Unit.unit;
        }

        protected abstract void OnInit();
        protected abstract GameObject GetRoot();

        // PORTED_RVA: 0x4d24f78
        public void Show(string prevName, IDictionary<string, object> param = default)
        {
            if (IsShow)
            {
                return;
            }

            IsShow = true;
            Player.AddStateTrigger(DialogId);
            _cts = new CancellationTokenSource();
            HiddenDialogToken = _cts.Token;
            _param = param ?? new Dictionary<string, object>();
            PrevDialogName = prevName;
            OnShow();
            IsShowComplete = true;
        }

        // PORTED_RVA: 0x4d250c8
        public void LocalizeCallback()
        {
            if (InitedController)
            {
                Localize();
            }
        }

        // PORTED_RVA: 0x4d250e0
        protected virtual void Localize()
        {
        }

        protected abstract void OnShow();

        // PORTED_RVA: 0x4d250e4
        protected virtual bool OnTryOpenInfoForDialog()
        {
            if (InfoDialogDescription != null)
            {
                return InfoDialogHelper.OpenInfoByDescription(InfoDialogDescription, Manager, GetParam<string>("inventories_id")).Item1;
            }

            return InfoDialogHelper.OpenInfoForDialog(DialogDescription.Id, Manager, GetParam<string>("inventories_id")).Item1;
        }

        // PORTED_RVA: 0x4d251b0
        public virtual void TryOpenInfoForDialog()
        {
            OnTryOpenInfoForDialog();
        }

        // PORTED_RVA: 0x4d251bc
        public virtual void InitInfoForDialog(Button infoButton, InfoDialogDescription description = default)
        {
            _infoButton = infoButton;
            InfoDialogDescription = description;
            if (_infoButton == null)
            {
                return;
            }

            if (InfoDialogDescription != null && InfoDialogDescription.IsEnabled)
            {
                _infoButton.gameObject.SetSafeActive(true);
                _infoButton.onClick.AddListener(TryOpenInfoForDialog);
            }
            else
            {
                _infoButton.gameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4d25314
        public void Hide()
        {
            if (!IsShow)
            {
                return;
            }

            IsShow = false;
            Player.RemoveStateTrigger(DialogId);

            if (_infoButton != null && InfoDialogDescription != null && InfoDialogDescription.IsEnabled)
            {
                _infoButton.gameObject.SetSafeActive(false);
                _infoButton.onClick.RemoveAllListeners();
            }

            _cts.Cancel();
            CrashlyticsManager.CloseDialogLog(DialogId);
            OnHide();
            GameManager.Instance.InputController.InputModel.StateMachine.SetPreviousState();
            IsShowComplete = false;
        }

        protected abstract void OnHide();

        // PORTED_RVA: 0x4d254bc
        public void NativeReturn()
        {
            OnNativeReturn();
        }

        // PORTED_RVA: 0x4d254cc
        public void SetDialogsController(DialogsController dialogs)
        {
            DialogsController = dialogs;
            OnDialogsControllerChanged();
        }

        // PORTED_RVA: 0x4d254f4
        protected virtual void OnDialogsControllerChanged()
        {
        }

        protected abstract void OnNativeReturn();

        // PORTED_RVA: 0x6612834
        public T GetDialogParam<T>(string key, T def = default)
        {
            return GetParam(key, DialogDescription.Params, def);
        }

        // PORTED_RVA: 0x66129bc
        public T GetParam<T>(string key, T def = default)
        {
            return GetParam(key, _param, def);
        }

        // PORTED_RVA: 0x6612c0c
        private T GetParam<T>(string key, IDictionary<string, object> p, T def = default)
        {
            Type type = typeof(T);
            if (type == typeof(string))
            {
                return (T)(object)p.GetString(key, (string)(object)def);
            }
            if (type == typeof(long))
            {
                return (T)(object)p.GetLong(key, (long)(object)def);
            }
            if (type == typeof(int))
            {
                return (T)(object)p.GetInt(key, (int)(object)def);
            }
            if (type == typeof(double))
            {
                return (T)(object)p.GetDouble(key, (double)(object)def);
            }
            if (type == typeof(float))
            {
                return (T)(object)p.GetFloat(key, (float)(object)def);
            }
            if (type == typeof(bool))
            {
                return (T)(object)p.GetBool(key, (bool)(object)def);
            }
            if (type == typeof(IList<object>))
            {
                return (T)(object)p.GetObjectList(key, (IList<object>)(object)def);
            }
            if (type == typeof(List<string>))
            {
                return (T)(object)p.GetStringList(key, (List<string>)(object)def);
            }
            if (type == typeof(IDictionary<string, object>))
            {
                return (T)(object)p.TryGetNode(key, (IDictionary<string, object>)(object)def);
            }
            if (p.ContainsKey(key))
            {
                return (T)p[key];
            }
            return def;
        }

        // PORTED_RVA: 0x4d230e4
        protected void CloseDialog()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4d25554
        protected void SetActiveCameraDrag(bool state)
        {
            if (Manager.GameSceneManager.CurrentScene?.SceneController?.UiController is GlobalMapUiController globalMapUiController)
            {
                globalMapUiController.Container.MapCameraDrag.SetEnable(state);
            }
        }

        // PORTED_RVA: 0x4d25664
        protected void InventoryDialogOnShow(InventoryUiController inventoryUiController)
        {
            inventoryUiController.Show();
            inventoryUiController.Container.InventoryUiGo.SetActive(true);
            inventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
        }

        // PORTED_RVA: 0x4d25770
        protected void InventoryDialogOnHide(InventoryUiController inventoryUiController)
        {
            inventoryUiController.Hide();
            inventoryUiController.HideTooltip();
            inventoryUiController.Container.InventoryUiGo.SetActive(false);
            inventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
        }

        // PORTED_RVA: 0x4d25888
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            _cts.Cancel();
            if (IsShow)
            {
                IsShow = false;
                GetRoot().SetSafeActive(false);
            }

            OnDispose();
            DialogsController = null;
            CallDisposed();
        }

        protected abstract void OnDispose();

        // PORTED_RVA: 0x4d21550
        protected DialogController()
        {
        }
    }
}
