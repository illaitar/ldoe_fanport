// PORTED_CLASS: Assets.Core.Manager.Triggers.Description.TransportEventTriggerDescription
using Extensions;

namespace Assets.Core.Manager.Triggers.Description
{
    internal class TransportEventTriggerDescription : global::Assets.Core.Manager.Triggers.Description.TriggerDescription
    {
        // PORTED_RVA: 0x57d4a30
        public string EventId { get; }

        // PORTED_RVA: 0x57d4a38
        public TransportEventTriggerDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EventId = descrNode.GetString("event", "");
        }
    }
}
