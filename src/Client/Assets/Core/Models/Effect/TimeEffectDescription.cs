// PORTED_CLASS: Assets.Core.Models.Effect.TimeEffectDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class TimeEffectDescription : EffectDescription
    {
        // PORTED_RVA: 0x5df6408
        // PORTED_RVA: 0x5df6410
        public IAmount Time { get; private set; }

        // PORTED_RVA: 0x5df5410
        public TimeEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Time = BuildTypedDescription<IAmount>(descrNode.GetValue("time", (object)1));
        }
    }
}
