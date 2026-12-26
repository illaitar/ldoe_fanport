// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Halloween.CatrinasDialogController
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Resources;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.Halloween
{
    public class CatrinasDialogController : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private IActionDescription _action;
        private IResource _rsource;
        private InventoryButtonsHandler _buttonsHandler;
        private CatrinasDialogContainer _container;
        private float _maxAmount;
        private ContentView _content;
        private CatrinasDialogViewDescription _catrinasDialogViewDescription;

        // PORTED_RVA: 0x50c8548
        public override string DialogId => "catrina";

        // PORTED_RVA: 0x50c8588
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50c858c
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50c85a4
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<CatrinasDialogContainer>("catrinas_dialog");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            AttachButtons();

            _content = Manager.References.ContentViews[GetParam<string>("content_view")];
            _catrinasDialogViewDescription = new CatrinasDialogViewDescription(_content.ParamsNode);
            _rsource = Manager.LocationsManager.Current.Resources[_catrinasDialogViewDescription.ResourceId];
            _action = Manager.References.Actions[_catrinasDialogViewDescription.ActionId];
            _maxAmount = _catrinasDialogViewDescription.MaxResourceAmount;

            _container.AvatarImage.sprite = Manager.LoadManager.GetSprite(_catrinasDialogViewDescription.AvatarImage);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(_content.Sprite);
            _container.TitleIcon.SetNativeSize();
            _container.TitleLabel.text = LocalizationManager.GetTranslation(_content.Name);
            _container.ButtonLabel.text = LocalizationManager.GetTranslation(_catrinasDialogViewDescription.ButtonLabel);
            _container.PointsLabel.text = LocalizationManager.GetTranslation(_catrinasDialogViewDescription.PointsCaption);
            _container.DialogDescriptionLabel.text = LocalizationManager.GetTranslation(_catrinasDialogViewDescription.DialogDescription);

            UpdateView();
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
        }

        // PORTED_RVA: 0x50c8ef4
        private void UpdateView()
        {
            Arguments args = new Arguments();
            args.AddEntity("location", Manager.LocationsManager.Current);
            _container.CompleteButton.interactable = _action.Check(Player, args);

            float amount = (float)_rsource.GetAmount();
            _container.AmountLabel.text = amount.ToString();
            float progress = amount / _maxAmount;
            _container.Bar.fillAmount = progress;
            _container.MessageLabel.text = LocalizationManager.GetTranslation(progress >= 1f ? _catrinasDialogViewDescription.CompleteMessage : _content.Description);
        }

        // PORTED_RVA: 0x50c91b4
        private void OnCompleteButtonClick()
        {
            Arguments args = new Arguments();
            args.AddEntity("location", Manager.LocationsManager.Current);
            if (!_action.Check(Player, args))
            {
                return;
            }

            _action.Make(Player, args);
            if (!string.IsNullOrEmpty(_catrinasDialogViewDescription.LocationActionId))
            {
                LocationActionDescriptionBase actionDescr = Player.References.LocationActions[_catrinasDialogViewDescription.LocationActionId];
                BattleController battleController = (BattleController)DialogsController.SceneController;
                ILocationAction locationAction = FactoryManager.Factory.Build<ILocationAction>(actionDescr.Type, actionDescr, battleController.Location, Player.Character);
                battleController.Location.Actions.AddAction(locationAction);
            }

            _container.CompleteButton.interactable = false;
            if (!string.IsNullOrEmpty(_content.Sound))
            {
                Manager.SoundManager.PlaySound(_content.Sound);
            }

            Manager.ModelView.DialogsModel.HideDialog();
        }

        // PORTED_RVA: 0x50c960c
        protected override void OnHide()
        {
            _container.Root.SetSafeActive(false);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50c96ec
        public void OnCancel(BaseEventData eventData)
        {
            Manager.ModelView.DialogsModel.HideDialog();
        }

        // PORTED_RVA: 0x50c96f0
        protected override void OnNativeReturn()
        {
            Manager.ModelView.DialogsModel.HideDialog();
        }

        // PORTED_RVA: 0x50c95d8
        private void OnCloseClick()
        {
            Manager.ModelView.DialogsModel.HideDialog();
        }

        // PORTED_RVA: 0x50c8b4c
        private void AttachButtons()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(OnCloseClick);
            if (_container != null)
            {
                _container.CompleteButton.onClick.AddListener(OnCompleteButtonClick);
            }
        }

        // PORTED_RVA: 0x50c96f4
        private void DetachButtons()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(OnCloseClick);
            if (_container != null)
            {
                _container.CompleteButton.onClick.RemoveListener(OnCompleteButtonClick);
            }
        }

        // PORTED_RVA: 0x50c96a4
        private void InnerDispose()
        {
            DetachButtons();
            _container = null;
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }

            _buttonsHandler = null;
        }

        // PORTED_RVA: 0x50c9840
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50c9844
        public CatrinasDialogController()
        {
        }
    }
}
