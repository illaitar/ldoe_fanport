// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DynamicResourceTreeNodeDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Resources.DynamicResource;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class DynamicResourceTreeNodeDescription : BehaviourTreeNodeDescription<DynamicResourceTreeNode>
    {
        public enum Operation
        {
            Replace = 0,
            Clear = 1,
        }

        private readonly DynamicResourceModifierDescription _modifiedDynamicResource;
        private readonly Operation _operation;

        // PORTED_RVA: 0x4688668
        public string DynamicResource => _modifiedDynamicResource.Resource;

        // PORTED_RVA: 0x4688680
        public DynamicResourceModifier DynamicResourceModifier => new DynamicResourceModifier(
            _modifiedDynamicResource.ModifierType,
            _modifiedDynamicResource.ModifierAmount,
            _modifiedDynamicResource.HiddenInUi);

        // PORTED_RVA: 0x46886f8
        public Operation TargetOperation => _operation;

        // PORTED_RVA: 0x4688700
        public DynamicResourceTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _modifiedDynamicResource = new DynamicResourceModifierDescription(descrNode.TryGetNode("modified_dynamic_resource"));
            string operation = descrNode.GetString("operation", "replace");
            if (operation == "replace")
            {
                _operation = Operation.Replace;
            }
            else if (operation == "clear")
            {
                _operation = Operation.Clear;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }
    }
}
