// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UnlockTransportObjectLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Transport.View;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UnlockTransportObjectLocationActionView : UnlockLootObjectLocationActionViewBase<UnlockLootObjectLocationAction, AudioLocationActionViewDescription>
    {
        private TransportModel _transportModel;

        // PORTED_RVA: 0x465b8f0
        public UnlockTransportObjectLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x465b960
        protected override void OnStart()
        {
            _transportModel = (TransportModel)Action.Target;
            base.OnStart();
        }

        // PORTED_RVA: 0x465ba40
        protected override void FillViewParams()
        {
            TransportView transportView = Manager.References.TransportViews[_transportModel.Description.Id];
            UnlockSound = transportView.UnlockSound;
            LootProgressBarScale = transportView.LootProgressBarScale;
            LootProgressBarOffset = transportView.LootProgressBarOffset;
        }

        // PORTED_RVA: 0x465baec
        protected override IFollowTarget GetProgressFollowTarget()
        {
            GeneralTransportController transportController = GetTransportController();
            return new FollowTransformTarget(transportController.StaticTransportContainer.UseTransform, true);
        }

        // PORTED_RVA: 0x465bb68
        private GeneralTransportController GetTransportController()
        {
            return BattleController.LocationController.ObjectsCollection.LocationTransports[_transportModel];
        }

        // PORTED_RVA: 0x465bbd4
        protected override void OnUnlocked()
        {
            Manager.SoundManager.PlaySound(ViewDescription.AudioId);
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "transport_model", _transportModel },
                { "is_self", BattleController.BattleContext.Player.Transport.Contains(_transportModel) }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("transport", dialogParams));
        }
    }
}
