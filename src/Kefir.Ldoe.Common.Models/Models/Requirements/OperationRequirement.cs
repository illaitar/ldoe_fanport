// PORTED_CLASS: Models.Requirements.OperationRequirement
using System;
using Framework.Legacy.Core.DescriptionReader;
using Models.Amounts;
using Models.Rewards;

namespace Models.Requirements
{
    public class OperationRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af8970
        public ISyncAmount First { get; }

        // PORTED_RVA: 0x8af8978
        public ISyncAmount Second { get; }

        // PORTED_RVA: 0x8af8980
        public string Operation { get; }

        // PORTED_RVA: 0x8ad3650
        public OperationRequirement(IDescriptionReader reader)
            : base(reader)
        {
            First = reader.GetNode("first").Build<ISyncAmount>();
            Second = reader.GetNode("second").Build<ISyncAmount>();
            Operation = reader.GetNode("operation").AsString();
        }

        // PORTED_RVA: 0x8af8988
        public override bool Check(IEntityContext context)
        {
            return DoOperation(First.Get(context), Second.Get(context));
        }

        // PORTED_RVA: 0x8af8ab8
        private bool DoOperation(float first, float second)
        {
            if (Operation == "=")
            {
                return Math.Abs(first - second) < 0.001f;
            }
            if (Operation == ">")
            {
                return first > second;
            }
            if (Operation == ">=")
            {
                return first >= second;
            }
            if (Operation == "<")
            {
                return first < second;
            }
            if (Operation == "<=")
            {
                return first <= second;
            }
            return false;
        }
    }
}
