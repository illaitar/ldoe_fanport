// PORTED_CLASS: Assets.Core.Models.Effect.ProlongedStateEffectDescription
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public sealed class ProlongedStateEffectDescription : EffectDescription
    {
        // PORTED_RVA: 0x5df03c0
        public IAmount TickDamage { get; }

        // PORTED_RVA: 0x5df03c8
        public IAmount TickArmorDamage { get; }

        // PORTED_RVA: 0x5df03d0
        public HitSource HitSource { get; }

        // PORTED_RVA: 0x5df03d8
        public IAmount ProlongDuration { get; }

        // PORTED_RVA: 0x5df03e0
        public IAmount DamageTickPeriod { get; }

        // PORTED_RVA: 0x5df03e8
        public IAmount Duration { get; }

        // PORTED_RVA: 0x5df03f0
        public ProlongedStateStunDescription Stun { get; }

        // PORTED_RVA: 0x5df03f8
        public ProlongedStateEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TickDamage = BuildTypedDescription<IAmount>(descrNode.GetValue("tick_damage", (object)0));
            TickArmorDamage = BuildTypedDescription<IAmount>(descrNode.GetValue("tick_armor_damage", (object)0));
            HitSource = (HitSource)descrNode.GetInt("hit_source", 0);
            ProlongDuration = BuildTypedDescription<IAmount>(descrNode.GetValue("prolong_duration", (object)1));
            DamageTickPeriod = BuildTypedDescription<IAmount>(descrNode.GetValue("damage_tick_period", (object)1));
            Duration = BuildTypedDescription<IAmount>(descrNode.GetValue("duration", (object)1));
            Stun = descrNode.ContainsKey("stun")
                ? new ProlongedStateStunDescription(descrNode.GetNode("stun"))
                : null;
        }
    }
}
