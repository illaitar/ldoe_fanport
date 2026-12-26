// PORTED_CLASS: Models.Prices.ResourcePrice
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Resource;
using Models.Amounts;
using Models.Rewards;

namespace Models.Prices
{
    public class ResourcePrice : SyncPriceDescription
    {
        // PORTED_RVA: 0x8b0b3ac
        public string ResourceId { get; }

        // PORTED_RVA: 0x8b0b3b4
        public ISyncAmount Amount { get; }

        // PORTED_RVA: 0x8b0b3bc
        public ResourcePrice(IDescriptionReader reader)
            : base(reader)
        {
            ResourceId = reader.GetNode("resource").AsString();
            Amount = reader.GetNode("amount").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8b0b618
        public ResourcePrice(string resourceId, long amount)
        {
            ResourceId = resourceId;
            Amount = new PrimitiveAmount(amount);
        }

        // PORTED_RVA: 0x8b0b6bc
        public override bool Check(IEntityContext context)
        {
            if (!context.Entity.Get<ICollectionModel<IResource>>("resources").TryGetValue(ResourceId, out IResource resource))
            {
                return false;
            }
            return resource.Amount >= Amount.Get(context);
        }

        // PORTED_RVA: 0x8b0b9ac
        public override void Pay(IEntityContext context)
        {
            IResource resource = context.Entity.Get<ICollectionModel<IResource>>("resources")[ResourceId];
            resource.Amount -= (int)Amount.Get(context);
        }
    }
}
