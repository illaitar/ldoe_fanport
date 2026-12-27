// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingDialog
namespace Assets.Core.Game.Dialogs.Inventory.Recycling
{
    public class RecyclingDialog : global::Assets.Core.Game.Dialogs.DialogController, global::Assets.Core.Game.Dialogs.IWorkbenchDialog
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController InventoryUiController;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler _buttonsHandler;
        private global::Assets.Core.Game.Dialogs.SkipButtonsHandler _skipButtonsHandler;
        private global::Assets.Core.Game.Dialogs.Inventory.IBuildingButtonController _gradeButtonController;
        private global::Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingContainer _container;
        private global::Assets.Core.Models.Builder.Workbench.IWorkbench _workbench;
        private long _lastTs;
        private global::Assets.Core.Game.Dialogs.Inventory.Recycling.View.RecyclingViewDescription _recyclingView;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;
        private global::Assets.Core.Manager.ServerCommands.IServerCommandModel _commandModel;
        private string _lastExperienceResourceId;
        private bool _showItemExperienceBar;

        // PORTED_RVA: 0x50a6534
        public global::Assets.Core.Models.Builder.Workbench.IWorkbench Workbench => _workbench;

        // PORTED_RVA: 0x50a653c
        public override string DialogId => "recycling";

        // PORTED_RVA: 0x50a657c
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50a6594
        protected override void OnInit()
        {
            _recyclingView = Manager.References.RecyclingView;
            _commandModel = Manager.Player.ServerCommandModel;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.Set<global::Assets.Core.Models.Entity.IEntity>("player", Manager.Player);
        }

        // PORTED_RVA: 0x50a6684
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<global::Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingContainer>("recycling");
            Attach();
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.ListButton.onClick.AddListener(OnListButtonClick);
            _workbench = GetParam<global::Assets.Core.Models.Builder.Workbench.IWorkbench>("workbench", null);
            _skipButtonsHandler = new global::Assets.Core.Game.Dialogs.SkipButtonsHandler(
                Manager,
                _commandModel,
                _workbench,
                GetParam<string>("uid", null),
                GetParam<string>("location", null),
                _container.SkipButtonGo,
                _container.SkipButton,
                _container.AdsButtonContainer);
            string furnitureId = Manager.References.WorkbenchesView[_workbench.Id].FurnitureId;
            string structureName = Manager.References.FurnitureViews[furnitureId].Name;
            if (!string.IsNullOrEmpty(structureName))
            {
                _container.Title.Term = structureName;
            }
            _container.Tip.Term = GetParam<string>("tip", null);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.ListButtonGo, GetParam<bool>("show_list_button", false));
            _showItemExperienceBar = GetParam<bool>("show_category_progress", false);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.ItemExperienceBar.gameObject, _showItemExperienceBar);
            _container.InputInventory.Init(Manager, _workbench.InputInventories, InventoryUiController.InventoryViewModel, 25);
            _container.OutputInventory.Init(Manager, _workbench.OutputInventories, InventoryUiController.InventoryViewModel, 25);
            _workbench.Started += OnStarted;
            _workbench.Stopped += OnStopped;
            UpdateWorked();
            _workbench.StartWorkbenchFail += OnWorkbenchFail;
            _workbench.Changed += OnWorkbenchChanged;
            UpdateInputInventories();
            for (int i = 0; i < _container.RecyclingResultInfo.Count; i++)
            {
                _container.RecyclingResultInfo[i].Init(Manager, InventoryUiController.InventoryViewModel, _workbench, i);
            }
            UpdateResultInfo();
            _container.RecyclingTypes.Init(Manager);
            ShowTypesList(false);
            _buttonsHandler = new global::Assets.Core.Game.Dialogs.Inventory.ConversionButtonsHandler(
                Manager,
                DialogsController.SceneController,
                InventoryUiController,
                _workbench.InputInventories,
                null);
            SetupGradeButton();
        }

        // PORTED_RVA: 0x50a86e8
        private void SetupGradeButton()
        {
            var building = GetParam<global::Assets.Core.Models.Builder.Building.IBuilding>("building", null);
            if (building is global::Assets.Core.Models.Builder.Building.IFurnitureBuilding furniture)
            {
                _gradeButtonController = new global::Assets.Core.Game.Dialogs.Inventory.GradeUpBuildingButtonController(
                    Manager,
                    InventoryUiController,
                    Manager.LocationsManager.Current.BuilderModel,
                    furniture,
                    _container.GradeButton,
                    OnBuildingUpgraded);
                _gradeButtonController.Activate();
                return;
            }
            if (_container.GradeButton.gameObject.activeSelf)
            {
                _container.GradeButton.gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x50a88f4
        private void OnBuildingUpgraded(global::Assets.Core.Models.Builder.Building.IBuilding newBuilding)
        {
            if (newBuilding != null && newBuilding.TryGetProperty<global::Assets.Core.Models.Builder.Workbench.IWorkbench>("workbench", out var workbench))
            {
                var param = new global::System.Collections.Generic.Dictionary<string, object>(_param);
                param["workbench"] = workbench;
                param["uid"] = newBuilding.UId;
                param["building"] = newBuilding;
                Manager.ModelView.DialogsModel.ShowDialogAsync(new global::Assets.Core.Manager.ModelViews.DialogParams(DialogId, param));
                return;
            }
            CloseDialog();
        }

        // PORTED_RVA: 0x50a8bb4
        private void OnWorkbenchFail()
        {
            string failTerm = Manager.References.WorkbenchesView[_workbench.Id].FailNotificationTerm;
            _container.ShowFailNotification(global::I2.Loc.LocalizationManager.GetTranslation(failTerm));
        }

        // PORTED_RVA: 0x50a8664
        private void ShowTypesList(bool state)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.RecyclingTypes.Root, state);
            _container.ProcessGroup.alpha = state ? 0f : 1f;
            _container.ProcessGroup.blocksRaycasts = !state;
        }

        // PORTED_RVA: 0x50a8d88
        private void OnListButtonClick()
        {
            ShowTypesList(!_container.RecyclingTypes.Root.activeSelf);
        }

        // PORTED_RVA: 0x50a8dc8
        private void SecondsRateOnTick()
        {
            long now = (long)Manager.TsNow.Now;
            if (_lastTs == now)
            {
                return;
            }
            _lastTs = now;
            UpdateTimeAndSkip();
        }

        // PORTED_RVA: 0x50a8eb4
        private async void UpdateTimeAndSkip()
        {
            _container.TimeLabel.text = _workbench.Working
                ? global::Utils.TextHelper.ParsTime(_workbench.GetInverseProgress() + 1d, false)
                : string.Empty;
            var skipData = await _skipButtonsHandler.UpdateAsync();
            if (_container.PriceEnabledState != null)
            {
                _container.PriceEnabledState.State = !skipData.FreeSkipAvailable ? 1 : 0;
            }
            if (!skipData.FreeSkipAvailable)
            {
                _container.SkipAmountLabel.text = _workbench.SkipPriceAmount().ToString(global::System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        // PORTED_RVA: 0x50a8f5c
        private void OnStopped(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            UpdateWorked();
        }

        // PORTED_RVA: 0x50a8f60
        private void OnStarted(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            UpdateWorked();
        }

        // PORTED_RVA: 0x50a7438
        private void UpdateWorked()
        {
            UpdateTimeAndSkip();
            if (_workbench.Working)
            {
                _container.WorkAnimation.Play(false, null);
                _container.LinesAnimation.Play("RecyclingProcess");
            }
            else
            {
                _container.WorkAnimation.Stop();
                _container.LinesAnimation.Stop();
            }
        }

        // PORTED_RVA: 0x50a8f64
        private void OnWorkbenchChanged(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            UpdateInputInventories();
            UpdateResultInfo();
        }

        // PORTED_RVA: 0x50a823c
        private void UpdateResultInfo()
        {
            foreach (var resultInfo in _container.RecyclingResultInfo)
            {
                resultInfo.UpdateResultInfo();
            }
        }

        // PORTED_RVA: 0x50a7570
        private void UpdateInputInventories()
        {
            if (_workbench.InputInventories.IsEmpty())
            {
                _lastExperienceResourceId = string.Empty;
                _container.InputInventory.Container.Cells[0].SetActive(true);
                foreach (var chanceLabel in _container.ChanceLabels)
                {
                    chanceLabel.text = string.Empty;
                }
                foreach (var animatedLines in _container.AnimatedLines)
                {
                    foreach (var line in animatedLines.Lines)
                    {
                        global::Extensions.StringExtensionCanvasExtension.SetSafeActive(line, false);
                    }
                }
                if (_container.ItemExperienceBar.IsPlaing)
                {
                    _container.ItemExperienceBar.AddOnAnimationFinish(OnBarAnimated);
                }
                else
                {
                    ResetBar();
                }
                return;
            }
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.TipLabelGo, !_showItemExperienceBar);
            var stack = _workbench.InputInventories.InventoryParts[0].Cells[0].Stack;
            var recyclingItemView = _recyclingView.RecyclingItems[stack.Id];
            string expResourceId = _recyclingView.RecyclingTypes[recyclingItemView.RecyclingType];
            InitItemExperienceBar(expResourceId, recyclingItemView);
            int i = 0;
            while (i < recyclingItemView.ProbabilityAmountIds.Count)
            {
                int percent = CalcAtLeastOneResourceDroppedPercent(i);
                _container.ChanceLabels[i].text = percent.ToString() + "%";
                foreach (var line in _container.AnimatedLines[i].Lines)
                {
                    global::Extensions.StringExtensionCanvasExtension.SetSafeActive(line, percent > 0);
                }
                i++;
            }
            while (i < _container.ChanceLabels.Count)
            {
                _container.ChanceLabels[i].text = string.Empty;
                foreach (var line in _container.AnimatedLines[i].Lines)
                {
                    global::Extensions.StringExtensionCanvasExtension.SetSafeActive(line, false);
                }
                i++;
            }
            bool isDragBox = stack.GetDescription().Tags.Contains("drag_box");
            _container.InputInventory.Container.Cells[0].SetActive(!isDragBox);
        }

        // PORTED_RVA: 0x50a9760
        private int CalcAtLeastOneResourceDroppedPercent(int itemIndex)
        {
            var stack = _workbench.InputInventories.InventoryParts[0].Cells[0].Stack;
            var itemView = _recyclingView.RecyclingItems[stack.Id];
            var args = new global::Assets.Core.Models.Arguments.Arguments(_arguments);
            if (stack is global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack durabilityStack)
            {
                args.AddDouble("durability", (double)durabilityStack.Durability / (double)durabilityStack.GetMaximumDurability());
            }
            double probability = Manager.References.Amounts[itemView.ProbabilityAmountIds[itemIndex]].Amount.Generate(_workbench, args);
            double attemptsRaw = Manager.References.Amounts[itemView.AttemptsCountsIds[itemIndex]].Amount.Generate(_workbench, args);
            int attempts = (int)global::System.Math.Round((float)attemptsRaw);
            double failProb = 1d;
            if (attempts < 1)
            {
                if (_recyclingView.CanAttemptsCountBeLessThenOne)
                {
                    return (int)((1d - failProb) * 100d);
                }
                attempts = 1;
            }
            while (attempts != 0)
            {
                failProb *= (1d - probability);
                attempts--;
            }
            return (int)((1d - failProb) * 100d);
        }

        // PORTED_RVA: 0x50a95d8
        private void InitItemExperienceBar(string experienceResourceId, global::Assets.Core.Game.Dialogs.Inventory.Recycling.View.RecyclingItemViewDescription recyclingItemView)
        {
            if (!_showItemExperienceBar)
            {
                return;
            }
            if (_lastExperienceResourceId != experienceResourceId)
            {
                _lastExperienceResourceId = experienceResourceId;
                _container.ItemExperienceBar.Dispose();
                var expRes = Manager.Player.Resources.Get<global::Assets.Core.Models.Resources.IExperienceResource>(experienceResourceId);
                _container.ItemExperienceBar.Init(Manager, expRes);
            }
            _container.ItemExperienceBar.SetIncBarFillAmount(recyclingItemView.ExperienceIncrement);
        }

        // PORTED_RVA: 0x50aa6b0
        private void OnBarAnimated()
        {
            ResetBar();
        }

        // PORTED_RVA: 0x50a9594
        private void ResetBar()
        {
            _container.ItemExperienceBar.Dispose();
            if (!_container.TipLabelGo.activeSelf)
            {
                _container.TipLabelGo.SetActive(true);
            }
        }

        // PORTED_RVA: 0x50aa6b4
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x50aa6bc
        private void OnActionClear()
        {
            if (_container.SkipButton != null)
            {
                _container.SkipButton.interactable = true;
            }
        }

        // PORTED_RVA: 0x50aa754
        private void OnActionAdded(global::Assets.Core.Manager.ServerCommands.IClientCommand command)
        {
            if (_container.SkipButton != null)
            {
                _container.SkipButton.interactable = false;
            }
        }

        // PORTED_RVA: 0x50a723c
        private void Attach()
        {
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
            Manager.ModelView.SecondsRate.OnTick += SecondsRateOnTick;
        }

        // PORTED_RVA: 0x50aa7ec
        private void Detach()
        {
            if (_commandModel != null)
            {
                _commandModel.OnActionAdded -= OnActionAdded;
                _commandModel.OnActionClear -= OnActionClear;
            }
            Manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
        }

        // PORTED_RVA: 0x50aa9ec
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50aab90
        private void InnerDispose()
        {
            Detach();
            if (_gradeButtonController != null)
            {
                _gradeButtonController.Deactivate();
                _gradeButtonController = null;
            }
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
            _skipButtonsHandler?.Dispose();
            if (_workbench != null)
            {
                _workbench.Changed -= OnWorkbenchChanged;
                _workbench.StartWorkbenchFail -= OnWorkbenchFail;
                _workbench.Started -= OnStarted;
                _workbench.Stopped -= OnStopped;
                _workbench = null;
            }
            if (_container != null)
            {
                _container.ListButton.onClick.RemoveListener(OnListButtonClick);
                _container.InputInventory.Dispose();
                _container.OutputInventory.Dispose();
                _container.RecyclingTypes.Dispose();
                _container.ItemExperienceBar.Dispose();
                _lastExperienceResourceId = string.Empty;
                foreach (var resultInfo in _container.RecyclingResultInfo)
                {
                    resultInfo.Dispose();
                }
                _container = null;
            }
        }

        // PORTED_RVA: 0x50ab218
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50ab21c
        public RecyclingDialog()
        {
        }
    }
}
