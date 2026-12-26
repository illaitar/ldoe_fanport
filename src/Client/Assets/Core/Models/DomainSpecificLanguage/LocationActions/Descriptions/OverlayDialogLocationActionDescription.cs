// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.OverlayDialogLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class OverlayDialogLocationActionDescription : LocationActionDescriptionBase
    {
        public string ContentViewId
        {
            // PORTED_RVA: 0x45e0190
            get;
        }

        // PORTED_RVA: 0x45d5f94
        public OverlayDialogLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ContentViewId = descrNode.GetString("content_view_id", string.Empty);
        }
    }
}
