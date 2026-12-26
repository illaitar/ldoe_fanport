// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PlayerDamageAreaStaticSlowLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PlayerDamageAreaStaticSlowLocationActionDescription : PlayerDamageAreaStaticLocationActionDescription
    {
        public string SlowAmountId
        {
            // PORTED_RVA: 0x45e0f98
            get;
        }

        public string DecreaseDurabilityAmountId
        {
            // PORTED_RVA: 0x45e0fa0
            get;
        }

        public string DamageAmountId
        {
            // PORTED_RVA: 0x45e0fa8
            get;
        }

        // PORTED_RVA: 0x45e0fb0
        public PlayerDamageAreaStaticSlowLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SlowAmountId = descrNode.GetString("slow_amount_id", string.Empty);
            DecreaseDurabilityAmountId = descrNode.GetString("decrease_durability_amount_id", string.Empty);
            DamageAmountId = descrNode.GetString("damage_amount_id", string.Empty);
        }
    }
}
