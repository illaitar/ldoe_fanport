// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SwitchIntDescription
using System;
using System.Collections.Generic;
using System.Globalization;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "switch_int")]
    public sealed class SwitchIntDescription : SwitchTaskDescription<int>
    {
        // PORTED_RVA: 0x46229e0
        // PORTED_RVA: 0x4622d14
        public SwitchIntDescription(IDictionary<string, object> descrNode)
            : base(descrNode, (n, k) => n.GetInt(k), ParseCase)
        {
        }

        // PORTED_RVA: 0x4622b5c
        private static ValueTuple<bool, int> ParseCase(object raw)
        {
            if (raw is int i)
            {
                return (true, i);
            }

            if (raw is long l && l == (int)l)
            {
                return (true, (int)l);
            }

            if (int.TryParse(raw?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
            {
                return (true, parsed);
            }

            return (false, 0);
        }
    }
}
