// PORTED_CLASS: Models.Amounts.RequirementAmount
using Framework.Legacy.Core.DescriptionReader;
using Models.Requirements;
using Models.Rewards;

namespace Models.Amounts
{
    public class RequirementAmount : SyncAmount
    {
        // PORTED_RVA: 0x8b08420
        public ISyncRequirement Requirement { get; }

        // PORTED_RVA: 0x8b08428
        public ISyncAmount TrueAmount { get; }

        // PORTED_RVA: 0x8b08430
        public ISyncAmount FalseAmount { get; }

        // PORTED_RVA: 0x8b08438
        public RequirementAmount(IDescriptionReader reader)
            : base(reader)
        {
            Requirement = reader.TryGetNode("requirement").Build<ISyncRequirement>();
            TrueAmount = reader.TryGetNode("true_amount").Build<ISyncAmount>();
            FalseAmount = reader.TryGetNode("false_amount").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8b087c4
        public override float Get(IEntityContext context)
        {
            if (!Requirement.Check(context))
            {
                return FalseAmount.Get(context);
            }
            return TrueAmount.Get(context);
        }
    }
}
