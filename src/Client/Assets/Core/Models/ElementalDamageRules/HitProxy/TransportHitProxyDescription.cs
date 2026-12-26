// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.HitProxy.TransportHitProxyDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules.HitProxy
{
    public class TransportHitProxyDescription : TypedDescription, IHitProxyDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5e2b464
        public float DamageMultiplier { get; }

        // PORTED_RVA: 0x5e2b46c
        public TransportHitProxyDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DamageMultiplier = descrNode.GetFloat("damage_multiplier");
        }
    }
}
