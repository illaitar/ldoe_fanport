// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DragBoxAcidBathTakeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DragBoxAcidBathTakeLocationActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x460134c
        public DragBoxAcidBathTakeLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            DragBoxOpenWorkbenchBuilding building = (DragBoxOpenWorkbenchBuilding)Action.Target;
            IDragBoxOpenStructureController controller = (IDragBoxOpenStructureController)BattleController.BuilderController.GetBuildingController(building, building.X, building.Y);
            controller.TakeTheBox(BattleController.Characters[Action.Character], building.Workbench.InputInventories.InventoryParts[0].Cells[0]);
        }

        // PORTED_RVA: 0x460179c
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
