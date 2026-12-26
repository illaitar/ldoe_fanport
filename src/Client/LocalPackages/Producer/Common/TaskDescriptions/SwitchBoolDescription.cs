// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SwitchBoolDescription
using System;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "switch_bool")]
    public sealed class SwitchBoolDescription : SwitchTaskDescription<bool>
    {
        // PORTED_RVA: 0x4623368
        // PORTED_RVA: 0x4623638
        public SwitchBoolDescription(IDictionary<string, object> descrNode)
            : base(descrNode, (n, k) => n.GetBool(k), ParseCase)
        {
        }

        // PORTED_RVA: 0x46234e4
        private static ValueTuple<bool, bool> ParseCase(object raw)
        {
            if (raw is bool b)
            {
                return (true, b);
            }

            if (bool.TryParse(raw?.ToString(), out bool parsed))
            {
                return (true, parsed);
            }

            return (false, false);
        }
    }
}
