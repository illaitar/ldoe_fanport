// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.ChildPetStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class ChildPetStackController : global::Assets.Core.Game.Dialogs.Inventory.StackControllers.StackControllerBase<global::Assets.Core.Models.InventoryModels.InventoryStack.ChildPetInventoryStack>
    {
        private global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _growthPointSpeedAmount;
        private global::UnityEngine.Sprite _growSprite;
        private readonly global::UnityEngine.Color _growColor;

        // PORTED_RVA: 0x50997f4
        public ChildPetStackController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer container, global::Assets.Core.Models.InventoryModels.InventoryStack.ChildPetInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
            _growColor = new global::UnityEngine.Color(0.318f, 0.566f, 0.33f, 1f);
        }

        // PORTED_RVA: 0x5099878
        public override void Activate()
        {
            base.Activate();
            var contentView = Manager.References.ContentViews[Stack.Type];
            var speedAmountId = global::Extensions.RawNodeExtension.GetString(contentView.ParamsNode, "growth_points_speed_amount_id", "");
            _growthPointSpeedAmount = Manager.References.Amounts[speedAmountId].Amount;
            Container.Grown.sprite = _growSprite;
            Container.Grown.color = _growColor;
            UpdateView();
            Stack.Changed += OnStackChanged;
            Stack.OnColorChanged += OnColorChanged;
            InventoryViewModel.CurrentDragEnd.Selected += OnCurrentDragEndChanged;
        }

        // PORTED_RVA: 0x5099dc4
        protected override void UpdateStack()
        {
            if (!IsEnabled)
            {
                return;
            }
            base.UpdateStack();
            UpdateView();
        }

        // PORTED_RVA: 0x5099e34
        protected override void LoadIcon()
        {
            Icon = Manager.LoadManager.GetSprite(Manager.References.PetColorsView[Stack.Color].PuppyIconId);
            _growSprite = Manager.LoadManager.GetSprite("Pets/ArrowUp");
        }

        // PORTED_RVA: 0x5099f2c
        private void OnColorChanged(global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack stack, string oldColor, string newColor)
        {
            if (oldColor == newColor)
            {
                return;
            }
            Icon = Manager.LoadManager.GetSprite(Manager.References.PetColorsView[newColor].PuppyIconId);
            Container.Icon.sprite = Icon;
            Container.Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x509a034
        private void OnStackChanged(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            if (IsEnabled)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x509a084
        private void OnCurrentDragEndChanged(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> _, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell __, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            if (newItem != null && newItem.Stack == Stack)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x5099bf0
        private void UpdateView()
        {
            Container.NameLabel.text = Stack.Name;
            Container.RankLabel.text = global::Utils.TextHelper.ArabicToRoman(Stack.Rank + 1);
            UpdateGrowthTimer();
            Container.Gender.sprite = Manager.LoadManager.GetSprite(InventoryStackView.GenderSprite[Stack.Gender]);
            Container.Gender.SetNativeSize();
            Container.GenderTransform.localPosition = InventoryStackView.GenderOffset;
            Container.Grown.enabled = Stack.CheckGrown();
        }

        // PORTED_RVA: 0x509a150
        private void UpdateGrowthTimer()
        {
            if (Container.GrowthTimerLabel == null)
            {
                return;
            }
            if (Stack.CheckGrown())
            {
                Container.GrowthTimerLabel.SetText(string.Empty);
                return;
            }
            var max = Stack.GrowthPoints.Maximum;
            var cur = Stack.GrowthPoints.GetAmount();
            var speed = _growthPointSpeedAmount.Generate(Manager.Player);
            Container.GrowthTimerLabel.SetText(global::Utils.TextHelper.ParsTimeDigitsDaysInHours((max - cur) / speed));
        }

        // PORTED_RVA: 0x509a34c
        public override void SetEnabled(bool state)
        {
            base.SetEnabled(state);
            if (!state)
            {
                Container.NameLabel.SetText(string.Empty);
                Container.RankLabel.SetText(string.Empty);
                if (Container.GrowthTimerLabel != null)
                {
                    Container.GrowthTimerLabel.SetText(string.Empty);
                }
            }
            Container.Gender.enabled = state;
            Container.Grown.enabled = state && Stack.CheckGrown();
        }

        // PORTED_RVA: 0x509a4c8
        public override void Deactivate()
        {
            SetEnabled(false);
            Stack.Changed -= OnStackChanged;
            Stack.OnColorChanged -= OnColorChanged;
            InventoryViewModel.CurrentDragEnd.Selected -= OnCurrentDragEndChanged;
            base.Deactivate();
        }
    }
}
