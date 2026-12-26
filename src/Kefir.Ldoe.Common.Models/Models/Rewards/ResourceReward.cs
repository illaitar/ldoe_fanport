// PORTED_CLASS: Models.Rewards.ResourceReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Resource;
using Models.Amounts;
using Models.RewardResult;

namespace Models.Rewards
{
    public class ResourceReward : SyncReward
    {
        // PORTED_RVA: 0x8af0dfc
        public string ResourceId { get; }

        // PORTED_RVA: 0x8af0e04
        public ISyncAmount Amount { get; }

        // PORTED_RVA: 0x8ad6174
        public ResourceReward(IDescriptionReader reader)
            : base(reader)
        {
            ResourceId = reader.GetNode("resource").AsString();
            Amount = reader.GetNode("amount").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8af0e0c
        public ResourceReward(string resourceId, ISyncAmount amount)
            : base("resource")
        {
            ResourceId = resourceId;
            Amount = amount;
        }

        // PORTED_RVA: 0x8af0e9c
        public ResourceReward(string resourceId, int amount)
            : this(resourceId, new SingleAmount(amount))
        {
        }

        // PORTED_RVA: 0x8af0f10
        public override IRewardResult Award(IEntityContext context)
        {
            IResource resource = context.Entity.Get<ICollectionModel<IResource>>("resources")[ResourceId];
            resource.Amount += (long)Amount.Get(context);
            return EmptyRewardResult.Successul;
        }
    }
}
