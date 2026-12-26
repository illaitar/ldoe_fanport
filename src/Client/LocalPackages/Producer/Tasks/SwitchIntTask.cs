// PORTED_CLASS: LocalPackages.Producer.Tasks.SwitchIntTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class SwitchIntTask : SwitchTask<SwitchIntDescription, int>
    {
        // PORTED_RVA: 0x48ddddc
        public SwitchIntTask(SwitchIntDescription description, IProducerContext context)
            : base(description, context)
        {
        }
    }
}
