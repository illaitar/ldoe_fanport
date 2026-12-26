// PORTED_CLASS: LdoeClient.Models.QuickRatings.QuickRatingRewardsModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Ecs.Resource;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.DescriptionCounter;
using Models.Model.Furniture;
using Models.Model.QuickRatingGroup;
using Models.Model.QuickTournamentReward;
using Models.Model.RewardsBox;

namespace LdoeClient.Models.QuickRatings
{
    public class QuickRatingRewardsModel
    {
        private readonly IQuickRatingGroup _quickRating;
        private readonly IQuickRatingGroupEntity _quickRatingEntity;
        private readonly IFurniture _furniture;
        private readonly IField<bool> _isActiveField;
        private readonly QuickRatingTierModel _ratingTierModel;
        private readonly Dictionary<int, IEnumerable<IQuickRatingRewardModel>> _rewards;

        // PORTED_RVA: 0x8975c78
        private int ParticipantsCount => _quickRating.HasResults ? _quickRating.ResultItems.Count : _quickRatingEntity.QuickRatingItems.Count;

        // PORTED_RVA: 0x8970bc8
        public QuickRatingRewardsModel(IQuickRatingGroup quickRating, IQuickRatingGroupEntity quickRatingEntity, IFurniture furniture, QuickRatingTierModel ratingTierModel, IField<bool> isActiveField)
        {
            _quickRating = quickRating;
            _quickRatingEntity = quickRatingEntity;
            _furniture = furniture;
            _ratingTierModel = ratingTierModel;
            _isActiveField = isActiveField;
            _rewards = new Dictionary<int, IEnumerable<IQuickRatingRewardModel>>();
        }

        // PORTED_RVA: 0x8974d7c
        private void OnActiveChanged(string entityId, bool oldValue, bool newValue)
        {
            if (!oldValue && newValue)
            {
                RecalculateRewards();
            }
        }

        // PORTED_RVA: 0x8974d8c
        private void RecalculateRewards()
        {
            _rewards.Clear();
            IListCollection<IQuickTournamentRewardDescription> rewards = _quickRating.Tournament.GetTierReward(_ratingTierModel.Tier.Id).Rewards;
            for (int i = 0; i < rewards.Count; i++)
            {
                List<IQuickRatingRewardModel> list = new List<IQuickRatingRewardModel>();
                IQuickTournamentRewardDescription reward = rewards[i];
                foreach (IDescriptionCounter<IResourceDescription> resource in reward.Resources)
                {
                    list.Add(new QuickRatingRewardModel(resource.Description, resource.Count));
                }

                foreach (IDescriptionCounter<IRewardsBoxDescription> rewardsBox in reward.RewardsBoxes)
                {
                    list.Add(new QuickRatingRewardModel(rewardsBox.Description, rewardsBox.Count));
                }

                if (reward.Furniture != null && !_furniture.CheckLimitReached(reward.Furniture))
                {
                    list.Add(new QuickRatingRewardModel(reward.Furniture));
                }

                _rewards.Add(i, list);
            }
        }

        // PORTED_RVA: 0x89736ac
        public IEnumerable<IQuickRatingRewardModel> GetRewards(int place)
        {
            int participantsCount = ParticipantsCount;
            int rewardPlace = place;
            if (participantsCount != _rewards.Count && (int)Math.Ceiling((double)participantsCount / 2.0) <= place)
            {
                rewardPlace = place - participantsCount + _rewards.Count;
            }

            List<IQuickRatingRewardModel> list = new List<IQuickRatingRewardModel>();
            list.AddRange(_rewards[rewardPlace]);
            if (place <= _ratingTierModel.Tier.MinPlace)
            {
                list.Add(new QuickRatingRewardModel(_ratingTierModel.NextTier));
            }

            return list;
        }

        // PORTED_RVA: 0x89719b8
        public void AddListeners()
        {
            _isActiveField.ValueChanged += OnActiveChanged;
        }

        // PORTED_RVA: 0x8972228
        public void RemoveListeners()
        {
            _isActiveField.ValueChanged -= OnActiveChanged;
        }
    }
}
