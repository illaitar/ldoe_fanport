// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.OverlayDialogsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Assets.Core.Sync.Controllers.Social.Clan.Search;
using Client.Manager.ModelViews;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public sealed class OverlayDialogsController : ControllerBase
    {
        public Canvas DialogsCanvas;
        public CanvasScaler DialogsCanvasScaler;
        [SerializeField]
        private Transform DialogsPlace;
        [SerializeField]
        private WindowLayerContext _windowLayerContext;
        [SerializeField]
        private SearchClanMembersDialogController SearchClanMembersDialogController;
        private GameManager _manager;
        private Dictionary<string, ModalDialogModel> _dialogs = new Dictionary<string, ModalDialogModel>();

        // PORTED_RVA: 0x4f150ac
        // PORTED_RVA: 0x4f1515c
        public event Action<ModalDialogModel> OnCurrentDialogHide;

        // PORTED_RVA: 0x4f1520c
        // PORTED_RVA: 0x4f15214
        public string CurrentDialogId { get; private set; } = string.Empty;

        // PORTED_RVA: 0x6758584
        public T Get<T>(string id) where T : IModalWindow
        {
            return _dialogs[id].Get<T>();
        }

        // PORTED_RVA: 0x4f1521c
        public IModalWindow Get(string id)
        {
            return _dialogs[id].Get<IModalWindow>();
        }

        // PORTED_RVA: 0x4f15294
        public ModalDialogModel GetDialogModel(string id)
        {
            return _dialogs[id];
        }

        // PORTED_RVA: 0x4f152ec
        public bool DialogLoaded(string id)
        {
            return _dialogs[id].DialogLoaded();
        }

        // PORTED_RVA: 0x4f15350
        public bool IsUiToolkitDialog(string id)
        {
            return _manager.ModalDialogsManager.CanShowUiToolkitDialog(id);
        }

        // PORTED_RVA: 0x4f15374
        public IShowDialogIntention ShowDialog(string newItemIdDialog, IDictionary<string, object> newItemParam)
        {
            if (_manager.ModalDialogsManager.CanShowUiToolkitDialog(newItemIdDialog))
            {
                return _manager.ModalDialogsManager.ShowUiToolkitDialog(newItemIdDialog, newItemParam);
            }

            return _dialogs[newItemIdDialog].Show(newItemParam);
        }

        // PORTED_RVA: 0x4f15434
        public void Init(GameManager manager, IMainSceneController sceneController)
        {
            _manager = manager;
            _dialogs = new Dictionary<string, ModalDialogModel>(_manager.References.OverlayDialogs.Count);
            foreach (KeyValuePair<string, OverlayDialogDescription> kvp in _manager.References.OverlayDialogs)
            {
                ModalDialogModel model = new ModalDialogModel(kvp.Value, GetUguiDialogRoot(kvp.Value), _windowLayerContext);
                model.Init(_manager);
                _dialogs.Add(kvp.Key, model);
            }

            AddPreloadedDialogs();
        }

        // PORTED_RVA: 0x4f157c4
        private void AddPreloadedDialogs()
        {
            AddPreloadedDialog("search_clan_members", SearchClanMembersDialogController);
        }

        // PORTED_RVA: 0x4f15810
        private void AddPreloadedDialog(string key, IModalWindow dialogController)
        {
            OverlayDialogDescription desc = new OverlayDialogDescription(key, string.Empty, false, global::Assets.Core.Any.Consts.EmptyNode);
            ModalDialogModel model = new ModalDialogModel(desc, GetUguiDialogRoot(desc), _windowLayerContext);
            model.SetDialog(dialogController);
            dialogController.Init(_manager);
            _dialogs.Add(key, model);
        }

        // PORTED_RVA: 0x4f15700
        private Transform GetUguiDialogRoot(OverlayDialogDescription dialogDescription)
        {
            if (dialogDescription.UiTechnology == WindowUiTechnology.Ugui &&
                dialogDescription.UseLayerHost &&
                _windowLayerContext != null &&
                _windowLayerContext.TryGetUguiCanvas(dialogDescription.UiLayer, out Canvas canvas))
            {
                return canvas.transform;
            }

            return DialogsPlace;
        }

        // PORTED_RVA: 0x4f15a08
        public IModalWindow GetCurrentDialog()
        {
            ModalDialogModel currentDialogModel = GetCurrentDialogModel();
            if (currentDialogModel == null)
            {
                return null;
            }

            return currentDialogModel.Get<IModalWindow>();
        }

        // PORTED_RVA: 0x4f15b90
        public void SetWindowLayerContext(WindowLayerContext windowLayerContext)
        {
            _windowLayerContext = windowLayerContext;
        }

        // PORTED_RVA: 0x4f15a64
        private ModalDialogModel GetCurrentDialogModel()
        {
            return _dialogs.Values.FirstOrDefault(dialog => dialog.IsShow());
        }

        // PORTED_RVA: 0x4f15b98
        public bool IsShow(string dialogId)
        {
            if (_dialogs.TryGetValue(dialogId, out ModalDialogModel model) && model.IsShow())
            {
                CurrentDialogId = dialogId;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x4f15c38
        public void Hide(string dialogId)
        {
            CurrentDialogId = string.Empty;
            if (_dialogs.TryGetValue(dialogId, out ModalDialogModel model))
            {
                model.Hide();
                OnCurrentDialogHide?.Invoke(model);
            }
        }

        // PORTED_RVA: 0x4f15cf8
        public void CallHide(string dialogId)
        {
            if (!string.IsNullOrEmpty(dialogId))
            {
                CurrentDialogId = string.Empty;
                if (_dialogs.TryGetValue(dialogId, out ModalDialogModel model))
                {
                    OnCurrentDialogHide?.Invoke(model);
                }
            }
        }

        // PORTED_RVA: 0x4f15db8
        public void AddOnHideCurrent(Action<ModalDialogModel> action)
        {
            OnCurrentDialogHide += action;
        }

        // PORTED_RVA: 0x4f15dbc
        public void RemoveOnHideCurrent(Action<ModalDialogModel> action)
        {
            OnCurrentDialogHide -= action;
        }

        // PORTED_RVA: 0x4f15dc0
        public override void Dispose()
        {
            foreach (KeyValuePair<string, ModalDialogModel> kvp in _dialogs)
            {
                kvp.Value.Dispose();
            }

            _dialogs.Clear();
            OnCurrentDialogHide = null;
        }

        // PORTED_RVA: 0x4f15f3c
        public OverlayDialogsController()
        {
        }
    }
}
