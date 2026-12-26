// PORTED_CLASS: Assets.Core.Models.Effect.StateEffectDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class StateEffectDescription : TickEffectDescription
    {
        // PORTED_RVA: 0x5df47d0
        public string StateId { get; }

        // PORTED_RVA: 0x5df47d8
        public StateEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StateId = descrNode.GetString("state_id", string.Empty);
        }
    }
}
