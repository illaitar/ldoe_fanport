// PORTED_CLASS: Models.Requirements.FalseRequirement
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Requirements
{
    public class FalseRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8ad2c60
        public FalseRequirement(IDescriptionReader reader)
            : base(reader)
        {
        }

        // PORTED_RVA: 0x8af78c4
        public override bool Check(IEntityContext context)
        {
            return false;
        }
    }
}
