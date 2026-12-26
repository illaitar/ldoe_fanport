// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SwitchAtvTurretEnabledLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Transport.DynamicParams;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    internal class SwitchAtvTurretEnabledLocationAction : LocationActionBase<SwitchAtvTurretEnabledLocationActionDescription>
    {
        private readonly AtvDynamicParameters _dynamicParameters;
        private readonly CharacterModel Character;

        private TransportModel TransportModel
        {
            // PORTED_RVA: 0x45b3084
            get;
        }

        // PORTED_RVA: 0x45b308c
        public SwitchAtvTurretEnabledLocationAction(SwitchAtvTurretEnabledLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
            TransportModel = Character.Transport;
            _dynamicParameters = TransportModel.DynamicParameters as AtvDynamicParameters;
        }

        // PORTED_RVA: 0x45b31d4
        protected override void OnInit()
        {
            if (!_dynamicParameters.TurretEnabled)
            {
                _dynamicParameters.TurretEnabled = true;
                LocationActionDescriptionBase descr = Context.Player.References.LocationActions[Description.ActionId];
                ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, new object[] { descr, Context, TransportModel, null });
                Context.LocationModel.Actions.AddAction(action);
                TransportModel.Context.ModelView.GameEventsManager.TriggerEvent("RunAtvTurret");
            }
            else
            {
                _dynamicParameters.TurretEnabled = false;
                TransportModel.Context.ModelView.GameEventsManager.TriggerEvent("ResetAtvTurret");
            }
        }

        // PORTED_RVA: 0x45b3468
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45b34b0
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45b34b4
        protected override void Disposed()
        {
        }
    }
}
