// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SwitchFloatDescription
using System;
using System.Collections.Generic;
using System.Globalization;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "switch_float")]
    public sealed class SwitchFloatDescription : SwitchTaskDescription<float>
    {
        // PORTED_RVA: 0x4622d28
        // PORTED_RVA: 0x4623024
        public SwitchFloatDescription(IDictionary<string, object> descrNode)
            : base(descrNode, (n, k) => n.GetFloat(k), ParseCase)
        {
        }

        // PORTED_RVA: 0x4622ea4
        private static ValueTuple<bool, float> ParseCase(object raw)
        {
            string text = Convert.ToString(raw, CultureInfo.InvariantCulture);
            if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed))
            {
                return (true, parsed);
            }

            return (false, 0f);
        }
    }
}
