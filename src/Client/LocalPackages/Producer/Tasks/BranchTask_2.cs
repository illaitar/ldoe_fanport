// PORTED_CLASS: LocalPackages.Producer.Tasks.BranchTask`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public abstract class BranchTask<TDescription, T> : ProducerTask<TDescription>
        where TDescription : BranchTaskDescription<T>
    {
        // PORTED_RVA: 0x80d998c
        public override bool IsInstant => true;

        // PORTED_RVA: 0x80d997c
        protected BranchTask(TDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        protected abstract bool Compare(T a, T b, BranchOperator op);

        // PORTED_RVA: 0x80d9994
        protected override void OnStart()
        {
            bool result = Evaluate();
            FlowPort port = result
                ? BranchTaskDescription<T>.TrueFlowPort
                : BranchTaskDescription<T>.FalseFlowPort;
            _ = LogsTrace;
            Complete(port);
        }

        // PORTED_RVA: 0x80d9aa8
        private bool Evaluate()
        {
            BranchOperator op = Description.@operator;
            if (op == BranchOperator.NotExists)
            {
                return !Description.value.HasResolvedValue(Values);
            }

            if (op == BranchOperator.Exists)
            {
                return Description.value.HasResolvedValue(Values);
            }

            T a = Description.value.Read(Values);
            T b = Description.compareValue.Read(Values);
            return Compare(a, b, op);
        }
    }
}
