// PORTED_CLASS: Assets.Core.Manager.Triggers.Description.TransportUpgradeModuleTriggerDescription
using Extensions;

namespace Assets.Core.Manager.Triggers.Description
{
    internal class TransportUpgradeModuleTriggerDescription : global::Assets.Core.Manager.Triggers.Description.TriggerDescription
    {
        // PORTED_RVA: 0x57d4b7c
        public string StackId { get; }

        // PORTED_RVA: 0x57d4b84
        public TransportUpgradeModuleTriggerDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StackId = descrNode.GetString("stack_id", "");
        }
    }
}
