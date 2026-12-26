// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.UseQuickSlotLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class UseQuickSlotLocationActionDescription : LocationActionDescriptionBase
    {
        public string Slot
        {
            // PORTED_RVA: 0x45e7140
            get;
        }

        // PORTED_RVA: 0x45e7148
        public UseQuickSlotLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Slot = descrNode.GetString("slot");
        }
    }
}
