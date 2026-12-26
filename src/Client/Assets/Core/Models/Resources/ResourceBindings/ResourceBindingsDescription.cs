// PORTED_CLASS: Assets.Core.Models.Resources.ResourceBindings.ResourceBindingsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Resources.ResourceBindings
{
    public class ResourceBindingsDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5c371c8
        public Descriptions<BindingDescription> Bindings { get; }

        // PORTED_RVA: 0x5c371d0
        public ResourceBindingsDescription(IDictionary<string, object> descrNode)
            : base("resource_bindings", descrNode)
        {
            Bindings = CreateDescriptions<BindingDescription>(descrNode.GetNode("bindings"));
        }
    }
}
