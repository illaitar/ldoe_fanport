// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DragboxTransportDropLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DragboxTransportDropLocationActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4601a20
        public DragboxTransportDropLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            GeneralTransportController transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[((TransportUsePointModel)Action.Target).TransportModel];
            if (!transportController.InitedController || transportController.TransportModel.Driver != null)
            {
                return;
            }
            transportController.StaticTransport.GetBoxSlot().SetTheBox(BattleController.Characters[Action.Character]);
        }

        // PORTED_RVA: 0x4601c3c
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
