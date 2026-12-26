// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DropDragBoxLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DropDragBoxLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        public CharacterModel Character
        {
            // PORTED_RVA: 0x45556fc
            get;
            // PORTED_RVA: 0x4555704
            private set;
        }

        // PORTED_RVA: 0x455570c
        public DropDragBoxLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x45557c4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45557c8
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x4555810
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4555814
        protected override void Disposed()
        {
        }
    }
}
