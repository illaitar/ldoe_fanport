// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PerkUseLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PerkUseLocationActionDescription : LocationActionDescriptionBase
    {
        public string SlotId
        {
            // PORTED_RVA: 0x45e051c
            get;
            // PORTED_RVA: 0x45e0524
            private set;
        }

        // PORTED_RVA: 0x45e052c
        public PerkUseLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SlotId = descrNode.GetString("slot_id", string.Empty);
        }
    }
}
