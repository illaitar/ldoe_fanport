// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StopBikePushingLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class StopBikePushingLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        // PORTED_RVA: 0x45b1170
        // PORTED_RVA: 0x45b120c
        public event Action OnActionCompliting;

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x45b12a8
            get;
            // PORTED_RVA: 0x45b12b0
            private set;
        }

        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x45b12b8
            get;
            // PORTED_RVA: 0x45b12c0
            private set;
        }

        public BattleContext BattleContext
        {
            // PORTED_RVA: 0x45b12c8
            get;
            // PORTED_RVA: 0x45b12d0
            private set;
        }

        // PORTED_RVA: 0x45b12d8
        public StopBikePushingLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            BattleContext = context;
            CharacterModel = (CharacterModel)owner;
            TransportModel = CharacterModel.Transport;
        }

        // PORTED_RVA: 0x45b13c0
        protected override void OnStart()
        {
            base.OnStart();
            TransportModel.SetControls(0f, 0.2f);
            _character.States.Deactivate("drive");
        }

        // PORTED_RVA: 0x45b14d0
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x45b1554
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            OnActionCompliting?.Invoke();
        }

        // PORTED_RVA: 0x45b15c0
        protected override void Completed()
        {
            base.Completed();
            _character.States.Deactivate("busy");
            _character.States.Deactivate("push_bike");
            _character.States.Deactivate("stun_resist");
            _character.States.Activate("default");
            CharacterModel.Transport.ResetDriver();
            CharacterModel.ChangeSpeed(0f);
        }
    }
}
