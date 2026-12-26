// PORTED_CLASS: Models.Requirements.OrRequirement
using System.Linq;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Requirements
{
    public class OrRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af8c24
        public IReadOnlyCollection<ISyncRequirement> Requirements { get; }

        // PORTED_RVA: 0x8ad3490
        public OrRequirement(IDescriptionReader reader)
            : base(reader)
        {
            Requirements = reader.GetNode("requirements").BuildArray<ISyncRequirement>();
        }

        // PORTED_RVA: 0x8af8c2c
        // PORTED_RVA: 0x8af8d14
        // PORTED_RVA: 0x8af8d1c
        public override bool Check(IEntityContext context)
        {
            return Requirements.Any(t => t.Check(context));
        }
    }
}
