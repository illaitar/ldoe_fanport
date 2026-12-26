// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.BaseCategorySubsectionController
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Builder.Building.Views;
using Common.ReactCore;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public abstract class BaseCategorySubsectionController : BaseCoreController, ICategorySubsectionController, IController
    {
        protected readonly GameManager _manager;
        protected readonly BattleController _battleController;
        private readonly BuilderItemsSortedCollection _categoryBuilderItemsData;

        // PORTED_RVA: 0x4cb22bc
        public ICategorySubsectionDescription Description { get; }

        // PORTED_RVA: 0x4cb22c4
        // PORTED_RVA: 0x4cb22cc
        public BuilderItemsSortedCollection BuilderItemsData { get; private set; }

        // PORTED_RVA: 0x4cb22d4
        protected Selection<BaseBuilderItemController> SelectedBuilderItem => _categoryBuilderItemsData.FirstOrDefault()?.SelectedBuilderItem;

        // PORTED_RVA: 0x4cb2328
        protected BaseCategorySubsectionController(GameManager manager, BattleController battleController, ICategorySubsectionDescription categoryDescription, BuilderItemsSortedCollection categoryBuilderItemsData)
        {
            _manager = manager;
            _battleController = battleController;
            Description = categoryDescription;
            _categoryBuilderItemsData = categoryBuilderItemsData;
        }

        // PORTED_RVA: 0x4cb239c
        protected override void OnActivate()
        {
            BuilderItemsData = PrepareBuilderItemsData();
        }

        // PORTED_RVA: 0x4cb23bc
        private BuilderItemsSortedCollection PrepareBuilderItemsData()
        {
            return _categoryBuilderItemsData.Clone(dataProvider =>
            {
                var building = dataProvider.BuildingDescription;
                if (!_manager.References.GradesViews.TryGetValue(building.Id, out StructureView view))
                {
                    _manager.References.FurnitureViews.TryGetValue(building.Id, out view);
                }
                return Description.CheckItemAdd(view);
            });
        }

        // PORTED_RVA: 0x4cb244c
        protected override void OnDeactivate()
        {
        }
    }
}
