// PORTED_CLASS: Assets.Core.Game.Dialogs.Preinitialized.PreinitializedDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Scenes;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Preinitialized
{
    public abstract class PreinitializedDialogController : IPreinitializedDialogController
    {
        protected readonly GameManager _manager;
        protected readonly string _prefabPath;
        protected readonly IResourcesContext _resourcesContext;
        protected readonly RectTransform _parentTransform;
        protected DialogsController _dialogsController;
        private IDictionary<string, object> _param = EmptyRaw.Default;

        public abstract string DialogId { get; }

        // PORTED_RVA: 0x4ed96e8
        // PORTED_RVA: 0x4ed96f0
        public bool IsShow { get; private set; }

        // PORTED_RVA: 0x4ed96f8
        protected IDictionary<string, object> GetParams()
        {
            return new Dictionary<string, object>(_param);
        }

        // PORTED_RVA: 0x4ed9774
        protected PreinitializedDialogController(
            GameManager manager,
            string prefabKey,
            IResourcesContext resourcesContext,
            RectTransform parentTransform)
        {
            _manager = manager;
            _prefabPath = _manager.References.Dialogs[prefabKey].PathBundle;
            _resourcesContext = resourcesContext;
            _parentTransform = parentTransform;
        }

        // PORTED_RVA: 0x4ed98bc
        public void Init()
        {
            OnInit();
        }

        // PORTED_RVA: 0x4ed98cc
        public void Show(IDictionary<string, object> param = null)
        {
            if (IsShow)
            {
                return;
            }

            IsShow = true;
            _manager.InputController.InputSource.InputStateMachine.SetState(InputState.GeneralUI);
            _param = param ?? EmptyRaw.Default;
            OnShow();
            _manager.ModelView.UiFrameModelView.SetFrameMode(true, true);
            _dialogsController.SceneController.UiController.EnableUi(false);
        }

        // PORTED_RVA: 0x4ed9af0
        public void Hide()
        {
            if (!IsShow)
            {
                return;
            }

            IsShow = false;
            _manager.InputController.InputSource.InputStateMachine.SetPreviousState();
            _manager.ModelView.UiFrameModelView.ResetFrameMode();
            _dialogsController.SceneController.UiController.EnableUi(true);
            OnHide();
            _param.Clear();
        }

        // PORTED_RVA: 0x4ed9d04
        public void SetDialogsController(DialogsController dialogsController)
        {
            _dialogsController = dialogsController;
        }

        // PORTED_RVA: 0x4ed9d0c
        public void NativeReturn()
        {
            OnNativeReturn();
        }

        // PORTED_RVA: 0x4ed9d1c
        public void Dispose()
        {
            if (IsShow)
            {
                IsShow = false;
                GetRoot().SetSafeActive(false);
            }

            OnDispose();
            _param.Clear();
        }

        protected abstract void OnInit();
        protected abstract void OnShow();
        protected abstract void OnHide();
        protected abstract void OnNativeReturn();
        protected abstract GameObject GetRoot();
        protected abstract void OnDispose();

        // PORTED_RVA: 0x679d7e4
        protected T GetParam<T>(string key, T def = default)
        {
            return _param.ContainsKey(key) ? ConvertItem<T>(_param[key]) : def;
        }

        // PORTED_RVA: 0x679d408
        private T ConvertItem<T>(object item)
        {
            return item is IConvertible ? (T)Convert.ChangeType(item, typeof(T)) : (T)item;
        }
    }
}
