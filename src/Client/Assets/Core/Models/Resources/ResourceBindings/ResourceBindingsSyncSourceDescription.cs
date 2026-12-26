// PORTED_CLASS: Assets.Core.Models.Resources.ResourceBindings.ResourceBindingsSyncSourceDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources.ResourceBindings
{
    public class ResourceBindingsSyncSourceDescription : TypedDescription, IResourceBindingsSourceDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5c37dac
        public string Resource { get; }

        // PORTED_RVA: 0x5c37db4
        public ResourceBindingsSyncSourceDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Resource = descrNode.GetString("resource", "");
        }
    }
}
