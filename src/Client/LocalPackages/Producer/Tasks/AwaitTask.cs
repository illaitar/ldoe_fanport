// PORTED_CLASS: LocalPackages.Producer.Tasks.AwaitTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class AwaitTask : ProducerTask<AwaitTaskDescription>
    {
        private int? _computedInDegree;

        // PORTED_RVA: 0x4792384
        public AwaitTask(AwaitTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x47923e4
        public override void IncrementArrival()
        {
            base.IncrementArrival();
        }

        // PORTED_RVA: 0x47923ec
        internal override void OnGraphCompiled(CompiledProducerGraph graph, int nodeIndex)
        {
            _computedInDegree = graph.GetInDegree(nodeIndex);
        }

        // PORTED_RVA: 0x4792470
        public override bool TryStart()
        {
            if (Description.Mode != AwaitMode.Any)
            {
                int threshold = GetEffectiveThreshold();
                _ = LogsTrace;
                if (ArrivalCount < threshold)
                {
                    if (TaskState == ProducerTaskState.Pending)
                    {
                        SetState(ProducerTaskState.Blocked);
                    }

                    return false;
                }
            }

            return base.TryStart();
        }

        // PORTED_RVA: 0x47925e4
        public override string GetRuntimeDisplayValue()
        {
            if (Description.Mode == AwaitMode.Any)
            {
                return string.Format("Режим Any, пришло: {0}", ArrivalCount);
            }

            return string.Format("Пришло: {0} / {1}", ArrivalCount, GetEffectiveThreshold());
        }

        // PORTED_RVA: 0x4792548
        private int GetEffectiveThreshold()
        {
            if (!Description.HasExplicitExpectedCount && _computedInDegree.HasValue)
            {
                return _computedInDegree.Value;
            }

            return Description.ExpectedCount;
        }

        // PORTED_RVA: 0x47926f8
        protected override void OnStart()
        {
        }
    }
}
