// PORTED_CLASS: LocalPackages.Producer.Tasks.CheckpointTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class CheckpointTask : ProducerTask<CheckpointTaskDescription>
    {
        // PORTED_RVA: 0x4792f7c
        public override bool IsInstant => true;

        // PORTED_RVA: 0x4792f1c
        public CheckpointTask(CheckpointTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4792f84
        protected override void OnStart()
        {
            if (RuntimeProducer == null)
            {
                throw new InvalidOperationException("Checkpoint requires a producer");
            }

            RuntimeProducer.SaveCheckpoint(Description.CheckpointId);
            Complete();
        }
    }
}
