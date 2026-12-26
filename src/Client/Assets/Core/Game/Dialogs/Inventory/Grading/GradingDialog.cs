// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Grading.GradingDialog
using System.Collections;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.Grading.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.Grading
{
    public class GradingDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private GradingContainer _container;
        private InventoryViewModel _inventoryViewModel;
        private FilterButtonsHandler _buttonsHandler;
        private GradingDialogViewDescription _gradingDialogView;
        private IInventories _inventory;
        private IInventoryCell _inCell;
        private IInventoryCell _outCell;
        private IInventoryCell _busterCell;
        private IActionDescription _gradeAction;
        private static string GradingItemFailKey = "GradingItemFail";
        private static string GradingItemLockKey = "GradingItemLock";
        private static string GradingItemSuccessKey = "GradingItemSuccess";
        private Coroutine _resetCoroutine;

        // PORTED_RVA: 0x50cb178
        public override string DialogId => "grading";

        // PORTED_RVA: 0x50cb1b8
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50cb1d0
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
        }

        // PORTED_RVA: 0x50cb1ec
        protected override void OnShow()
        {
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);

            ContentView contentView = Manager.References.ContentViews["grading_dialog"];
            _gradingDialogView = new GradingDialogViewDescription(contentView.ParamsNode);
            _container = InventoryUiController.Container.Get<GradingContainer>("grading");
            _container.Root.SetActive(true);
            _container.ShopButton.onClick.AddListener(OnShopClick);
            _container.ConfirmButton.onClick.AddListener(OnConfirmClick);
            _container.InputCellCountLabel.text = LocalizationManager.GetTranslation(contentView.Name);

            _inventory = Player.PlayerInventories.Get("toys_grading");
            _inventory.InventoryChanged += OnInventoryChanged;

            _inCell = _inventory.InventoryParts[0].Cells[0];
            _container.InputCell.Init(Manager, _inventoryViewModel, _inventory, _inCell, 0, 0);
            _container.InputCell.SetActive(true);
            _inventoryViewModel.AddSlot(_inCell, _container.InputCell);

            _outCell = _inventory.InventoryParts[0].Cells[1];
            _container.OutputCell.Init(Manager, _inventoryViewModel, _inventory, _outCell, 0, 1);
            _container.OutputCell.SetActive(true);
            _inventoryViewModel.AddSlot(_outCell, _container.OutputCell);

            _busterCell = _inventory.InventoryParts[0].Cells[2];
            _container.BusterCell.Init(Manager, _inventoryViewModel, _inventory, _busterCell, 0, 2);
            _container.BusterCell.SetActive(true);
            _inventoryViewModel.AddSlot(_busterCell, _container.BusterCell);

            _buttonsHandler = new FilterButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController, _inventory);
            _container.CellAnimation.Reset();
            UpdateView();
        }

        // PORTED_RVA: 0x50cc72c
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50cbb54
        private void UpdateView()
        {
            bool isMax = false;
            bool canGrade;
            int requiredAmount;
            bool isOutEmpty;

            if (!_outCell.IsEmpty() && _outCell.Stack.GetAmount() != 0)
            {
                GradingDialogGradeViewDescription gradeDesc = _gradingDialogView.GetGrade(_outCell.Stack.GetDescription().Id);
                _gradeAction = Manager.References.Actions[gradeDesc.GradeActionId];
                canGrade = _gradeAction.Check(Player);
                requiredAmount = (int)Manager.References.Amounts[gradeDesc.PriceAmountId].Amount.Generate(Player);
                int grade = GetGrade(out isMax);
                _container.OutputCellCountLabel.text = string.Format("{0} {1}", LocalizationManager.GetTranslation("ui_christmas_grading_dialog_lvl"), grade);
                if (!isMax)
                {
                    _container.ChanceLabel.text = LocalizationManager.GetTranslation(_gradingDialogView.GetChance(grade));
                    _container.OutputCellCountLabel.text = _container.OutputCellCountLabel.text + "<color=#" + ColorUtility.ToHtmlStringRGB(_container.AvailableColor) + ">(+1)</color>";
                }
                else
                {
                    _container.ChanceLabel.text = LocalizationManager.GetTranslation("ui_grading_dialog_max_lvl");
                }

                isOutEmpty = false;
            }
            else
            {
                _container.ChanceLabel.text = "-";
                _container.OutputCellCountLabel.text = LocalizationManager.GetTranslation("ui_christmas_grading_dialog_lvl") + " -";
                requiredAmount = 0;
                canGrade = false;
                isOutEmpty = true;
            }

            int busterCount = !_busterCell.IsEmpty() ? _busterCell.Stack.GetAmount() : 0;
            bool hideRequired = !_busterCell.IsEmpty() && isOutEmpty;
            _container.BusterCellCountLabel.text = string.Format("{0}/{1}", busterCount, hideRequired || isOutEmpty ? "0" : "1");

            int inCount = !_inCell.IsEmpty() ? _inCell.Stack.GetAmount() : 0;
            if (isOutEmpty)
            {
                _container.InputCellCountLabel.text = string.Format("{0}/{1}", inCount, requiredAmount);
            }
            else
            {
                string colorHex = ColorUtility.ToHtmlStringRGB(canGrade ? _container.AvailableColor : _container.UnavailableColor);
                _container.InputCellCountLabel.text = string.Format("<color=#{0}>{1}</color>/{2}", colorHex, inCount, requiredAmount);
            }

            _container.ConfirmButton.interactable = canGrade;
        }

        // PORTED_RVA: 0x50cc730
        private int GetGrade(out bool max)
        {
            max = false;
            if (_outCell.Stack is IDurabilityInventoryStack durabilityStack)
            {
                int durability = durabilityStack.Durability;
                int maxDurability = durabilityStack.GetMaximumDurability();
                max = durability == maxDurability;
                return durability;
            }

            return 0;
        }

        // PORTED_RVA: 0x50cc8d8
        private void OnConfirmClick()
        {
            if (_outCell.IsEmpty() || !_gradeAction.Check(Player))
            {
                return;
            }

            int prevGrade = GetGrade(out _);
            _gradeAction.Make(Player);
            UpdateView();
            int newGrade = GetGrade(out _);

            string animKey;
            if (prevGrade < newGrade)
            {
                animKey = GradingItemSuccessKey;
                Manager.SoundManager.PlaySound("sounds_gacha2_slot_stop_common");
            }
            else
            {
                animKey = newGrade == prevGrade ? GradingItemLockKey : GradingItemFailKey;
                Manager.SoundManager.PlaySound("sounds_new_year_fail_improve");
            }

            _container.CellAnimation.PlayFromStart(animKey);
            if (_resetCoroutine != null)
            {
                StopCoroutine(_resetCoroutine);
            }

            _resetCoroutine = StartCoroutine(ResetAnimation());
        }

        // PORTED_RVA: 0x50ccbf8
        private IEnumerator ResetAnimation()
        {
            yield return new WaitForSeconds(1f);
            _container.CellAnimation.Reset();
            _resetCoroutine = null;
        }

        // PORTED_RVA: 0x50ccc6c
        private void OnShopClick()
        {
            Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop").OpenShopPackDialog(_gradingDialogView.ShopDialogId);
        }

        // PORTED_RVA: 0x50ccd3c
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50cd168
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50cd170
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50ccde8
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_inventory != null)
            {
                _inventory.InventoryChanged -= OnInventoryChanged;
            }

            _inventoryViewModel.TargetObject.Item = null;
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }

            _buttonsHandler = null;
            if (_container != null)
            {
                _container.ShopButton.onClick.RemoveListener(OnShopClick);
                _container.ConfirmButton.onClick.RemoveListener(OnConfirmClick);
                _container.InputCell.Dispose();
                _inventoryViewModel.RemoveSlot(_inCell);
                _container.OutputCell.Dispose();
                _inventoryViewModel.RemoveSlot(_outCell);
                _container.BusterCell.Dispose();
                _inventoryViewModel.RemoveSlot(_busterCell);
                _container = null;
            }

            if (_resetCoroutine != null)
            {
                StopCoroutine(_resetCoroutine);
                _resetCoroutine = null;
            }
        }

        // PORTED_RVA: 0x50cd178
        protected override void OnDispose()
        {
            StopAllCoroutines();
            InnerDispose();
        }

        // PORTED_RVA: 0x50cd194
        public GradingDialog()
        {
        }
    }
}
