// PORTED_CLASS: LdoeClient.Models.QuickRatings.QuickRatingParticipantModel
using System;
using System.Collections.Generic;
using Models.Model.QuickRatingItem;

namespace LdoeClient.Models.QuickRatings
{
    public class QuickRatingParticipantModel : IQuickRatingParticipantModel
    {
        private readonly IQuickRatingItem _quickRatingItem;
        private readonly QuickRatingPlacementsModel _placements;
        private readonly QuickRatingRewardsModel _rewards;
        private readonly Func<string> _playerId;
        private int _place;

        // PORTED_RVA: 0x8972b2c
        public event Action PlaceChanged;

        // PORTED_RVA: 0x8972c64
        public event Action ScoreChanged;

        // PORTED_RVA: 0x89733d0
        public int Place => _place;

        // PORTED_RVA: 0x89733d8
        public string TagName => _quickRatingItem.TagName;

        // PORTED_RVA: 0x897347c
        public long TagIndex => _quickRatingItem.TagIndex;

        // PORTED_RVA: 0x8973520
        public int Score => _quickRatingItem.Score;

        // PORTED_RVA: 0x89735c4
        public bool IsPlayer => _playerId() == _quickRatingItem.Id;

        // PORTED_RVA: 0x8973690
        public IEnumerable<IQuickRatingRewardModel> Rewards => _rewards.GetRewards(_place);

        // PORTED_RVA: 0x8972d9c
        public QuickRatingParticipantModel(IQuickRatingItem quickRatingItem, QuickRatingPlacementsModel placements, Func<string> playerId, QuickRatingRewardsModel rewards)
        {
            _quickRatingItem = quickRatingItem;
            _placements = placements;
            _playerId = playerId;
            _rewards = rewards;
        }

        // PORTED_RVA: 0x8972e10
        private void OnScoreChanged(IQuickRatingItem model, int oldvalue, int newvalue)
        {
            _placements.RequestRecalculate();
            ScoreChanged?.Invoke();
        }

        // PORTED_RVA: 0x8972e50
        private void OnPlaceRecalculated()
        {
            _place = _placements.GetPlace(_quickRatingItem);
            PlaceChanged?.Invoke();
        }

        // PORTED_RVA: 0x8973004
        public void AddListener()
        {
            _quickRatingItem.ScoreChanged += OnScoreChanged;
            _placements.PlacesRecalculated += OnPlaceRecalculated;
        }

        // PORTED_RVA: 0x89731e8
        public void RemoveListeners()
        {
            _quickRatingItem.ScoreChanged -= OnScoreChanged;
            _placements.PlacesRecalculated -= OnPlaceRecalculated;
        }
    }
}
