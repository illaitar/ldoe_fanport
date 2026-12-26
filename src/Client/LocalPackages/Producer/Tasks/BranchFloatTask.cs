// PORTED_CLASS: LocalPackages.Producer.Tasks.BranchFloatTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public sealed class BranchFloatTask : BranchTask<BranchFloatDescription, float>
    {
        // PORTED_RVA: 0x4792770
        public BranchFloatTask(BranchFloatDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x47927d0
        protected override bool Compare(float a, float b, BranchOperator op)
        {
            switch (op)
            {
                case BranchOperator.Equals:
                    return Mathf.Approximately(a, b);
                case BranchOperator.NotEquals:
                    return !Mathf.Approximately(a, b);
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
