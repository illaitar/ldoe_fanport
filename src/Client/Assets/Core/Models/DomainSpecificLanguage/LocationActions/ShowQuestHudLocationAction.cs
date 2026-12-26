// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ShowQuestHudLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ShowQuestHudLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        public CharacterModel Character
        {
            // PORTED_RVA: 0x459dcf4
            get;
        }

        // PORTED_RVA: 0x459dcfc
        public ShowQuestHudLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x459ddc4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x459ddc8
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x459de10
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x459de14
        protected override void Disposed()
        {
        }
    }
}
