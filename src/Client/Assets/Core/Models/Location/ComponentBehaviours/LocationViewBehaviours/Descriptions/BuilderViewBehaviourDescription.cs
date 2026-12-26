// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.BuilderViewBehaviourDescription
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions
{
    public class BuilderViewBehaviourDescription : LocationBehaviourViewDescriptionBase
    {
        // PORTED_RVA: 0x5d1fec0
        public string BuilderCategoriesComponentId { get; }

        // PORTED_RVA: 0x5d1fec8
        public string BuilderModeComponentId { get; }

        // PORTED_RVA: 0x5d1fed0
        public BuilderViewBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BuilderCategoriesComponentId = descrNode.GetString("vcid_builder_categories", string.Empty);
            BuilderModeComponentId = descrNode.GetString("vcid_builder_mode", string.Empty);
        }

        // PORTED_RVA: 0x5d1ffa8
        public void InitCategories(BattleController battleController, BuilderCategoriesLocationViewComponent viewComponent)
        {
            var buttonEither = battleController.BattleUiController.Container.MainUiController.TryGetUiItem<BuilderButtonContoller>("builder_button_controller");
            if (buttonEither.IsRight)
            {
                buttonEither.AsRight.SetActive(true);
            }
            foreach (IBuilderCategoryDescription category in viewComponent.Categories)
            {
                AddCategoryController(battleController.BattleUiController.Container, category);
            }
        }

        // PORTED_RVA: 0x5d20398
        public void AddCategoryController(BattleUiContainer battleUiContainer, IBuilderCategoryDescription category)
        {
            battleUiContainer.BuilderUiController.AddCategory(category);
        }

        // PORTED_RVA: 0x5d203bc
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return BuilderCategoriesComponentId;
            yield return BuilderModeComponentId;
        }

        // PORTED_RVA: 0x5d20470
        public void UpdateBuildingFilterList(BattleController battleController, BuilderCategoriesLocationViewComponent viewComponent)
        {
            List<string> buildings = new List<string>();
            foreach (IBuilderCategoryDescription category in viewComponent.Categories)
            {
                if (category is SimpleBuilderCategoryDescription simpleCategory)
                {
                    buildings.AddRange(simpleCategory.Buildings);
                }
            }
            battleController.BuilderController.SetBuilderCategoriesBuildings(buildings);
        }
    }
}
