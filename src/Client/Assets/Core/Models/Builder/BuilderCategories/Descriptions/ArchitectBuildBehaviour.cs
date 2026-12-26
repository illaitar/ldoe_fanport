// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.ArchitectBuildBehaviour
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class ArchitectBuildBehaviour : IBuildBehaviour
    {
        // PORTED_RVA: 0x5f33ae4
        public void StartBuildingProcess(BattleController battleController, BaseBuilderItemController builderItem, ICategorySubsectionDescription subsectionDescription)
        {
            ArchitectPanelItemController item = (ArchitectPanelItemController)builderItem;
            battleController.BuilderController.DeselectStructure(true);
            battleController.BuilderController.DestroyDraft();
            battleController.BuilderController.StartBuilding(item.FurnitureView, true);
        }

        // PORTED_RVA: 0x5f33ba4
        public ArchitectBuildBehaviour()
        {
        }
    }
}
