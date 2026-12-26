// PORTED_CLASS: Assets.Core.Models.Resources.ResourceBindings.ResourceBindingsSingleSourceDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources.ResourceBindings
{
    public class ResourceBindingsSingleSourceDescription : TypedDescription, IResourceBindingsSourceDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5c3774c
        public string Resource { get; }

        // PORTED_RVA: 0x5c37754
        public ResourceBindingsSingleSourceDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Resource = descrNode.GetString("resource", "");
        }
    }
}
