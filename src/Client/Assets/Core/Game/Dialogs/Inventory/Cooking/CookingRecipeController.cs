// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingRecipeController
using System;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingRecipeController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private CookingRecipeContainer _container;
        private GameManager _manager;
        private Selection<CookingRecipeController> _selection;
        private KitchenWorkbench _kitchenWorkbench;

        // PORTED_RVA: 0x5101758
        // PORTED_RVA: 0x5101760
        public string RecipeId { get; private set; }

        // PORTED_RVA: 0x5101768
        public void Init(
            GameManager manager,
            Selection<CookingRecipeController> selection,
            KitchenWorkbench kitchenWorkbench,
            string recipeId)
        {
            _manager = manager;
            _selection = selection;
            _kitchenWorkbench = kitchenWorkbench;
            RecipeId = recipeId;

            InventoryStackView stackView = _manager.References.InventoryStackViews[recipeId];
            _container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            _container.Icon.SetNativeSize();
            _container.Root.SetSafeActive(true);
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x51018e0
        private void Attach()
        {
            _kitchenWorkbench.Changed += KitchenWorkbenchOnChanged;
        }

        // PORTED_RVA: 0x5101984
        private void Detach()
        {
            _kitchenWorkbench.Changed -= KitchenWorkbenchOnChanged;
        }

        // PORTED_RVA: 0x5101a28
        private void KitchenWorkbenchOnChanged(IWorkbench workbench)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5101a40
        public void SetSelected(bool value)
        {
            _container.SelectionStateGroup.State = value ? 1 : 0;
        }

        // PORTED_RVA: 0x5101a6c
        public void OnPointerClick(PointerEventData eventData)
        {
            _selection.Item = this;
        }

        // PORTED_RVA: 0x5101ac0
        private void UpdateCookingState()
        {
            _container.CookingStateGroup.State = IsCooking() ? 0 : 1;
        }

        // PORTED_RVA: 0x51018c8
        private void UpdateView()
        {
            UpdateCookingState();
            UpdateTime();
        }

        // PORTED_RVA: 0x5101b40
        private void UpdateTime()
        {
            if (!IsCooking())
            {
                return;
            }

            double remaining = CookingTime();
            _container.CookingTimeLabel.text = TextHelper.ParsTimeDigits(remaining);
            _container.TimerImage.fillAmount = Mathf.Clamp01(1f - (float)(remaining / _kitchenWorkbench.CookingTime));
        }

        // PORTED_RVA: 0x5101c2c
        private double CookingTime()
        {
            return Math.Max(0.0, _kitchenWorkbench.CookingEndTs - _manager.TsNow.Now);
        }

        // PORTED_RVA: 0x5101af8
        private bool IsCooking()
        {
            return _kitchenWorkbench.Working;
        }

        // PORTED_RVA: 0x5101d28
        public override void Dispose()
        {
            Detach();
            _container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5101d54
        public CookingRecipeController()
        {
        }
    }
}
