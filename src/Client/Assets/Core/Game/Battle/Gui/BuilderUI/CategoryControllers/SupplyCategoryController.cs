// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.SupplyCategoryController
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Grade;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public class SupplyCategoryController : BaseBuilderCategoryController
    {
        // PORTED_RVA: 0x4cb4554
        public SupplyCategoryController(GameManager manager, BattleController battleController, IBuilderCategoryDescription categoryDescription, string subsectionsType)
            : base(manager, battleController, categoryDescription, subsectionsType)
        {
        }

        // PORTED_RVA: 0x4cb4558
        protected override BuilderItemsSortedCollection PrepareCategoryBuilderItemsData()
        {
            BuilderItemsSortedCollection result = new BuilderItemsSortedCollection();
            var buildings = _manager.References.BuilderFoundaments.Values.Union(_manager.References.BuilderWalls.Values);
            foreach (IGradableBuildingDescription building in buildings)
            {
                foreach (IGradeDescription grade in building.Grades)
                {
                    if (CategoryDescription.ContainsBuilding(grade.Id))
                    {
                        result.Add(CreateBuilderItemDataProvider().WithBuildingDescription(grade));
                    }
                }
            }

            foreach (ISupplyGradableBuildingDescription supplyBuilding in _manager.References.BuilderSupply.Values)
            {
                foreach (IGradeDescription grade in supplyBuilding.Grades)
                {
                    result.Add(CreateBuilderItemDataProvider().WithBuildingDescription(grade));
                }
            }

            foreach (IFurnitureBuildingDescription furniture in _manager.References.BuilderFurnitures.Values)
            {
                if (_manager.References.FurnitureViews.ContainsKey(furniture.Id) && CategoryDescription.ContainsBuilding(furniture.Id))
                {
                    result.Add(CreateBuilderItemDataProvider().WithBuildingDescription(furniture));
                }
            }

            return result;
        }
    }
}
