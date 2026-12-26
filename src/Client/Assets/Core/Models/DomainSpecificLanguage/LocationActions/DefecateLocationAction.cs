// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DefecateLocationAction
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DefecateLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly CharacterModel _character;
        private readonly ConsumableResource _defecateResource;
        private readonly IActionDescription _defecateActionDescription;
        private double _elapsedTime;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x454a35c
            get => _character;
        }

        public float Duration
        {
            // PORTED_RVA: 0x454a364
            get;
            // PORTED_RVA: 0x454a36c
            private set;
        }

        // PORTED_RVA: 0x454a374
        public DefecateLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _character = (CharacterModel)owner;
            _defecateResource = _character.Stats.Get<ConsumableResource>("defecate");
            _defecateActionDescription = context.References.Actions["use_defecate"];
            _character.States.Activate("stun_resist");
            Duration = 7f;
        }

        // PORTED_RVA: 0x454a60c
        protected override void OnInit()
        {
            _defecateResource.SetAmount(0.0);
            _elapsedTime = 0.0;
            _character.States.Deactivate("default");
            _character.States.Activate("busy");
            _character.States.Activate("defecating");
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x454a8a0
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x454a8a4
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            _character.ClearDpadSpeed();
            CallOnUpdate(deltaTime);
            if (_elapsedTime < Duration)
            {
                return;
            }

            if (_defecateActionDescription.Check(_character))
            {
                _defecateActionDescription.Make(_character);
            }
            Complete();
        }

        // PORTED_RVA: 0x454aa64
        protected override void Completed()
        {
            base.Completed();
            _character.States.Activate("default");
            _character.States.Deactivate("busy");
            _character.States.Deactivate("defecating");
            _character.States.Deactivate("stun_resist");
        }

        // PORTED_RVA: 0x454acec
        protected override void Disposed()
        {
        }
    }
}
