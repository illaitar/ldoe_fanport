// PORTED_CLASS: LocalPackages.Producer.Tasks.SwitchFloatTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class SwitchFloatTask : SwitchTask<SwitchFloatDescription, float>
    {
        // PORTED_RVA: 0x48dde3c
        public SwitchFloatTask(SwitchFloatDescription description, IProducerContext context)
            : base(description, context)
        {
        }
    }
}
