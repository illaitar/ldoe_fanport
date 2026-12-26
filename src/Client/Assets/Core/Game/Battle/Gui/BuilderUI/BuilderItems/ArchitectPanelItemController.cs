// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.ArchitectPanelItemController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.InventoryModels;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public class ArchitectPanelItemController : BaseBuilderItemController, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        private enum SelectedState
        {
            Selected = 0,
            Unselected = 1,
        }

        public ArchitectPanelItemContainer Container;
        private GameManager _manager;
        private IBuildingDescription _buildingDescription;
        private InventoryStacksPrice _inventoryStacksPrice;
        private List<IInventories> _inventories = new List<IInventories>();

        // PORTED_RVA: 0x4cb5464
        // PORTED_RVA: 0x4cb546c
        public StructureView FurnitureView { get; private set; }

        // PORTED_RVA: 0x4cb5474
        private FurnitureBuildingDescription FurnitureDescription => (FurnitureBuildingDescription)_buildingDescription;

        // PORTED_RVA: 0x4cb54ec
        protected override void OnInit(GameManager manager, BuilderItemDataProvider dataProvider)
        {
            _manager = manager;
            _buildingDescription = dataProvider.BuildingDescription;
            FurnitureView = manager.References.FurnitureViews[_buildingDescription.Id];
            _inventoryStacksPrice = (InventoryStacksPrice)_buildingDescription.BuildPrice;
            _inventories = _inventoryStacksPrice.GetInventories(manager.Player).Select(inventoryContext => inventoryContext.Inventories).ToList();
            InitView();
            OnBuilderItemSelected(dataProvider.SelectedBuilderItem.Item);
        }

        // PORTED_RVA: 0x4cb5854
        private void InitView()
        {
            Container.RootGo.SetSafeActive(true);
            Container.Icon.sprite = _manager.LoadManager.GetSprite(FurnitureView.Sprite);
            Container.Name.Term = FurnitureView.Name;
            Container.FillStackPrices(_manager, _inventoryStacksPrice, _inventories);
        }

        // PORTED_RVA: 0x4cb58fc
        protected override void OnAttach()
        {
            base.OnAttach();
            foreach (IInventories inventory in _inventories)
            {
                inventory.InventoryChanged += OnInventoriesChanged;
            }
            Container.Button.onClick.AddListener(Select);
        }

        // PORTED_RVA: 0x4cb5c24
        protected override void OnDetach()
        {
            base.OnDetach();
            foreach (IInventories inventory in _inventories)
            {
                inventory.InventoryChanged -= OnInventoriesChanged;
            }
            Container.Button.onClick.RemoveListener(Select);
        }

        // PORTED_RVA: 0x4cb5f4c
        private void OnInventoriesChanged(IInventories inventories)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4cb5f50
        private void UpdateView()
        {
            if (!Container.RootGo.activeInHierarchy)
            {
                return;
            }

            int index = 0;
            foreach (KeyValuePair<string, IntPrivate> stack in _inventoryStacksPrice.Stacks)
            {
                int required = stack.Value.GetValue();
                int total = _inventories.Sum(inventory => inventory.GetStackAmount(stack.Key));
                Container.Prices[index].ResourceAmount.text = total.ToString();
                Container.Prices[index].ResourceAmountState.State = total < required ? 1 : 0;
                index++;
            }
        }

        // PORTED_RVA: 0x4cb64c0
        protected override void OnBuilderItemSelected(BaseBuilderItemController builderItem)
        {
            Container.SelectItemState.State = builderItem == this ? (int)SelectedState.Selected : (int)SelectedState.Unselected;
        }

        // PORTED_RVA: 0x4cb654c
        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            Vector3 position = CachedTransform.position;
            Rect rect = ((RectTransform)CachedTransform).rect;
            _manager.ModelView.TooltipModelView.ShowTooltip(FurnitureDescription.Name, FurnitureDescription.Description, position, Vector3.up * (rect.height * 0.8f));
        }

        // PORTED_RVA: 0x4cb66cc
        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4cb66f8
        protected override void OnDispose()
        {
            Container.RootGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4cb6718
        public ArchitectPanelItemController()
        {
        }
    }
}
