// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DisableCharacterBehaviourLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DisableCharacterBehaviourLocationAction : LocationActionBase<DelayLocationActionDescription>
    {
        private readonly ILocationObject _owner;
        private double _elapsedTime;
        private ActualProperty<bool> _enableAiProperty;
        private BattleContext _battleContext;

        public CharacterModel Target
        {
            // PORTED_RVA: 0x454e2f8
            get;
            // PORTED_RVA: 0x454e300
            private set;
        }

        // PORTED_RVA: 0x454e308
        public DisableCharacterBehaviourLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            _owner = owner;
            Target = (CharacterModel)target;
        }

        // PORTED_RVA: 0x454e3e0
        protected override void OnInit()
        {
            _enableAiProperty = Target.GetProperty<ActualProperty<bool>>("ai_driven");
            _enableAiProperty.Value = false;
        }

        // PORTED_RVA: 0x454e470
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x454e474
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime >= Description.Duration)
            {
                Target.Behaviour.Skip();
                _enableAiProperty.Value = true;
                Complete();
            }
        }

        // PORTED_RVA: 0x454e5a4
        protected override void Disposed()
        {
        }
    }
}
