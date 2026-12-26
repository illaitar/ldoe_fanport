// PORTED_CLASS: Assets.Core.Manager.Triggers.Description.ResourceTriggerDescription
using Extensions;

namespace Assets.Core.Manager.Triggers.Description
{
    public class ResourceTriggerDescription : global::Assets.Core.Manager.Triggers.Description.TriggerDescription
    {
        // PORTED_RVA: 0x57d46f4
        public string Resource { get; }

        // PORTED_RVA: 0x57d46fc
        public double Amount { get; }

        // PORTED_RVA: 0x57d4704
        public global::Assets.Core.Models.Comprasion.IComparison Operation { get; }

        // PORTED_RVA: 0x57d470c
        public ResourceTriggerDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Resource = descrNode.GetString("resource", "");
            Amount = descrNode.GetDouble("amount", 0d);
            global::System.Collections.Generic.IDictionary<string, object> operationNode = descrNode.TryGetNode("operation", global::Assets.Core.Any.Consts.TrueRequirementNode);
            Operation = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.Comprasion.IComparison>(operationNode.GetString("type", ""), operationNode);
        }
    }
}
