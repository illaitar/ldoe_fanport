// PORTED_CLASS: LocalPackages.Producer.Tasks.ObjectSetStateTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class ObjectSetStateTask : ProducerTask<ObjectSetStateTaskDescription>
    {
        // PORTED_RVA: 0x479d4dc
        public override bool IsInstant => true;

        // PORTED_RVA: 0x479d47c
        public ObjectSetStateTask(ObjectSetStateTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x479d4e4
        protected override void OnStart()
        {
            string objectId = Description.Object.Read(Values);
            IReadOnlyList<ProducerTask> tasks = RuntimeProducer?.Tasks;
            ObjectTask target = ObjectTask.Find(tasks, objectId);
            if (target != null)
            {
                target.SetState(Description.State);
            }

            Complete();
        }
    }
}
