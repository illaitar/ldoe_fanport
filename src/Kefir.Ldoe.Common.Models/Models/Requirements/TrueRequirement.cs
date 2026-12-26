// PORTED_CLASS: Models.Requirements.TrueRequirement
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Requirements
{
    public class TrueRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8ad2bac
        public TrueRequirement(IDescriptionReader reader)
            : base(reader)
        {
        }

        // PORTED_RVA: 0x8af9b98
        public TrueRequirement()
            : base("true")
        {
        }

        // PORTED_RVA: 0x8af9bf8
        public override bool Check(IEntityContext context)
        {
            return true;
        }
    }
}
