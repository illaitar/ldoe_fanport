// PORTED_CLASS: LocalPackages.Producer.Tasks.BranchBoolTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class BranchBoolTask : BranchTask<BranchBoolDescription, bool>
    {
        // PORTED_RVA: 0x4792850
        public BranchBoolTask(BranchBoolDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x47928b0
        protected override bool Compare(bool a, bool b, BranchOperator op)
        {
            switch (op)
            {
                case BranchOperator.Equals:
                    return a == b;
                case BranchOperator.NotEquals:
                    return a != b;
                default:
                    return false;
            }
        }
    }
}
