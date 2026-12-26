// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.HomeBuildBehaviour
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class HomeBuildBehaviour : IBuildBehaviour
    {
        // PORTED_RVA: 0x5f33bac
        public void StartBuildingProcess(BattleController battleController, BaseBuilderItemController builderItem, ICategorySubsectionDescription subsectionDescription)
        {
            NewBuildPanelItemController item = (NewBuildPanelItemController)builderItem;
            if (!item.TryGetBuildingDescription(out IBuildingDescription buildingDescription))
            {
                return;
            }
            battleController.BuilderController.CancelMoving();
            battleController.BuilderController.DeselectStructure(true);
            battleController.BuilderController.DestroyDraft();
            if (!BuilderItemUtils.CheckPlayerHasBuilderItem(battleController.Manager, buildingDescription)
                && !BuilderItemUtils.CheckPlayerHasResourcesToBuild(battleController.Manager, buildingDescription))
            {
                return;
            }
            if (!battleController.Manager.References.GradesViews.TryGetValue(buildingDescription.Id, out StructureView structureView))
            {
                battleController.Manager.References.FurnitureViews.TryGetValue(buildingDescription.Id, out structureView);
            }
            battleController.BuilderController.StartBuilding(structureView, true);
        }

        // PORTED_RVA: 0x5f33e04
        public HomeBuildBehaviour()
        {
        }
    }
}
