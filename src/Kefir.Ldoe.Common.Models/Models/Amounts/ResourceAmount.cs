// PORTED_CLASS: Models.Amounts.ResourceAmount
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Resource;
using Models.Rewards;

namespace Models.Amounts
{
    public class ResourceAmount : SyncAmount
    {
        private readonly string _resourceId;

        // PORTED_RVA: 0x8b08d94
        public ResourceAmount(IDescriptionReader reader)
            : base(reader)
        {
            _resourceId = reader.GetNode("resource").AsString();
        }

        // PORTED_RVA: 0x8b08edc
        public override float Get(IEntityContext context)
        {
            return context.Entity.Get<ICollectionModel<IResource>>("resources")[_resourceId].Amount;
        }
    }
}
