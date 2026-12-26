// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.BuildPanelItemController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public class BuildPanelItemController : BaseBuilderItemController
    {
        public BuildPanelItemContainer Container;
        private GameManager _manager;
        private IBuildingDescription _buildingDescription;
        private List<IInventories> _inventories;
        private InventoryStacksPrice _inventoryStacksPrice;
        private string _stackId;
        private int _amount;

        // PORTED_RVA: 0x4cb70a4
        // PORTED_RVA: 0x4cb70ac
        public StructureView GradeView { get; private set; }

        // PORTED_RVA: 0x4cb70b4
        protected override void OnInit(GameManager manager, BuilderItemDataProvider dataProvider)
        {
            _manager = manager;
            _buildingDescription = dataProvider.BuildingDescription;
            GradeView = manager.References.GradesViews[_buildingDescription.Id];
            _inventoryStacksPrice = (InventoryStacksPrice)_buildingDescription.BuildPrice;
            _inventories = _inventoryStacksPrice.GetInventories(manager.Player).Select(inventoryContext => inventoryContext.Inventories).ToList();
            InitView(manager);
            OnBuilderItemSelected(dataProvider.SelectedBuilderItem.Item);
        }

        // PORTED_RVA: 0x4cb7420
        private void InitView(GameManager manager)
        {
            Container.RootGo.SetSafeActive(true);
            Container.Icon.sprite = manager.LoadManager.GetSprite(GradeView.Sprite);
            foreach (KeyValuePair<string, IntPrivate> stack in _inventoryStacksPrice.Stacks)
            {
                _stackId = stack.Key;
                _amount = stack.Value.GetValue();
                InventoryStackView stackView = _manager.References.InventoryStackViews[_stackId];
                Container.ResourceIcon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
                Container.ResourceAmount.text = _amount.ToString();
                UpdateView();
                break;
            }
        }

        // PORTED_RVA: 0x4cb7a14
        protected override void OnAttach()
        {
            base.OnAttach();
            foreach (IInventories inventory in _inventories)
            {
                inventory.InventoryChanged += OnInventoriesChanged;
            }
            Container.Button.onClick.AddListener(Select);
        }

        // PORTED_RVA: 0x4cb7c98
        protected override void OnDetach()
        {
            base.OnDetach();
            foreach (IInventories inventory in _inventories)
            {
                inventory.InventoryChanged -= OnInventoriesChanged;
            }
            Container.Button.onClick.RemoveListener(Select);
        }

        // PORTED_RVA: 0x4cb7f1c
        private void OnInventoriesChanged(IInventories inventories)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4cb786c
        private void UpdateView()
        {
            if (_stackId == null || !Container.RootGo.activeInHierarchy)
            {
                return;
            }

            Container.ResourceAmount.color = _buildingDescription.BuildPrice.Check(_manager.Player, null, 1) ? Color.white : Color.red;
        }

        // PORTED_RVA: 0x4cb7f20
        protected override void OnBuilderItemSelected(BaseBuilderItemController builderItem)
        {
            Color color = Container.Background.color;
            Container.Background.color = new Color(color.r, color.g, color.b, builderItem == this ? 255 : 0);
        }

        // PORTED_RVA: 0x4cb8004
        protected override void OnDispose()
        {
            Container.RootGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4cb8024
        public BuildPanelItemController()
        {
        }
    }
}
