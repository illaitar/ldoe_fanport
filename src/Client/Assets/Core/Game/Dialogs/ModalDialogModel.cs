// PORTED_CLASS: Assets.Core.Game.Dialogs.ModalDialogModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Client.Manager.ModelViews;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Core.Game.Dialogs
{
    public sealed class ModalDialogModel
    {
        private readonly Transform _dialogTransform;
        private readonly WindowLayerContext _windowLayerContext;
        private GameManager _manager;
        private IModalWindow _dialogController;

        // PORTED_RVA: 0x4d2d66c
        // PORTED_RVA: 0x4d2d708
        public event Action DialogHide;

        // PORTED_RVA: 0x4d2d7a4
        public string Id => Description.Id;

        // PORTED_RVA: 0x4d2d7bc
        public OverlayDialogDescription Description { get; }

        // PORTED_RVA: 0x4d2d7c4
        public ModalDialogModel(
            OverlayDialogDescription dialogDescription,
            Transform dialogTransform,
            WindowLayerContext windowLayerContext = default)
        {
            Description = dialogDescription;
            _dialogTransform = dialogTransform;
            _windowLayerContext = windowLayerContext;
        }

        // PORTED_RVA: 0x4d2d824
        public void Init(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x6744fec
        public T Get<T>() where T : IModalWindow
        {
            if (_dialogController is ModalDialogController controller && controller.NotCache)
            {
                RemoveDialogController();
            }

            if (_dialogController == null)
            {
                _dialogController = LoadController();
                _dialogController.SetId(Id);
                ConfigureWindowLayerContext(_dialogController);
                _dialogController.Init(_manager);
                _dialogController.DialogHidden += DialogHidden;
            }

            _dialogController.Blocked = true;
            return (T)_dialogController;
        }

        // PORTED_RVA: 0x4d2d82c
        public void SetDialog(IModalWindow dialog)
        {
            _dialogController = dialog;
            ConfigureWindowLayerContext(_dialogController);
        }

        // PORTED_RVA: 0x4d2d85c
        private void ConfigureWindowLayerContext(IModalWindow dialogController)
        {
            if (dialogController is IWindowLayerContextAware aware)
            {
                aware.SetWindowLayerContext(_windowLayerContext);
            }
        }

        // PORTED_RVA: 0x4d2d928
        private IModalWindow LoadController()
        {
            if (Description.UiTechnology == WindowUiTechnology.UiToolkit)
            {
                throw new InvalidOperationException(
                    "Overlay dialog '" + Id + "' is configured for UI Toolkit and has no prefab. Register its model in DialogModelFactory so it is shown by the UI Toolkit dialogs.");
            }

            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.OverlayDialogs).Get<GameObject>(Description.PathBundle);
            return Object.Instantiate(prefab.GetComponent<ModalDialogController>(), _dialogTransform, false);
        }

        // PORTED_RVA: 0x4d2da9c
        public bool IsShow()
        {
            return _dialogController != null && _dialogController.IsShow;
        }

        // PORTED_RVA: 0x4d2db4c
        public void Hide()
        {
            if (IsShow())
            {
                _dialogController.Hide();
            }
        }

        // PORTED_RVA: 0x4d2dc08
        private void DialogHidden()
        {
            DialogHide?.Invoke();
            if (!SystemRequirementHelper.LowMemory() && SystemRequirementHelper.CanCache(_manager.References))
            {
                return;
            }

            if (_dialogController != null && Description.Unload && !_dialogController.Blocked)
            {
                RemoveDialogController();
            }
        }

        // PORTED_RVA: 0x4d2df00
        public bool DialogLoaded()
        {
            return _dialogController != null;
        }

        // PORTED_RVA: 0x4d2dd14
        private void RemoveDialogController()
        {
            if (_dialogController == null)
            {
                return;
            }

            _dialogController.DialogHidden -= DialogHidden;
            if (_dialogController.IsShow)
            {
                _dialogController.Hide();
            }

            DestroyController(_dialogController);
            _dialogController = null;
        }

        // PORTED_RVA: 0x4d2df10
        private static void DestroyController(IModalWindow dialogController)
        {
            dialogController.Dispose();
            dialogController.DestroySelf();
        }

        // PORTED_RVA: 0x4d2e00c
        public void Dispose()
        {
            RemoveDialogController();
        }

        // PORTED_RVA: 0x4d2e010
        public IShowDialogIntention Show(IDictionary<string, object> newItemParam)
        {
            IModalWindow controller = Get<IModalWindow>();
            controller.SetupParams(newItemParam);
            controller.Show();
            return controller;
        }
    }
}
