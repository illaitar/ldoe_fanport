// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseTransportObjectLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseTransportObjectLocationActionView : LocationActionView<UseTransportObjectLocationAction, UseTransportObjectLocationActionViewDescription>
    {
        private readonly TransportModel _transport;

        // PORTED_RVA: 0x4662ca8
        public UseTransportObjectLocationActionView(GameManager manager, BattleController battleController, UseTransportObjectLocationAction action)
            : base(manager, battleController, action)
        {
            _transport = ((TransportUsePointModel)Action.Target).TransportModel;
        }

        // PORTED_RVA: 0x4662d80
        protected override void OnActionComplete(ILocationAction action)
        {
            Manager.SoundManager.PlaySound(ViewDescription.AudioId);
            string dialogId = _transport.TransportType == "atv" ? "transport_atv" : "transport";
            Dictionary<string, object> paramsDict = new Dictionary<string, object>
            {
                { "transport_model", _transport },
                { "is_self", BattleController.BattleContext.Player.Transport.Contains(_transport) },
                { "inventory_tabs_state", ViewDescription.DefaultDialogTab }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(dialogId, paramsDict));
        }
    }
}
