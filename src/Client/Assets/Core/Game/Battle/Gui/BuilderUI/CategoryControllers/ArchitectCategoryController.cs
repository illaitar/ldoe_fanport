// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.ArchitectCategoryController
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public sealed class ArchitectCategoryController : BaseBuilderCategoryController
    {
        // PORTED_RVA: 0x4cadf5c
        public ArchitectCategoryController(GameManager manager, BattleController battleController, IBuilderCategoryDescription description, string subsectionsType)
            : base(manager, battleController, description, subsectionsType)
        {
        }

        // PORTED_RVA: 0x4cae104
        protected override BuilderItemsSortedCollection PrepareCategoryBuilderItemsData()
        {
            var furnitures = _manager.References.BuilderFurnitures.Values;
            BuilderItemsSortedCollection result = new BuilderItemsSortedCollection(furnitures.Count);
            foreach (IFurnitureBuildingDescription furniture in furnitures)
            {
                if (_manager.References.FurnitureViews.ContainsKey(furniture.Id))
                {
                    StructureView view = _manager.References.FurnitureViews[furniture.Id];
                    if (CategoryDescription.ContainsBuilding(furniture.Id) && view != null && view.BuilderRequirement.Check(_manager.Player))
                    {
                        result.Add(CreateBuilderItemDataProvider().WithBuildingDescription(furniture));
                    }
                }
            }
            return result;
        }
    }
}
