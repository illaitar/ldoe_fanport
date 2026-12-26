// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OpenPlayerCollectionLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OpenPlayerCollectionLocationAction : OpenDialogLocationAction<OpenPlayerCollectionLocationActionDescription>
    {
        // PORTED_RVA: 0x4581bf0
        public OpenPlayerCollectionLocationAction(OpenPlayerCollectionLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }
    }
}
