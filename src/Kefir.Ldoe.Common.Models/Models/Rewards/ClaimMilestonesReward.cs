// PORTED_CLASS: Models.Rewards.ClaimMilestonesReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Resource;
using Models.Resources;
using Models.RewardResult;

namespace Models.Rewards
{
    public class ClaimMilestonesReward : SyncReward
    {
        private readonly string _progressResourceId;
        private readonly string _currencyResourceId;

        // PORTED_RVA: 0x8ad6428
        public ClaimMilestonesReward(IDescriptionReader reader)
            : base(reader)
        {
            _progressResourceId = reader.GetNode("progress").AsString();
            _currencyResourceId = reader.GetNode("currency").AsString();
        }

        // PORTED_RVA: 0x8aed88c
        public override IRewardResult Award(IEntityContext context)
        {
            ICollectionModel<IResource> resources = context.Entity.Get<ICollectionModel<IResource>>("resources");
            if (!resources.TryGetValue(_progressResourceId, out IResource progressResource) || !(progressResource is MilestonesResource milestonesResource))
            {
                context.Entity.Context.Loggers.Get("ClaimMilestonesReward").Warning("Resource '" + _progressResourceId + "' is not exist or is not scheduled_milestones");
                return EmptyRewardResult.Successul;
            }
            if (!resources.TryGetValue(_currencyResourceId, out IResource currencyResource))
            {
                context.Entity.Context.Loggers.Get("ClaimMilestonesReward").Warning("Resource '" + _currencyResourceId + "' is not exist");
                return EmptyRewardResult.Successul;
            }
            long claimed = milestonesResource.ClaimReached();
            if (claimed > 0)
            {
                currencyResource.Amount += claimed;
            }
            return EmptyRewardResult.Successul;
        }
    }
}
