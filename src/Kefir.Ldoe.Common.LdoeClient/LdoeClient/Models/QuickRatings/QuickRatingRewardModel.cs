// PORTED_CLASS: LdoeClient.Models.QuickRatings.QuickRatingRewardModel
using Framework.Legacy.Ecs.Resource;
using Models.Model.FurnitureDescription;
using Models.Model.QuickRatingTier;
using Models.Model.RewardsBox;

namespace LdoeClient.Models.QuickRatings
{
    public class QuickRatingRewardModel : IQuickRatingRewardModel
    {
        private readonly object _reward;

        // PORTED_RVA: 0x8974d6c
        public int Count { get; }

        // PORTED_RVA: 0x8974d74
        public QuickRatingRewardType RewardType { get; }

        // PORTED_RVA: 0x8974c6c
        public QuickRatingRewardModel(IQuickRatingTierDescription reward)
        {
            _reward = reward;
            Count = 1;
            RewardType = QuickRatingRewardType.NextTournamentTier;
        }

        // PORTED_RVA: 0x8974cac
        public QuickRatingRewardModel(IResourceDescription reward, int count)
        {
            _reward = reward;
            Count = count;
            RewardType = QuickRatingRewardType.Resource;
        }

        // PORTED_RVA: 0x8974cec
        public QuickRatingRewardModel(IRewardsBoxDescription reward, int count)
        {
            _reward = reward;
            Count = count;
            RewardType = QuickRatingRewardType.RewardsBox;
        }

        // PORTED_RVA: 0x8974d2c
        public QuickRatingRewardModel(IFurnitureDescription reward)
        {
            _reward = reward;
            Count = 1;
            RewardType = QuickRatingRewardType.Furniture;
        }

        // PORTED_RVA: 0x680166c
        public T GetReward<T>()
        {
            return (T)_reward;
        }
    }
}
