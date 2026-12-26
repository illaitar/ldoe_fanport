// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GetOffTransportLocationAction
using System;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GetOffTransportLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        // PORTED_RVA: 0x45602c4
        // PORTED_RVA: 0x4560360
        public event Action OnActionCompleting;

        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x45603fc
            get;
            // PORTED_RVA: 0x4560404
            private set;
        }

        public BattleContext Context
        {
            // PORTED_RVA: 0x456040c
            get;
            // PORTED_RVA: 0x4560414
            private set;
        }

        // PORTED_RVA: 0x455fe00
        public GetOffTransportLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Context = context;
            CharacterModel = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x455ffa4
        protected override void OnStart()
        {
            _character.States.Activate("get_off_transport");
            base.OnStart();
            _character.States.Deactivate("drive");
        }

        // PORTED_RVA: 0x456041c
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x4560178
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            CallOnCompleting();
        }

        // PORTED_RVA: 0x45604bc
        protected override void Completed()
        {
            base.Completed();
            if (CharacterModel == null)
            {
                AnalyticsManager.TrackClientError("error_id_48_reason_owner_null", string.Empty);
            }
            else if (CharacterModel.Transport == null)
            {
                AnalyticsManager.TrackClientError("error_id_48_reason_transport_null", string.Empty);
            }

            _character.States.Deactivate("stun_resist");
            _character.States.Deactivate("busy");
            _character.States.Activate("default");

            if (CharacterModel != null)
            {
                if (CharacterModel.Transport != null)
                {
                    CharacterModel.Transport.ResetDriver();
                }

                CharacterModel.ChangeSpeed(0f);
            }

            _character.States.Deactivate("get_off_transport");
        }

        // PORTED_RVA: 0x45604a0
        private void CallOnCompleting()
        {
            OnActionCompleting?.Invoke();
        }
    }
}
