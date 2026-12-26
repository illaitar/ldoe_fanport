// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StunCharacterLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class StunCharacterLocationAction : LocationActionBase<StunCharacterLocationActionDescription>
    {
        private readonly double _duration;
        private double _elapsedTime;
        private bool _isCanceled;

        public CharacterModel Target
        {
            // PORTED_RVA: 0x45b1e4c
            get;
            // PORTED_RVA: 0x45b1e54
            private set;
        }

        // PORTED_RVA: 0x45b1e5c
        public StunCharacterLocationAction(StunCharacterLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            Target = (CharacterModel)target;
            _duration = Description.Duration;
        }

        // PORTED_RVA: 0x45b1f3c
        protected override void OnInit()
        {
            if (!Target.CanBeStunned())
            {
                _isCanceled = true;
                Complete();
                return;
            }

            Target.States.Activate("stun");
            Target.States.Activate("cancel_action");
            Target.States.Deactivate("default");
            Target.States.Activate("busy");
        }

        // PORTED_RVA: 0x45b21ec
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45b21f0
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime >= _duration)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45b2268
        protected override void Completed()
        {
            if (_isCanceled)
            {
                return;
            }

            Target.States.Activate("default");
            Target.States.Deactivate("busy");
            Target.States.Deactivate("stun");
        }

        // PORTED_RVA: 0x45b2460
        protected override void Disposed()
        {
        }
    }
}
