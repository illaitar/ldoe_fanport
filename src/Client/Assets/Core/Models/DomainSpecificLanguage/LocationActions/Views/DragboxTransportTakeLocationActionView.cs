// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DragboxTransportTakeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Transport;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DragboxTransportTakeLocationActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4601c40
        public DragboxTransportTakeLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            GeneralTransportController transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[((TransportUsePointModel)Action.Target).TransportModel];
            if (!transportController.InitedController)
            {
                return;
            }
            BoxSlotController boxSlot = transportController.StaticTransport.GetBoxSlot();
            CharacterController characterController = BattleController.Characters[Action.Character];
            if (boxSlot.SelectedCell == null)
            {
                boxSlot.TakeTheBoxFromFirstSlot(characterController);
            }
            else
            {
                boxSlot.TakeTheBoxFromSelectedCell(characterController, boxSlot.SelectedCell);
            }
        }

        // PORTED_RVA: 0x4601e70
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
