// PORTED_CLASS: Models.Requirements.ResourceRequirement
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Resource;
using Models.Amounts;
using Models.Rewards;

namespace Models.Requirements
{
    public class ResourceRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af9398
        public string ResourceId { get; }

        // PORTED_RVA: 0x8af93a0
        public ISyncAmount Amount { get; }

        // PORTED_RVA: 0x8ad2e5c
        public ResourceRequirement(IDescriptionReader reader)
            : base(reader)
        {
            ResourceId = reader.GetNode("resource").AsString();
            Amount = reader.GetNode("amount").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8af93a8
        public override bool Check(IEntityContext context)
        {
            IResource resource = context.Entity.Get<ICollectionModel<IResource>>("resources")[ResourceId];
            return resource.Amount >= Amount.Get(context);
        }
    }
}
