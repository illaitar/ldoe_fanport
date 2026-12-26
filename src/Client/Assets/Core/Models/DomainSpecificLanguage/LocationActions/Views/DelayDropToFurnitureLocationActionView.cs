// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DelayDropToFurnitureLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public abstract class DelayDropToFurnitureLocationActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45fdd84
        protected DelayDropToFurnitureLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            IBuilding building = (IBuilding)action.Target;
            IDragBoxOpenStructureController controller = (IDragBoxOpenStructureController)battleController.BuilderController.GetBuildingController(building, building.X, building.Y);
            controller.SetTheBox(battleController.Characters[action.Character]);
        }

        // PORTED_RVA: 0x45fe2bc
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
