// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DelayDragboxWatchtowerDropLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DelayDragboxWatchtowerDropLocationActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45fdac0
        public DelayDragboxWatchtowerDropLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            IBuilding building = (IBuilding)action.Target;
            WatchtowerCollectionStructureController controller = (WatchtowerCollectionStructureController)battleController.BuilderController.GetBuildingController(building, building.X, building.Y);
            CharacterController character = battleController.Characters[action.Character];
            controller.SetTheBox(character);
        }

        // PORTED_RVA: 0x45fdd7c
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
