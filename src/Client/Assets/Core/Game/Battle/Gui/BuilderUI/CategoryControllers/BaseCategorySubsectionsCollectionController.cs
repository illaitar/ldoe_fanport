// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.BaseCategorySubsectionsCollectionController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Builder.Building.Views;
using Common.ReactCore;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public abstract class BaseCategorySubsectionsCollectionController : BaseCoreController, ICategorySubsectionsCollectionController, IController
    {
        private readonly GameManager _manager;
        private readonly BattleController _battleController;
        private readonly IList<ICategorySubsectionDescription> _subsectionDescriptions;
        private readonly Dictionary<ICategorySubsectionDescription, ICategorySubsectionController> _subsectionControllers = new Dictionary<ICategorySubsectionDescription, ICategorySubsectionController>();
        private readonly Dictionary<string, ICategorySubsectionController> _itemsToSubsections = new Dictionary<string, ICategorySubsectionController>();
        private readonly BuilderItemsSortedCollection _categoryBuilderItemsData;
        private readonly Selection<BaseBuilderItemController> _selectedSubsectionBuilderItem;

        // PORTED_RVA: 0x4cb2664
        // PORTED_RVA: 0x4cb266c
        public BuilderItemsSortedCollection SubsectionBuilderItemsData { get; private set; }

        // PORTED_RVA: 0x4cb2674
        public Selection<ICategorySubsectionController> SelectedSubsection { get; }

        // PORTED_RVA: 0x4cb267c
        public bool HasSubsections => _subsectionDescriptions.Count != 0;

        // PORTED_RVA: 0x4cb2728
        protected BaseCategorySubsectionsCollectionController(GameManager manager, BattleController battleController, IList<ICategorySubsectionDescription> subsectionDescriptions, BuilderItemsSortedCollection categoryBuilderItemsData)
        {
            _manager = manager;
            _battleController = battleController;
            _subsectionDescriptions = subsectionDescriptions;
            _categoryBuilderItemsData = categoryBuilderItemsData;
            _selectedSubsectionBuilderItem = new Selection<BaseBuilderItemController>();
            SelectedSubsection = new Selection<ICategorySubsectionController>();
        }

        // PORTED_RVA: 0x4cb28fc
        protected override void OnActivate()
        {
            InitSubsections();
            SubsectionBuilderItemsData = PrepareSubsectionBuilderItemsData();
            SelectedSubsection.Selected += OnSelectedSubsectionControllerChanged;
            _selectedSubsectionBuilderItem.Selected += OnSelectedSubsectionBuilderItemChanged;
        }

        // PORTED_RVA: 0x4cb2a30
        private void InitSubsections()
        {
            foreach (ICategorySubsectionDescription description in _subsectionDescriptions)
            {
                ICategorySubsectionController controller = FactoryManager.Factory.Build<ICategorySubsectionController>(
                    description.Type,
                    _manager,
                    _battleController,
                    description,
                    _categoryBuilderItemsData);
                controller.Activate();
                AddSubsection(description, controller);
            }
        }

        // PORTED_RVA: 0x4cb3198
        private void AddSubsection(ICategorySubsectionDescription description, ICategorySubsectionController subsection)
        {
            _subsectionControllers.Add(description, subsection);
            foreach (BuilderItemDataProvider item in subsection.BuilderItemsData)
            {
                _itemsToSubsections.Add(item.GetBuilderItemId(), subsection);
            }
        }

        // PORTED_RVA: 0x4cb34c4
        private void OnSelectedSubsectionControllerChanged(Selection<ICategorySubsectionController> self, ICategorySubsectionController oldItem, ICategorySubsectionController newItem)
        {
            if (newItem == null && _selectedSubsectionBuilderItem.Item != null)
            {
                _selectedSubsectionBuilderItem.Item = null;
            }
        }

        // PORTED_RVA: 0x4cb357c
        private void OnSelectedSubsectionBuilderItemChanged(Selection<BaseBuilderItemController> self, BaseBuilderItemController oldItem, BaseBuilderItemController newItem)
        {
            if (newItem != null)
            {
                SubsectionPanelItemController subsectionPanelItem = (SubsectionPanelItemController)newItem;
                SelectedSubsection.Item = _subsectionControllers[subsectionPanelItem.SubsectionDescription];
            }
            else if (SelectedSubsection.Item != null)
            {
                SelectedSubsection.Item = null;
            }
        }

        // PORTED_RVA: 0x4cb36cc
        public void TrySelectSubsectionContainedItem(string builderItemId)
        {
            if (_itemsToSubsections.TryGetValue(builderItemId, out ICategorySubsectionController subsection))
            {
                SelectedSubsection.Item = subsection;
            }
        }

        // PORTED_RVA: 0x4cb3764
        public bool CheckItemAppropriate(string itemId)
        {
            if (!_manager.References.GradesViews.TryGetValue(itemId, out StructureView view))
            {
                _manager.References.FurnitureViews.TryGetValue(itemId, out view);
            }

            foreach (ICategorySubsectionDescription description in _subsectionControllers.Keys)
            {
                if (description.CheckItemAdd(view))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4cb2fc0
        private BuilderItemsSortedCollection PrepareSubsectionBuilderItemsData()
        {
            BuilderItemsSortedCollection result = new BuilderItemsSortedCollection(_subsectionControllers.Count);
            foreach (ICategorySubsectionController subsection in _subsectionControllers.Values)
            {
                BuilderItemDataProvider dataProvider = CreateBuilderItemDataProvider(subsection);
                SubstituteSubsectionProviderInBuilderItems(dataProvider);
                result.Add(dataProvider);
            }
            return result;
        }

        // PORTED_RVA: 0x4cb3c20
        private void SubstituteSubsectionProviderInBuilderItems(BuilderItemDataProvider dataProvider)
        {
            foreach (BuilderItemDataProvider item in dataProvider.SubsectionDataProvider.BuilderItemsData)
            {
                item.SubstituteSubsectionDataProvider(dataProvider.SubsectionDataProvider);
            }
        }

        // PORTED_RVA: 0x4cb39b4
        private BuilderItemDataProvider CreateBuilderItemDataProvider(ICategorySubsectionController subsection)
        {
            return new BuilderItemDataProvider(
                _selectedSubsectionBuilderItem,
                _battleController.BuilderController,
                subsection.Description.CachedObjectName,
                new SubsectionDataProvider(subsection.Description, subsection.BuilderItemsData));
        }

        // PORTED_RVA: 0x4cb3e74
        protected override void OnDeactivate()
        {
            SelectedSubsection.Selected -= OnSelectedSubsectionControllerChanged;
            _selectedSubsectionBuilderItem.Selected -= OnSelectedSubsectionBuilderItemChanged;
            _subsectionControllers.Clear();
        }
    }
}
