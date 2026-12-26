// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterLeaveLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterLeaveLocationAction : LocationObjectAction<CharacterLeaveLocationActionDescription>
    {
        // PORTED_RVA: 0x4535684
        public CharacterModel LeavingCharacter => (CharacterModel)_owner;

        // PORTED_RVA: 0x45356e0
        public CharacterLeaveLocationAction(
            CharacterLeaveLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4535758
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x453575c
        protected override void OnStart()
        {
            Complete();
            _owner.GetProperty<IStates>("states").Activate("leave_location");
            _context.LocationModel.Characters.RemoveItem(_context.LocationModel.Characters.GetIndex(LeavingCharacter));
        }

        // PORTED_RVA: 0x4535954
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4535958
        protected override void Disposed()
        {
        }
    }
}
