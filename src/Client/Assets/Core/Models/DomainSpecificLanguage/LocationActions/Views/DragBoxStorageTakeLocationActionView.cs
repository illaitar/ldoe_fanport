// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DragBoxStorageTakeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DragBoxStorageTakeLocationActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x46017a0
        public DragBoxStorageTakeLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            ContainerFurnitureBuilding building = (ContainerFurnitureBuilding)Action.Target;
            IDragBoxOpenStructureController controller = (IDragBoxOpenStructureController)BattleController.BuilderController.GetBuildingController(building);
            controller.TakeTheBox(BattleController.Characters[Action.Character], building.SelectedCell);
        }

        // PORTED_RVA: 0x4601a1c
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
