// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SwitchStringDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "switch_string")]
    public sealed class SwitchStringDescription : SwitchTaskDescription<string>
    {
        // PORTED_RVA: 0x4623038
        // PORTED_RVA: 0x4623268
        // PORTED_RVA: 0x46232c4
        public SwitchStringDescription(IDictionary<string, object> descrNode)
            : base(descrNode, (n, k) => n.GetString(k), raw => (raw != null, raw != null ? raw.ToString() : string.Empty))
        {
        }
    }
}
