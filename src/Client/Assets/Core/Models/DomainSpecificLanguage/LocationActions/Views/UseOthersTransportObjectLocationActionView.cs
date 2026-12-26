// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseOthersTransportObjectLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseOthersTransportObjectLocationActionView : LocationActionView<UseTransportObjectLocationAction, AudioLocationActionViewDescription>
    {
        private readonly TransportModel _transport;

        // PORTED_RVA: 0x4660fac
        public UseOthersTransportObjectLocationActionView(GameManager manager, BattleController battleController, UseTransportObjectLocationAction action)
            : base(manager, battleController, action)
        {
            _transport = (TransportModel)Action.Target;
        }

        // PORTED_RVA: 0x46610b0
        protected override void OnActionComplete(ILocationAction action)
        {
            Manager.SoundManager.PlaySound(ViewDescription.AudioId);
            Dictionary<string, object> paramsDict = new Dictionary<string, object>
            {
                { "transport_model", _transport },
                { "is_self", BattleController.BattleContext.Player.Transport.Contains(_transport) }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("transport", paramsDict));
        }
    }
}
