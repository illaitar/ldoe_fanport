// PORTED_CLASS: Models.Amounts.RequirementMultyAmount
using System.Collections.Generic;
using Framework.Legacy.Core.DescriptionReader;
using Models.Extensions;
using Models.Rewards;

namespace Models.Amounts
{
    public class RequirementMultyAmount : SyncAmount
    {
        private readonly IReadOnlyCollection<RequirementAmount> Amounts;

        // PORTED_RVA: 0x8b0892c
        public RequirementMultyAmount(IDescriptionReader reader)
            : base(reader)
        {
            Amounts = reader.GetNode("amounts").BuildArrayConcreteType<ISyncAmount, RequirementAmount>();
        }

        // PORTED_RVA: 0x8b08a2c
        public override float Get(IEntityContext context)
        {
            foreach (RequirementAmount amount in Amounts)
            {
                if (amount.Requirement.Check(context))
                {
                    return amount.Get(context);
                }
            }
            return 0f;
        }
    }
}
