// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SelectorCase
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public sealed class SelectorCase
    {
        public const string PortKey = "port";
        public const string KeyKey = "key";
        public const string ValueKey = "value";
        public const string OperatorKey = "operator";

        // PORTED_RVA: 0x461bf80
        public string Port { get; }

        // PORTED_RVA: 0x461bf88
        public string Key { get; }

        // PORTED_RVA: 0x461bf90
        public object Value { get; }

        // PORTED_RVA: 0x461bf98
        public BranchOperator Operator { get; }

        // PORTED_RVA: 0x461bfa0
        public string OperatorToken { get; }

        // PORTED_RVA: 0x461bfa8
        public bool HasKnownOperator { get; }

        // PORTED_RVA: 0x461bfb0
        public FlowPort FlowPort { get; }

        // PORTED_RVA: 0x461bfb8
        public SelectorCase(IDictionary<string, object> data)
        {
            Port = data.GetString(PortKey, string.Empty).Trim().ToLowerInvariant();
            Key = data.GetString(KeyKey, string.Empty);
            Value = Normalize(data.TryGetValue(ValueKey, out object rawValue) ? rawValue : null);
            OperatorToken = data.GetString(OperatorKey, "equals");
            HasKnownOperator = ProducerTaskDescription.TryParseEnum<BranchOperator>(OperatorToken, out BranchOperator parsedOp);
            Operator = HasKnownOperator ? parsedOp : BranchOperator.Equals;
            FlowPort = new FlowPort(Port);
        }

        // PORTED_RVA: 0x461c244
        private static object Normalize(object value)
        {
            if (value == null)
            {
                return null;
            }

            if (value is long l)
            {
                return l == (int)l ? (object)(int)l : value;
            }

            if (value is double d)
            {
                return (float)d;
            }

            return value;
        }

        // PORTED_RVA: 0x461c2d0
        public bool Matches(object current)
        {
            if (current is bool cb && Value is bool vb)
            {
                return BranchComparison.Compare(cb, vb, Operator);
            }

            if (current is int ci && Value is int vi)
            {
                return BranchComparison.Compare(ci, vi, Operator);
            }

            if (TryGetNumber(current, out float cf) && TryGetNumber(Value, out float vf))
            {
                return BranchComparison.Compare(cf, vf, Operator);
            }

            if (current is string cs && Value is string vs)
            {
                return BranchComparison.Compare(cs, vs, Operator);
            }

            return Operator == BranchOperator.NotEquals;
        }

        // PORTED_RVA: 0x461c454
        private static bool TryGetNumber(object value, out float number)
        {
            if (value is int i)
            {
                number = i;
                return true;
            }

            if (value is float f)
            {
                number = f;
                return true;
            }

            number = 0f;
            return false;
        }

        // PORTED_RVA: 0x461c4b8
        public static bool IsSupportedType(object declared)
        {
            return declared is bool || declared is int || declared is float || declared is string;
        }

        // PORTED_RVA: 0x461c500
        public static bool SupportsOperator(object declared, BranchOperator op)
        {
            if (op == BranchOperator.Equals || op == BranchOperator.NotEquals)
            {
                return IsSupportedType(declared);
            }

            if (BranchComparison.IsOrdering(op))
            {
                return declared is int || declared is float;
            }

            return false;
        }

        // PORTED_RVA: 0x461c5a8
        public bool FitsType(object declared)
        {
            if (declared is bool)
            {
                return Value is bool;
            }

            if (declared is int)
            {
                return Value is int;
            }

            if (declared is float)
            {
                return Value is float || Value is int;
            }

            if (declared is string)
            {
                return Value is string;
            }

            return false;
        }
    }
}
