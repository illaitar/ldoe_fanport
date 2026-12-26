// PORTED_CLASS: Assets.Core.Models.Effect.DelicateDurabilityStackEffectDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class DelicateDurabilityStackEffectDescription : InventoryStackEffectDescription
    {
        // PORTED_RVA: 0x5def424
        public IAmount DamageModify { get; }

        // PORTED_RVA: 0x5def42c
        public DelicateDurabilityStackEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DamageModify = BuildTypedDescription<IAmount>(descrNode.GetValue("damage_modify", (object)0));
        }
    }
}
