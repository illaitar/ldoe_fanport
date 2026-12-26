// PORTED_CLASS: Models.Requirements.ExternalRequirement
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Requirements
{
    public class ExternalRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af74e4
        public string RequirementId { get; }

        // PORTED_RVA: 0x8ad2cbc
        public ExternalRequirement(IDescriptionReader reader)
            : base(reader)
        {
            RequirementId = reader.GetNode("id").AsString();
        }

        // PORTED_RVA: 0x8af74ec
        public ExternalRequirement(string requirementId)
            : base("external")
        {
            RequirementId = requirementId;
        }

        // PORTED_RVA: 0x8af758c
        public override bool Check(IEntityContext context)
        {
            return context.Entity.Context.References.Get<ISyncRequirement>("requirements")[RequirementId].Check(context);
        }
    }
}
