// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OpenLocationDoorLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OpenLocationDoorLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly string _triggerId;
        private readonly BattleContext _context;
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x45807b8
        public OpenLocationDoorLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
            _triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
        }

        // PORTED_RVA: 0x45809c0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45809c4
        protected override void OnStart()
        {
            _character.States.Deactivate("player_stealth");
            _context.LocationModel.SetTrigger(_triggerId, true);
            Complete();
        }

        // PORTED_RVA: 0x4580ad0
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4580ad4
        protected override void Disposed()
        {
        }
    }
}
