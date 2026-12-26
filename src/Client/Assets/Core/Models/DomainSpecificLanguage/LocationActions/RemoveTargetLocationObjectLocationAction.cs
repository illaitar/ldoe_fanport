// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RemoveTargetLocationObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RemoveTargetLocationObjectLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        // PORTED_RVA: 0x4595b10
        public RemoveTargetLocationObjectLocationAction(
            DelayLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4595b88
        protected override void Completed()
        {
            _context.LocationModel.LocationObjects.RemoveItem(
                _context.LocationModel.LocationObjects.GetIndex((LocationObjectModel)_target));
            base.Completed();
        }
    }
}
