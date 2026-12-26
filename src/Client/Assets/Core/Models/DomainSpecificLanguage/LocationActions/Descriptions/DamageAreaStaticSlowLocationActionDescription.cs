// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DamageAreaStaticSlowLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DamageAreaStaticSlowLocationActionDescription : DamageAreaStaticLocationActionDescription
    {
        public string SlowAmountId
        {
            // PORTED_RVA: 0x45db660
            get;
        }

        public string DecreaseDurabilityAmountId
        {
            // PORTED_RVA: 0x45db668
            get;
        }

        public string DamageAmountId
        {
            // PORTED_RVA: 0x45db670
            get;
        }

        // PORTED_RVA: 0x45db678
        public DamageAreaStaticSlowLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SlowAmountId = descrNode.GetString("slow_amount_id", string.Empty);
            DecreaseDurabilityAmountId = descrNode.GetString("decrease_durability_amount_id", string.Empty);
            DamageAmountId = descrNode.GetString("damage_amount_id", string.Empty);
        }
    }
}
