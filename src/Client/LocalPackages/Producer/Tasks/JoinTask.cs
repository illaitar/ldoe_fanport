// PORTED_CLASS: LocalPackages.Producer.Tasks.JoinTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class JoinTask : ProducerTask<JoinTaskDescription>
    {
        // PORTED_RVA: 0x479aebc
        public override bool IsInstant => true;

        // PORTED_RVA: 0x479ae5c
        public JoinTask(JoinTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x479aec4
        protected override void OnStart()
        {
        }
    }
}
