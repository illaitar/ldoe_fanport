// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SimpleCharacterLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SimpleCharacterLocationAction : SimpleCharacterLocationActionBase<SimpleLocationActionDescription>
    {
        // PORTED_RVA: 0x45a65f8
        public SimpleCharacterLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }
    }
}
