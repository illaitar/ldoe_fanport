// PORTED_CLASS: Models.Requirements.NotRequirement
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Requirements
{
    public class NotRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af88b4
        public ISyncRequirement Requirement { get; }

        // PORTED_RVA: 0x8ad3110
        public NotRequirement(IDescriptionReader reader)
            : base(reader)
        {
            Requirement = reader.GetNode("requirement").Build<ISyncRequirement>();
        }

        // PORTED_RVA: 0x8af88bc
        public override bool Check(IEntityContext context)
        {
            return !Requirement.Check(context);
        }
    }
}
