// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.EventLetterDialogLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class EventLetterDialogLocationActionDescription : SimpleLocationActionDescription
    {
        public string ContentId
        {
            // PORTED_RVA: 0x45dc0a8
            get;
        }

        // PORTED_RVA: 0x45dc0b0
        public EventLetterDialogLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ContentId = descrNode.GetString("content_id", string.Empty);
        }
    }
}
