// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseTransportDragBoxLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseTransportDragBoxLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterModel _characterModel;
        private readonly TransportUsePointModel _transportDragBoxModel;

        // PORTED_RVA: 0x45ca704
        public UseTransportDragBoxLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _characterModel = (CharacterModel)owner;
            _transportDragBoxModel = (TransportUsePointModel)target;
        }

        // PORTED_RVA: 0x45ca864
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45ca868
        protected override void OnStart()
        {
            Vector3 direction = _transportDragBoxModel.Position - _characterModel.Position;
            _characterModel.SetRotation(direction.normalized.RotationVector());
            Complete();
            _characterModel.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45caa78
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45caa7c
        protected override void Completed()
        {
            base.Completed();
            bool isEmpty = _characterModel.DragBox.IsEmpty();
            string actionId = isEmpty ? "delay_dragbox_transport_take" : "delay_dragbox_transport_drop";
            DelayLocationActionDescription actionDescription = _context.References.LocationActions.Get<DelayLocationActionDescription>(actionId);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(actionDescription.Type, actionDescription, _context, _characterModel, _transportDragBoxModel);
            TryToSendAnalytics(!isEmpty);
            _context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x45cad74
        private void TryToSendAnalytics(bool isDrop)
        {
            TransportModel transportModel = _context.Player.Transport.Get<TransportModel>(_transportDragBoxModel.Id);
            if (!transportModel.TransportDescription.SendAdditionalAnalytics)
            {
                return;
            }
            string action = isDrop ? "drag_box_input" : "drag_box_output";
            string analyticsLabel = GetAnalyticsLabel(transportModel, isDrop);
            if (string.IsNullOrEmpty(analyticsLabel))
            {
                return;
            }
            IExperienceResource experience = transportModel.Resources.Get<IExperienceResource>("experience");
            Dictionary<string, object> customParams = new Dictionary<string, object>();
            customParams.Add("value_2", (experience.CurrentLevelIndex + 1).ToString());
            _context.AnalyticsManager.CustomTrack(true, true, transportModel.TransportDescription.AnalyticsId, action, analyticsLabel, 1, _context.LocationModel.Id, customParams);
        }

        // PORTED_RVA: 0x45cb064
        private string GetAnalyticsLabel(TransportModel transportModel, bool isDrop)
        {
            if (isDrop)
            {
                return _characterModel.DragBox.Stacks.First().Id;
            }
            return transportModel.SelectedDragBoxCell?.Stack?.Id ?? transportModel.DragBoxInventories.Cells.FirstOrDefault(cell => cell.Stack != null)?.Stack?.Id;
        }

        // PORTED_RVA: 0x45cb49c
        protected override void Disposed()
        {
        }
    }
}
