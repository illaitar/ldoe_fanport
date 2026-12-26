// PORTED_CLASS: LocalPackages.Producer.Tasks.BranchStringTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class BranchStringTask : BranchTask<BranchStringDescription, string>
    {
        // PORTED_RVA: 0x47927dc
        public BranchStringTask(BranchStringDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x479283c
        protected override bool Compare(string a, string b, BranchOperator op)
        {
            switch (op)
            {
                case BranchOperator.Equals:
                    return a == b;
                case BranchOperator.NotEquals:
                    return !string.Equals(a, b);
                case BranchOperator.GreaterThan:
                    return string.CompareOrdinal(a, b) > 0;
                case BranchOperator.LessThan:
                    return string.CompareOrdinal(a, b) < 0;
                case BranchOperator.GreaterOrEqual:
                    return string.CompareOrdinal(a, b) >= 0;
                case BranchOperator.LessOrEqual:
                    return string.CompareOrdinal(a, b) <= 0;
                default:
                    return false;
            }
        }
    }
}
