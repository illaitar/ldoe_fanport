// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.HidingObjectExitLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class HidingObjectExitLocationAction : SimpleLocationAction
    {
        private readonly BattleContext _context;

        // PORTED_RVA: 0x45667a4
        public HidingObjectExitLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
        }

        // PORTED_RVA: 0x45667d4
        protected override void Completed()
        {
            base.Completed();
            if (Owner is CharacterModel character)
            {
                _context.LocationModel.HidingObjects.RegisterCharacterExit(Target.LocationObjectId, character);
            }
        }
    }
}
