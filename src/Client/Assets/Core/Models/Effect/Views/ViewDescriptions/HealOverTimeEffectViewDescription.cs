// PORTED_CLASS: Assets.Core.Models.Effect.Views.ViewDescriptions.HealOverTimeEffectViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Effect.Views.ViewDescriptions
{
    public class HealOverTimeEffectViewDescription : EffectViewDescription
    {
        public float _tickHealAmount;

        // PORTED_RVA: 0x5df8dd0
        public HealOverTimeEffectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _tickHealAmount = descrNode.GetFloat("tick_heal_amount", 0f);
        }
    }
}
