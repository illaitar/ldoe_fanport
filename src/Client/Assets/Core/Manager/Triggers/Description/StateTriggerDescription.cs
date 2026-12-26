// PORTED_CLASS: Assets.Core.Manager.Triggers.Description.StateTriggerDescription
using Extensions;

namespace Assets.Core.Manager.Triggers.Description
{
    public class StateTriggerDescription : global::Assets.Core.Manager.Triggers.Description.TriggerDescription
    {
        // PORTED_RVA: 0x57d4980
        // PORTED_RVA: 0x57d4988
        public string State { get; private set; }

        // PORTED_RVA: 0x57d4990
        public StateTriggerDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            State = descrNode.GetString("state", "");
        }
    }
}
