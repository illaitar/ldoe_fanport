// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.RerouteTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "reroute")]
    public class RerouteTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x4617dd8
        public RerouteTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }
    }
}
