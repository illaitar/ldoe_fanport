// PORTED_CLASS: Core.Models.LocationActions.ObjectAttack.MineLocationObjectRadiusAttackAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ObjectAttack;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Core.Models.LocationActions.ObjectAttack
{
    public class MineLocationObjectRadiusAttackAction : LocationObjectRadiusAttackAction
    {
        // PORTED_RVA: 0x570e8c8
        public MineLocationObjectRadiusAttackAction(
            LocationObjectAttackActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target) : base(description, context, CheckPlayerOwner(owner, target, context), target)
        {
        }

        // PORTED_RVA: 0x570e914
        private static ILocationObject CheckPlayerOwner(ILocationObject owner, ILocationObject target, BattleContext context)
        {
            LocationObjectModel targetModel = (LocationObjectModel)target;
            if (targetModel.Description.Components.Get<LocationTriggerComponentDescription>("location_trigger").CheckTrigger(context.LocationModel, targetModel))
            {
                return context.Player.Character;
            }

            return owner;
        }
    }
}
