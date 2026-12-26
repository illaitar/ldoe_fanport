// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerOverridesParser
using System.Collections.Generic;
using Extensions;

namespace LocalPackages.Producer.Common.Descriptions
{
    internal static class ProducerOverridesParser
    {
        // PORTED_RVA: 0x44d0120
        public static IReadOnlyDictionary<string, object> Parse(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> overridesNode = descrNode.TryGetNode("overrides");
            if (overridesNode == null)
            {
                return new Dictionary<string, object>();
            }

            Dictionary<string, object> result = new Dictionary<string, object>(overridesNode.Count);
            foreach (string key in overridesNode.Keys)
            {
                result[key] = ProducerTaskDescription.ParseDynamicValue(overridesNode, key);
            }

            return result;
        }
    }
}
