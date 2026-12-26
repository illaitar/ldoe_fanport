// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseLonePuppyLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseLonePuppyLocationAction : SimpleCharacterLocationAction
    {
        // PORTED_RVA: 0x45c6308
        public UseLonePuppyLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45c6310
        protected override void Completed()
        {
            base.Completed();
            DelayLocationActionDescription actionDescription = Context.References.LocationActions.Get<DelayLocationActionDescription>("delay_lone_puppy_take");
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(actionDescription.Type, actionDescription, Context, OwnerCharacter, Target);
            Context.LocationModel.Actions.AddAction(action);
        }
    }
}
