// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.Options.CatOptionsController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Coop.Start;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Sync.Views.Ui;
using Core.Sync.Controllers.Ui;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Cats.Playpen.Options
{
    public class CatOptionsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly CoopPlayerOptionsContainer _container;
        private readonly UiSelectController _uiSelectController;
        private readonly Dictionary<string, ICatButtonAction> _actions = new Dictionary<string, ICatButtonAction>();

        // PORTED_RVA: 0x527d414
        public CatOptionsController(
            GameManager manager,
            CoopPlayerOptionsContainer container,
            CatsListDialogDescription dialogViewDescription)
        {
            _manager = manager;
            _container = container;
            _uiSelectController = new UiSelectController(_manager.SoundManager, _container.ActionGroupView);
            AddAction(new RenameCatAction(_manager, _manager.ModelView.DialogsModel.OverlayDialogs));
            AddAction(new RemoveCatAction(_manager, _manager.ModelView.DialogsModel.OverlayDialogs, dialogViewDescription.ConfirmRemoveCatOptions));
        }

        // PORTED_RVA: 0x52898a0
        protected override void OnActivate()
        {
            _uiSelectController.Activate();
            Attach();
        }

        // PORTED_RVA: 0x52899c0
        protected override void OnDeactivate()
        {
            Hide();
            _uiSelectController.Deactivate();
            Detach();
        }

        // PORTED_RVA: 0x52898cc
        private void Attach()
        {
            _uiSelectController.OnSelectChanged += OnActionSelected;
            _container.BackgroundButton.EventPointerDown += OnBackgroundClicked;
        }

        // PORTED_RVA: 0x5289a20
        private void Detach()
        {
            _uiSelectController.OnSelectChanged -= OnActionSelected;
            _container.BackgroundButton.EventPointerDown -= OnBackgroundClicked;
        }

        // PORTED_RVA: 0x527e4ec
        public void Show(CatInventoryStackBase catStack)
        {
            SetActiveItems(catStack);
            _container.Show();
        }

        // PORTED_RVA: 0x52899f0
        private void Hide()
        {
            _uiSelectController.ClearCurrentSelected();
            _container.Hide();
        }

        // PORTED_RVA: 0x5289744
        private void AddAction(ICatButtonAction action)
        {
            _actions.Add(action.Id, action);
        }

        // PORTED_RVA: 0x5289b14
        private void SetActiveItems(CatInventoryStackBase catStack)
        {
            foreach (ICatButtonAction action in _actions.Values)
            {
                action.SetCatStack(catStack);
                _uiSelectController.SetActiveItem(action.Id, action.IsActive);
            }
        }

        // PORTED_RVA: 0x5289de0
        private void OnActionSelected(IUiSelectView oldItem, IUiSelectView newItem)
        {
            if (newItem == null)
            {
                return;
            }

            _actions[newItem.Id].Do();
            Hide();
        }

        // PORTED_RVA: 0x5289f3c
        private void OnBackgroundClicked(PointerEventData obj)
        {
            Hide();
        }
    }
}
