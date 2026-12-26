// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ActivitiesTicketsDialogLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ActivitiesTicketsDialogLocationActionDescription : OverlayDialogLocationActionDescription
    {
        public string ActivityId
        {
            // PORTED_RVA: 0x45d6030
            get;
            // PORTED_RVA: 0x45d6038
            private set;
        }

        // PORTED_RVA: 0x45d6040
        public ActivitiesTicketsDialogLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ActivityId = descrNode.GetString("activity_id", string.Empty);
        }
    }
}
