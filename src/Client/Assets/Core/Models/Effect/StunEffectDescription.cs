// PORTED_CLASS: Assets.Core.Models.Effect.StunEffectDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Effect
{
    public class StunEffectDescription : TimeEffectDescription
    {
        // PORTED_RVA: 0x5df540c
        public StunEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
