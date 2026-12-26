// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ActionLocationAction
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ActionLocationAction : LocationActionBase<ActionLocationActionDescription>
    {
        private readonly CharacterModel _character;
        private readonly BattleContext _context;
        private readonly ActionStacksPayDialogController _dialog;
        private readonly ILocationObject _target;
        private readonly IState _cancelled;
        private readonly IState _auto;
        private readonly IActionDescription _action;

        // PORTED_RVA: 0x4517080
        public ActionLocationAction(
            ActionLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _context = context;
            _character = (CharacterModel)owner;
            _action = _context.References.Actions[description.ActionId];
        }

        // PORTED_RVA: 0x45171d0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45171d4
        protected override void OnStart()
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("player", _context.Player);
            arguments.AddEntity("location", _context.LocationModel);
            arguments.AddEntity("character", _character);
            arguments.AddObject("location_object", _target);
            if (_action.Check(_context.Player, arguments))
            {
                _action.Make(_context.Player, arguments);
            }

            Complete();
        }

        // PORTED_RVA: 0x451740c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4517410
        protected override void Disposed()
        {
        }
    }
}
