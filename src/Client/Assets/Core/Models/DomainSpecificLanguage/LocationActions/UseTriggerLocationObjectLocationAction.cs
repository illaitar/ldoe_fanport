// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseTriggerLocationObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseTriggerLocationObjectLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private BattleContext _battleContext;
        private ILocationObject _target;
        private CharacterModel _owner;

        public ILocationObject Target
        {
            // PORTED_RVA: 0x45cb9d0
            get => _target;
        }

        // PORTED_RVA: 0x45cb9d8
        public UseTriggerLocationObjectLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = (CharacterModel)owner;
            _target = target;
            _battleContext = context;
        }

        // PORTED_RVA: 0x45cbac4
        protected override void OnInit()
        {
            _battleContext.LocationModel.SetTrigger(_target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value, true);
            _owner.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45cbcd8
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45cbd20
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45cbd24
        protected override void Disposed()
        {
        }
    }
}
