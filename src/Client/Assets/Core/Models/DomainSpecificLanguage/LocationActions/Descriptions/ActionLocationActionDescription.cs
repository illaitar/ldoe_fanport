// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ActionLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ActionLocationActionDescription : LocationActionDescriptionBase
    {
        public string ActionId
        {
            // PORTED_RVA: 0x45d5c0c
            get;
            // PORTED_RVA: 0x45d5c14
            private set;
        }

        // PORTED_RVA: 0x45d5c1c
        public ActionLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
        }
    }
}
