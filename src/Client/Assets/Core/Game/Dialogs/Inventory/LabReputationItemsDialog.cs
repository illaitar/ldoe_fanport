// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.LabReputationItemsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class LabReputationItemsDialog : global::Assets.Core.Game.Dialogs.DialogController
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController InventoryUiController;
        private global::Assets.Core.Game.Dialogs.Inventory.Containers.LabReputationItemsContainer _dialogContainer;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler _buttonsHandler;
        private global::Assets.Core.Game.Dialogs.Inventory.HardMode.LabReputationItemsViewDescription _viewDescription;
        private global::Assets.Core.Models.Resources.IResource _resource;
        private bool _isUseButtonAction;
        private global::Assets.Core.Models.Actions.IActionDescription _buttonAction;
        private global::Assets.Core.Game.Dialogs.Inventory.ILabReputationProgressAnimationController _progressAnimationController;

        public override string DialogId
        {
            // PORTED_RVA: 0x506920c
            get => "lab_reputation_items_dialog";
        }

        // PORTED_RVA: 0x506924c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5069250
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _dialogContainer.Root;
        }

        // PORTED_RVA: 0x5069268
        protected override void OnShow()
        {
            _dialogContainer = InventoryUiController.Container.Get<global::Assets.Core.Game.Dialogs.Inventory.Containers.LabReputationItemsContainer>("lab_reputation_items");
            ActivateDialog();
            UpdateContentViewDescription();
            _dialogContainer.StackDropController.Init(Manager, InventoryUiController, _viewDescription.Stacks, CheckDropCell);
            _buttonsHandler = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler(Manager, SceneController, InventoryUiController);
            _resource = Player.Resources.Get<global::Assets.Core.Models.Resources.IResource>(_viewDescription.ExperienceResourceId);
            _isUseButtonAction = Player.References.Actions.ContainsKey(_viewDescription.ButtonActionId);
            if (_isUseButtonAction)
            {
                _buttonAction = Player.References.Actions[_viewDescription.ButtonActionId];
            }
            _dialogContainer.SetActiveButton(_isUseButtonAction);
            _dialogContainer.SetButtonTerm(_viewDescription.ButtonTerm);
            _dialogContainer.SetStateByResourceType(_viewDescription.IsShowProgress);
            _progressAnimationController = _viewDescription.IsShowProgress
                ? (global::Assets.Core.Game.Dialogs.Inventory.ILabReputationProgressAnimationController)new global::Assets.Core.Game.Dialogs.Inventory.OverflowLabReputationProgressAnimationController(_dialogContainer, _resource as global::Assets.Core.Models.Resources.IExperienceResource, _viewDescription, Manager)
                : new global::Assets.Core.Game.Dialogs.Inventory.EmptyLabReputationProgressAnimationController(_dialogContainer);
            _progressAnimationController.Show();
            UpdateColors();
            UpdateIcons();
            UpdateTexts();
            UpdateRewardsAvailable();
            Attach();
        }

        // PORTED_RVA: 0x5069fe4
        protected override void OnHide()
        {
            DeactivateDialog();
            InnerDispose();
        }

        // PORTED_RVA: 0x5069720
        private void ActivateDialog()
        {
            _dialogContainer.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
        }

        // PORTED_RVA: 0x5069ffc
        private void DeactivateDialog()
        {
            _progressAnimationController.Hide();
            _dialogContainer.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
        }

        // PORTED_RVA: 0x5069854
        private void UpdateContentViewDescription()
        {
            string viewId = GetParam<string>("content_view");
            var contentView = Manager.References.ContentViews[viewId];
            _viewDescription = new global::Assets.Core.Game.Dialogs.Inventory.HardMode.LabReputationItemsViewDescription(contentView.ParamsNode);
        }

        // PORTED_RVA: 0x5069c24
        private void UpdateTexts()
        {
            _dialogContainer.TitleLabel.Term = _viewDescription.TitleLabel;
            _dialogContainer.DescriptionTitle.Term = _viewDescription.DescriptionTitle;
            _dialogContainer.DescriptionText.Term = _viewDescription.DescriptionText;
            _dialogContainer.RewardAvailableLabel.Term = _viewDescription.RewardsAvailableTerm;
        }

        // PORTED_RVA: 0x5069a10
        private void UpdateIcons()
        {
            _dialogContainer.TitleIcon.sprite = Manager.LoadManager.GetSprite(_viewDescription.TitleIcon);
            _dialogContainer.DescriptionIcon.sprite = Manager.LoadManager.GetSprite(_viewDescription.DescriptionIcon);
            int i = 0;
            while (i < _viewDescription.StacksImages.Count)
            {
                var img = _dialogContainer.StackImages[i];
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(img.gameObject, true);
                img.sprite = Manager.LoadManager.GetSprite(_viewDescription.StacksImages[i]);
                i++;
            }
            while (i < _dialogContainer.StackImages.Length)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_dialogContainer.StackImages[i].gameObject, false);
                i++;
            }
        }

        // PORTED_RVA: 0x5069dc4
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _dialogContainer.Button.onClick.AddListener(OnStartButtonClick);
            _dialogContainer.StackDropController.OnDropStack += OnDropStack;
            _resource.AmountChanged += OnExperienceAmountChanged;
        }

        // PORTED_RVA: 0x506a26c
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_dialogContainer != null)
            {
                _dialogContainer.StackDropController.OnDropStack -= OnDropStack;
                _dialogContainer.Button.onClick.RemoveListener(OnStartButtonClick);
            }
            if (_resource != null)
            {
                _resource.AmountChanged -= OnExperienceAmountChanged;
            }
        }

        // PORTED_RVA: 0x506a4dc
        private void OnExperienceAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            UpdateRewardsAvailable();
            _progressAnimationController.UpdateProgress();
            var notify = Manager.CacheManager.Take<global::Assets.Core.Any.NotifyHud.UiNotifyHudController>(global::Assets.Core.Manager.CacheType.Object, "ui_hud");
            double diff = newvalue - oldvalue;
            notify.Init(Manager);
            notify.CachedTransform.position = _dialogContainer.NotifyTransform.position;
            notify.ShowCustomColor("+" + diff.ToString(), 26, 0f, 1.5f, _viewDescription.NotifyColor);
        }

        // PORTED_RVA: 0x5069cc4
        private void UpdateRewardsAvailable()
        {
            bool available = _viewDescription.RewardsAvailableRequirement.Check(Manager.Player);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_dialogContainer.RewardAvailableGO, available);
            _dialogContainer.Button.interactable = available && _isUseButtonAction;
        }

        // PORTED_RVA: 0x50699c0
        private void UpdateColors()
        {
            _dialogContainer.SetProgressBarColor(_viewDescription.ProgressBarColor);
            _dialogContainer.SetProgressTextColor(_viewDescription.ProgressTextColor);
        }

        // PORTED_RVA: 0x506a6a4
        private bool CheckStack(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            return stack != null && !stack.IsEmpty() && stack.GetAmount() > 0;
        }

        // PORTED_RVA: 0x506a7b4
        private void OnDropStack(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            if (CheckStack(cell.Stack))
            {
                DropStack(cell);
            }
        }

        // PORTED_RVA: 0x506a87c
        private void DropStack(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            var category = Manager.References.StackToResourceExchanges[_viewDescription.StackToResourceExchangesCategory];
            var exchange = category[cell.Stack.GetDescription().Id];
            exchange.Make(Manager.Player, cell);
        }

        // PORTED_RVA: 0x506aaac
        private bool CheckDropCell(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack inventoryStack)
        {
            if (_viewDescription == null || Manager == null)
            {
                return false;
            }
            if (!_viewDescription.DropCellInteractRequirement.Check(Manager.Player, Manager.EntityContext.Arguments))
            {
                return false;
            }
            return _viewDescription.Stacks.Contains(inventoryStack.Id);
        }

        // PORTED_RVA: 0x506aca0
        private void OnStartButtonClick()
        {
            if (!_isUseButtonAction)
            {
                return;
            }
            _buttonAction.Make(Player, Player.Context.Arguments);
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x506a1a8
        private void InnerDispose()
        {
            Detach();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }
            _buttonsHandler = null;
            if (_dialogContainer != null)
            {
                _dialogContainer.StackDropController.Dispose();
            }
        }

        // PORTED_RVA: 0x506ad94
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x506ad9c
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x506ada0
        public LabReputationItemsDialog()
        {
        }
    }
}
