// PORTED_CLASS: Assets.Core.Models.Effect.AmountTickEffectDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class AmountTickEffectDescription : TickEffectDescription
    {
        // PORTED_RVA: 0x5dee5e8
        public string EndTsAmountId { get; }

        // PORTED_RVA: 0x5dee5f0
        public AmountTickEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EndTsAmountId = descrNode.GetString("end_ts_amount_id", "");
        }
    }
}
