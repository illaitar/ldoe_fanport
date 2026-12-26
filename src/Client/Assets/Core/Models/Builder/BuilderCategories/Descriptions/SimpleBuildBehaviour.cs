// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.SimpleBuildBehaviour
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Models.Builder.Building;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class SimpleBuildBehaviour : IBuildBehaviour
    {
        // PORTED_RVA: 0x5f33ee4
        public void StartBuildingProcess(BattleController battleController, BaseBuilderItemController builderItem, ICategorySubsectionDescription subsectionDescription)
        {
            BuildPanelItemController item = (BuildPanelItemController)builderItem;
            if (!item.TryGetBuildingDescription(out IBuildingDescription buildingDescription))
            {
                return;
            }
            if (!buildingDescription.BuildPrice.Check(battleController.Manager.Player, null))
            {
                return;
            }
            battleController.BuilderController.DeselectStructure(true);
            battleController.BuilderController.DestroyDraft();
            battleController.BuilderController.StartBuilding(item.GradeView, true);
        }

        // PORTED_RVA: 0x5f340d8
        public SimpleBuildBehaviour()
        {
        }
    }
}
