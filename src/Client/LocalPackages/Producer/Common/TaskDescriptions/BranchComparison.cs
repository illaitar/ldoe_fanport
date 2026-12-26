// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.BranchComparison
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public static class BranchComparison
    {
        // PORTED_RVA: 0x44e10b8
        public static bool IsOrdering(BranchOperator op)
        {
            return (uint)(op - 2) < 4u;
        }

        // PORTED_RVA: 0x44e10c8
        public static bool Compare(int a, int b, BranchOperator op)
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

        // PORTED_RVA: 0x44e114c
        public static bool Compare(float a, float b, BranchOperator op)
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

        // PORTED_RVA: 0x44e12ac
        public static bool Compare(string a, string b, BranchOperator op)
        {
            switch (op)
            {
                case BranchOperator.Equals:
                    return string.Equals(a, b);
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

        // PORTED_RVA: 0x44e1354
        public static bool Compare(bool a, bool b, BranchOperator op)
        {
            if (op == BranchOperator.Equals)
            {
                return a == b;
            }

            if (op == BranchOperator.NotEquals)
            {
                return a != b;
            }

            return false;
        }
    }
}
