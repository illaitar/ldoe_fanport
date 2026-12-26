// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ShowExhibitionNotifyMessageLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ShowExhibitionNotifyMessageLocationAction : SimpleLocationAction
    {
        public TransportModel Target
        {
            // PORTED_RVA: 0x459d03c
            get;
        }

        // PORTED_RVA: 0x459d044
        public ShowExhibitionNotifyMessageLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Target = (TransportModel)target;
        }
    }
}
