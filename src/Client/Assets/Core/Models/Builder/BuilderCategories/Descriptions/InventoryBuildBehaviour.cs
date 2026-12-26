// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.InventoryBuildBehaviour
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class InventoryBuildBehaviour : IBuildBehaviour
    {
        // PORTED_RVA: 0x5f33e0c
        public void StartBuildingProcess(BattleController battleController, BaseBuilderItemController builderItem, ICategorySubsectionDescription subsectionDescription)
        {
            InventoryPanelItemController item = (InventoryPanelItemController)builderItem;
            battleController.BuilderController.CancelMoving();
            battleController.BuilderController.DeselectStructure(true);
            battleController.BuilderController.DestroyDraft();
            battleController.BuilderController.StartBuilding(item.FurnitureView, true);
        }

        // PORTED_RVA: 0x5f33edc
        public InventoryBuildBehaviour()
        {
        }
    }
}
