// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterSneakLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    internal class CharacterSneakLocationAction : LocationActionBase<CharacterSneakLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly ILocationObject _owner;
        private readonly ILocationObject _target;
        private CharacterModel _character;

        // PORTED_RVA: 0x4536818
        public CharacterSneakLocationAction(
            CharacterSneakLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _owner = owner;
            _target = target;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4536918
        protected override void OnInit()
        {
            IState stealthState = _character.States["player_stealth"];
            if (stealthState.Activated)
            {
                stealthState.Deactivate(_character);
            }
            else
            {
                stealthState.Activate(_character);
            }
        }

        // PORTED_RVA: 0x4536afc
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x4536b44
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4536b48
        protected override void Disposed()
        {
        }
    }
}
