// PORTED_CLASS: LocalPackages.Producer.Tasks.GroupClearedWatcherTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class GroupClearedWatcherTask : ProducerTask<GroupClearedWatcherTaskDescription>
    {
        private bool _flowDrained;

        // PORTED_RVA: 0x479a494
        public override bool IsInstant => false;

        // PORTED_RVA: 0x479a49c
        public override bool NeedsTick => true;

        // PORTED_RVA: 0x479a4a4
        public bool IsFlowDrained => TaskState == ProducerTaskState.Running && RuntimeProducer != null && !RuntimeProducer.HasWatchedWork(this);

        // PORTED_RVA: 0x479a434
        public GroupClearedWatcherTask(GroupClearedWatcherTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x479a4e0
        protected override void OnStart()
        {
            _flowDrained = false;
        }

        // PORTED_RVA: 0x479a4e8
        protected override void OnReset()
        {
            _flowDrained = false;
        }

        // PORTED_RVA: 0x479a4f0
        protected override bool CanComplete() => false;

        // PORTED_RVA: 0x479a4f8
        protected override void OnUpdate()
        {
            if (RuntimeProducer == null)
            {
                return;
            }

            if (RuntimeProducer.HasWatchedWork(this))
            {
                _flowDrained = false;
                return;
            }

            _flowDrained = true;
            if (AliveCount() == 0)
            {
                Complete(GroupClearedWatcherTaskDescription.ClearedFlowPort);
            }
        }

        // PORTED_RVA: 0x479a59c
        private int AliveCount()
        {
            if (RuntimeProducer == null)
            {
                return 0;
            }

            string group = Description.WatchAll ? null : (Description.Group ?? string.Empty);
            return RuntimeProducer.AliveCountWatchedBy(this, group);
        }

        // PORTED_RVA: 0x479a650
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            return _flowDrained ? string.Format("Живых: {0}", AliveCount()) : "Поток ещё работает";
        }
    }
}
