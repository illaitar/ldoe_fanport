// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishProcessController
using System;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.Cooking.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishProcessController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly KitchenWorkbench _kitchenWorkbench;
        private readonly CookingDishContainer _container;
        private readonly KitchenWorkbenchViewDescription _dialogView;
        private Selection<KitchenWorkbenchRecipeDescription> _recipeSelection;

        // PORTED_RVA: 0x50fb5c8
        public CookingDishProcessController(
            GameManager manager,
            KitchenWorkbench kitchenWorkbench,
            Selection<KitchenWorkbenchRecipeDescription> recipeSelection,
            CookingDishContainer container)
        {
            _manager = manager;
            _kitchenWorkbench = kitchenWorkbench;
            _recipeSelection = recipeSelection;
            _container = container;
            _dialogView = new KitchenWorkbenchViewDescription(_manager.References.ContentViews["kitchen_workbench_dialog"].ParamsNode);
        }

        // PORTED_RVA: 0x5100b54
        protected override void OnActivate()
        {
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x51011fc
        private void Attach()
        {
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _kitchenWorkbench.Changed += OnWorkbenchChanged;
            _recipeSelection.Selected += OnRecipeSelected;
        }

        // PORTED_RVA: 0x510137c
        private void Detach()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _kitchenWorkbench.Changed -= OnWorkbenchChanged;
            _recipeSelection.Selected -= OnRecipeSelected;
        }

        // PORTED_RVA: 0x51014fc
        private void OnRecipeSelected(Selection<KitchenWorkbenchRecipeDescription> self, KitchenWorkbenchRecipeDescription olditem, KitchenWorkbenchRecipeDescription newitem)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5101520
        private void OnSecondsRateTick()
        {
            if (!IsCooking())
            {
                return;
            }

            UpdateSaucepanTimer();
        }

        // PORTED_RVA: 0x510158c
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5101500
        private void UpdateView()
        {
            UpdateSaucepanTimer();
            UpdateSaucepanState();
            UpdateResult();
        }

        // PORTED_RVA: 0x5100d00
        private void UpdateSaucepanState()
        {
            if (_recipeSelection.Item == null)
            {
                _container.Saucepan.UpdateSaucepanState(false, false);
                return;
            }

            _container.Saucepan.UpdateSaucepanState(IsCooking(), CanConsume());
        }

        // PORTED_RVA: 0x5101544
        private bool IsCooking()
        {
            return _kitchenWorkbench.Working;
        }

        // PORTED_RVA: 0x5101644
        private bool CanConsume()
        {
            return !IsCooking() && !_kitchenWorkbench.OutputInventories.IsEmpty();
        }

        // PORTED_RVA: 0x5100d94
        private void UpdateResult()
        {
            IInventoryCell cell = _kitchenWorkbench.OutputInventories.InventoryParts[0].Cells[0];
            if (cell.IsEmpty())
            {
                _container.ResultCellGo.SetSafeActive(false);
                return;
            }

            _container.ResultCellGo.SetSafeActive(_recipeSelection.Item != null);
            InventoryStackView stackView = _manager.References.InventoryStackViews[cell.Stack.Id];
            string term = stackView.Id == _kitchenWorkbench.Description.FailRewardStack
                ? _dialogView.FailTerm
                : _dialogView.SuccessTerm;
            _container.ResultImage.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            _container.ResultText.text = LocalizationManager.GetTermTranslation(term);
        }

        // PORTED_RVA: 0x5100b7c
        private void UpdateSaucepanTimer()
        {
            double remaining = Math.Max(0.0, _kitchenWorkbench.CookingEndTs - _manager.TsNow.Now);
            _container.SaucepanTimer.text = TextHelper.ParsTimeDigits(remaining);
            _container.SaucepanTimerImage.fillAmount = Mathf.Clamp01(1f - (float)(remaining / _kitchenWorkbench.CookingTime));
        }

        // PORTED_RVA: 0x510171c
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
