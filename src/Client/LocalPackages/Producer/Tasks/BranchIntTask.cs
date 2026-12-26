// PORTED_CLASS: LocalPackages.Producer.Tasks.BranchIntTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class BranchIntTask : BranchTask<BranchIntDescription, int>
    {
        // PORTED_RVA: 0x47926fc
        public BranchIntTask(BranchIntDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x479275c
        protected override bool Compare(int a, int b, BranchOperator op)
        {
            switch (op)
            {
                case BranchOperator.Equals:
                    return a == b;
                case BranchOperator.NotEquals:
                    return a != b;
                case BranchOperator.GreaterThan:
                    return a > b;
                case BranchOperator.LessThan:
                    return a < b;
                case BranchOperator.GreaterOrEqual:
                    return a >= b;
                case BranchOperator.LessOrEqual:
                    return a <= b;
                default:
                    return false;
            }
        }
    }
}
