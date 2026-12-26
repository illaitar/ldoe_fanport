// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.HidingObjectEnterLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class HidingObjectEnterLocationAction : SimpleLocationAction
    {
        private readonly BattleContext _context;

        // PORTED_RVA: 0x456664c
        public HidingObjectEnterLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
        }

        // PORTED_RVA: 0x456667c
        protected override void Completed()
        {
            base.Completed();
            if (Owner is CharacterModel character)
            {
                _context.LocationModel.HidingObjects.RegisterCharacterEnter(Target.LocationObjectId, character);
            }
        }
    }
}
