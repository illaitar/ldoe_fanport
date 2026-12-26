// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OpenUnlockedGradableChestLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OpenUnlockedGradableChestLocationAction : OpenUnlockedLootObjectLocationAction
    {
        // PORTED_RVA: 0x45822e4
        public OpenUnlockedGradableChestLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }
    }
}
