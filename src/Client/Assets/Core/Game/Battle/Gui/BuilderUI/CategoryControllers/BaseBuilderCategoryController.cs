// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.BaseBuilderCategoryController
using System;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Common.ReactCore;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public abstract class BaseBuilderCategoryController : BaseCoreController, IBuilderCategoryController, IController
    {
        protected readonly GameManager _manager;
        protected readonly BattleController _battleController;
        private readonly string _subsectionsType;
        private ICategorySubsectionsCollectionController _subsectionsCollection;

        // PORTED_RVA: 0x4cae844
        // PORTED_RVA: 0x4cae8e0
        public event Action BuilderItemsDataChanged = delegate { };

        // PORTED_RVA: 0x4cae97c
        public Selection<BaseBuilderItemController> SelectedBuilderItem { get; }

        // PORTED_RVA: 0x4cae984
        public Selection<ICategorySubsectionController> SelectedSubsection => _subsectionsCollection.SelectedSubsection;

        // PORTED_RVA: 0x4caea28
        // PORTED_RVA: 0x4caea30
        public BuilderItemsSortedCollection BuilderItemsData { get; private set; }

        // PORTED_RVA: 0x4caea38
        public IBuilderCategoryDescription CategoryDescription { get; }

        // PORTED_RVA: 0x4cadf60
        protected BaseBuilderCategoryController(GameManager manager, BattleController battleController, IBuilderCategoryDescription categoryDescription, string subsectionsType)
        {
            _manager = manager;
            _battleController = battleController;
            CategoryDescription = categoryDescription;
            SelectedBuilderItem = new Selection<BaseBuilderItemController>();
            _subsectionsType = subsectionsType;
        }

        // PORTED_RVA: 0x4caea40
        protected override void OnActivate()
        {
            BuilderItemsSortedCollection categoryBuilderItemsData = PrepareCategoryBuilderItemsData();
            _subsectionsCollection = FactoryManager.Factory.Build<ICategorySubsectionsCollectionController>(
                _subsectionsType,
                _manager,
                _battleController,
                CategoryDescription.Subsections,
                categoryBuilderItemsData);
            _subsectionsCollection.Activate();
            BuilderItemsData = _subsectionsCollection.HasSubsections
                ? _subsectionsCollection.SubsectionBuilderItemsData
                : categoryBuilderItemsData;
            Attach();
        }

        // PORTED_RVA: 0x4caee18
        private void Attach()
        {
            if (_subsectionsCollection.HasSubsections)
            {
                _subsectionsCollection.SelectedSubsection.Selected += OnSelectedSubsectionChanged;
            }
            SelectedBuilderItem.Selected += OnSelectedBuilderItemChanged;
        }

        // PORTED_RVA: 0x4caf008
        private void Detach()
        {
            SelectedBuilderItem.Selected -= OnSelectedBuilderItemChanged;
            if (_subsectionsCollection.HasSubsections)
            {
                _subsectionsCollection.SelectedSubsection.Selected -= OnSelectedSubsectionChanged;
            }
        }

        // PORTED_RVA: 0x4caf210
        public bool CheckItemAppropriate(string itemId)
        {
            return _subsectionsCollection.CheckItemAppropriate(itemId);
        }

        protected abstract BuilderItemsSortedCollection PrepareCategoryBuilderItemsData();

        // PORTED_RVA: 0x4cae670
        protected BuilderItemDataProvider CreateBuilderItemDataProvider()
        {
            return new BuilderItemDataProvider(
                SelectedBuilderItem,
                _battleController.BuilderController,
                CategoryDescription.BuilderItemCachedObjectName,
                new SubsectionDataProvider(CategoryDescription.DefaultSubsection, new BuilderItemsSortedCollection()));
        }

        // PORTED_RVA: 0x4caf2bc
        public void SetActive(bool state)
        {
            if (!state && SelectedBuilderItem.Item != null)
            {
                SelectedBuilderItem.Item = null;
            }
        }

        // PORTED_RVA: 0x4caf374
        public void TrySelectSubsectionContainedItem(string builderItemId)
        {
            if (_subsectionsCollection.HasSubsections)
            {
                _subsectionsCollection.TrySelectSubsectionContainedItem(builderItemId);
            }
        }

        // PORTED_RVA: 0x4caf4a0
        public void ResetSubsectionSelection()
        {
            if (SelectedSubsection.Item != null)
            {
                SelectedSubsection.Item = null;
            }
            else if (SelectedBuilderItem.Item != null)
            {
                SelectedBuilderItem.Item = null;
            }
        }

        // PORTED_RVA: 0x4caf524
        private void OnSelectedBuilderItemChanged(Selection<BaseBuilderItemController> self, BaseBuilderItemController oldItem, BaseBuilderItemController newItem)
        {
            if (newItem == null)
            {
                _battleController.BuilderController.CancelMoving();
                _battleController.BuilderController.DeselectStructure(true);
                _battleController.BuilderController.DestroyDraft();
            }
            else
            {
                ICategorySubsectionDescription subsectionDescription = SelectedSubsection.Item != null
                    ? SelectedSubsection.Item.Description
                    : newItem.ItemDataProvider.SubsectionDataProvider.Description;
                subsectionDescription.BuildBehaviour.StartBuildingProcess(_battleController, newItem, subsectionDescription);
            }
        }

        // PORTED_RVA: 0x4caf7a4
        private void OnSelectedSubsectionChanged(Selection<ICategorySubsectionController> self, ICategorySubsectionController oldItem, ICategorySubsectionController newItem)
        {
            BuilderItemsData = newItem?.BuilderItemsData ?? _subsectionsCollection.SubsectionBuilderItemsData;
            BuilderItemsDataChanged.Invoke();
        }

        // PORTED_RVA: 0x4caf908
        protected override void OnDeactivate()
        {
            Detach();
            _subsectionsCollection.Deactivate();
        }
    }
}
