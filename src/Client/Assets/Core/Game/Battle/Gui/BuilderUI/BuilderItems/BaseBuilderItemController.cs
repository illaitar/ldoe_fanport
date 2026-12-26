// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.BaseBuilderItemController
using System;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public abstract class BaseBuilderItemController : SinglePoolItemController
    {
        private Selection<BaseBuilderItemController> _selectedBuilderItem;

        // PORTED_RVA: 0x4cb6cc8
        // PORTED_RVA: 0x4cb6d64
        public event Action RectSizeChanged = delegate { };

        // PORTED_RVA: 0x4cb6e00
        public string BuildingId =>
            ItemDataProvider.BuildingDescription?.Id
            ?? ItemDataProvider.InventoryStack?.Id
            ?? ItemDataProvider.SubsectionDataProvider?.Description.Id;

        // PORTED_RVA: 0x4cb6e18
        // PORTED_RVA: 0x4cb6e20
        public BuilderItemDataProvider ItemDataProvider { get; private set; }

        // PORTED_RVA: 0x4cb6e28
        public void Init(GameManager manager, BuilderItemDataProvider dataProvider)
        {
            ManagerInit(manager);
            ItemDataProvider = dataProvider;
            _selectedBuilderItem = dataProvider.SelectedBuilderItem;
            OnInit(manager, dataProvider);
            OnAttach();
            State = true;
        }

        // PORTED_RVA: 0x4cb5b80
        protected virtual void OnAttach()
        {
            _selectedBuilderItem.Selected += OnSelectedBuilderItemChanged;
        }

        // PORTED_RVA: 0x4cb5ea8
        protected virtual void OnDetach()
        {
            _selectedBuilderItem.Selected -= OnSelectedBuilderItemChanged;
        }

        // PORTED_RVA: 0x4cb6eb0
        private void OnSelectedBuilderItemChanged(Selection<BaseBuilderItemController> self, BaseBuilderItemController oldItem, BaseBuilderItemController newItem)
        {
            OnBuilderItemSelected(newItem);
        }

        // PORTED_RVA: 0x4cb6ec4
        public void Select()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_selectedBuilderItem.Item != this && !ItemDataProvider.BuilderController.HasMovedStructure)
            {
                _selectedBuilderItem.Item = this;
            }
        }

        // PORTED_RVA: 0x4cabb10
        public bool TryGetBuildingDescription(out IBuildingDescription buildingDescription)
        {
            buildingDescription = ItemDataProvider.BuildingDescription;
            return buildingDescription != null;
        }

        // PORTED_RVA: 0x4cb6fc0
        protected void CallRectSizeChanged()
        {
            RectSizeChanged.Invoke();
        }

        protected abstract void OnInit(GameManager manager, BuilderItemDataProvider dataProvider);

        protected abstract void OnBuilderItemSelected(BaseBuilderItemController builderItem);

        protected abstract void OnDispose();

        // PORTED_RVA: 0x4cb6fe0
        public override void Dispose()
        {
            OnDetach();
            OnDispose();
            base.Dispose();
            State = false;
        }

        // PORTED_RVA: 0x4cb679c
        protected BaseBuilderItemController()
        {
        }
    }
}
