// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.InventoryPanelItemController
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public class InventoryPanelItemController : BaseBuilderItemController
    {
        public InventoryPanelItemContainer Container;
        private GameManager _manager;
        private IInventoryStack _stack;

        // PORTED_RVA: 0x4cb9cc0
        // PORTED_RVA: 0x4cb9cc8
        public StructureView FurnitureView { get; private set; }

        // PORTED_RVA: 0x4cb9cd0
        protected override void OnInit(GameManager manager, BuilderItemDataProvider dataProvider)
        {
            _manager = manager;
            _stack = dataProvider.InventoryStack;
            FurnitureView = manager.References.FurnitureViews[_stack.Id];
            InitView();
            OnBuilderItemSelected(dataProvider.SelectedBuilderItem.Item);
        }

        // PORTED_RVA: 0x4cb9e2c
        private void InitView()
        {
            Container.RootGo.SetSafeActive(true);
            UpdateView();
        }

        // PORTED_RVA: 0x4cb9e5c
        private void UpdateView()
        {
            InventoryStackView stackView = _manager.References.InventoryStackViews[_stack.Id];
            int amount = _stack.GetAmount();
            Container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            UpdateStackAmountView(amount);
        }

        // PORTED_RVA: 0x4cba010
        private void UpdateStackAmountView(int stackAmount)
        {
            Container.Count.text = stackAmount < 2 ? string.Empty : stackAmount.ToString();
        }

        // PORTED_RVA: 0x4cba078
        protected override void OnAttach()
        {
            base.OnAttach();
            _stack.AmountChanged += OnStackAmountChanged;
            Container.Button.onClick.AddListener(Select);
        }

        // PORTED_RVA: 0x4cba1e0
        protected override void OnDetach()
        {
            base.OnDetach();
            _stack.AmountChanged -= OnStackAmountChanged;
            Container.Button.onClick.RemoveListener(Select);
        }

        // PORTED_RVA: 0x4cba348
        private void OnStackAmountChanged(IInventoryStack inventoryStack, int oldAmount, int newAmount)
        {
            UpdateStackAmountView(newAmount);
        }

        // PORTED_RVA: 0x4cba350
        protected override void OnBuilderItemSelected(BaseBuilderItemController builderItem)
        {
            Color color = Container.Background.color;
            Container.Background.color = new Color(color.r, color.g, color.b, builderItem == this ? 255 : 0);
        }

        // PORTED_RVA: 0x4cba434
        protected override void OnDispose()
        {
            Container.RootGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4cba454
        public InventoryPanelItemController()
        {
        }
    }
}
