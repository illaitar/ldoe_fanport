// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.BuildCategoryController
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.Grade;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public sealed class BuildCategoryController : BaseBuilderCategoryController
    {
        // PORTED_RVA: 0x4cafd74
        public BuildCategoryController(GameManager manager, BattleController battleController, IBuilderCategoryDescription description, string subsectionsType)
            : base(manager, battleController, description, subsectionsType)
        {
        }

        // PORTED_RVA: 0x4cafd78
        protected override BuilderItemsSortedCollection PrepareCategoryBuilderItemsData()
        {
            BuilderItemsSortedCollection result = new BuilderItemsSortedCollection();
            var buildings = _manager.References.BuilderFoundaments.Values.Union(_manager.References.BuilderWalls.Values);
            foreach (IGradableBuildingDescription building in buildings)
            {
                IGradeDescription firstGrade = building.Grades.First();
                StructureView view = _manager.References.GradesViews[firstGrade.Id];
                if (CategoryDescription.ContainsBuilding(firstGrade.Id) && view.BuilderRequirement.Check(_manager.Player))
                {
                    result.Add(CreateBuilderItemDataProvider().WithBuildingDescription(firstGrade));
                }
            }
            return result;
        }
    }
}
