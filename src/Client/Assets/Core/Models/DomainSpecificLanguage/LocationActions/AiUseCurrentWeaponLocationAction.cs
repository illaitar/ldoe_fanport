// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AiUseCurrentWeaponLocationAction
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AiUseCurrentWeaponLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly CharacterModel _characterOwner;
        private readonly BattleContext _context;
        private readonly ILocationObject _target;

        // PORTED_RVA: 0x4519444
        public AiUseCurrentWeaponLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _characterOwner = (CharacterModel)owner;
            _context = context;
            _target = target;
        }

        // PORTED_RVA: 0x4519520
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4519524
        protected override void OnStart()
        {
            LocationActionDescriptionBase description = _context.References.LocationActions[_characterOwner.Weapon.AttackAction];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(description.Type, description, _context, _characterOwner, _target);
            _context.LocationModel.Actions.AddAction(action);
            Complete();
        }

        // PORTED_RVA: 0x45197e0
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45197e4
        protected override void Disposed()
        {
        }
    }
}
