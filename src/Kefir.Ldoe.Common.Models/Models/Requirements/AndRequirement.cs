// PORTED_CLASS: Models.Requirements.AndRequirement
using System.Linq;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Requirements
{
    public class AndRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af6ce8
        public IReadOnlyCollection<ISyncRequirement> Requirements { get; }

        // PORTED_RVA: 0x8ad32d0
        public AndRequirement(IDescriptionReader reader)
            : base(reader)
        {
            Requirements = reader.GetNode("requirements").BuildArray<ISyncRequirement>();
        }

        // PORTED_RVA: 0x8af6ea8
        // PORTED_RVA: 0x8af6f90
        // PORTED_RVA: 0x8af6f98
        public override bool Check(IEntityContext context)
        {
            return Requirements.All(t => t.Check(context));
        }
    }
}
