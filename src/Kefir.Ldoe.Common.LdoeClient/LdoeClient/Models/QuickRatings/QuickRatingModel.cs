// PORTED_CLASS: LdoeClient.Models.QuickRatings.QuickRatingModel
using System;
using Framework.Legacy.Core.References;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Chat.ServerModels;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Fields.QuickRating;
using Models.Entities;
using Models.Model.QuickRatingGroup;
using Models.Model.QuickTournament;

namespace LdoeClient.Models.QuickRatings
{
    public class QuickRatingModel : IQuickRatingModel
    {
        private readonly QuickRatingTierModel _quickRatingTierModel;
        private readonly QuickRatingParticipantsModel _participants;
        private readonly QuickRatingParticipantsModel _resultParticipants;
        private readonly QuickRatingLocalPlayerModel _localPlayerModel;
        private readonly IPredictionUpdater<IUserEntity> _userUpdater;
        private readonly IPredictedField<bool> _isActiveField;
        private readonly IField<long> _endTsField;
        private readonly IField<bool> _hasResultsField;
        private readonly BaseLongTsModel _endTsModel;
        private readonly ChatMessagesModel _chatModel;
        private readonly QuickRatingRewardsModel _rewards;
        private string _playerId;
        private QuickRatingMessageMode _quickRatingMessageMode;

        // PORTED_RVA: 0x896fb38
        public event Action PlayStageStarted;

        // PORTED_RVA: 0x896fc70
        public event Action PlayStageFinished;

        // PORTED_RVA: 0x896fda8
        public event Action TournamentFinished;

        // PORTED_RVA: 0x896fee0
        public event Action ResultsAppeared;

        // PORTED_RVA: 0x8970018
        public event Action MessageViewed;

        // PORTED_RVA: 0x897231c
        public IQuickTournamentDescription Description => _userUpdater.Entity.QuickRatingGroup.Tournament;

        // PORTED_RVA: 0x89724b0
        public IQuickRatingTierModel TierModel => _quickRatingTierModel;

        // PORTED_RVA: 0x89724b8
        public long TournamentEndTs => _userUpdater.Entity.QuickRatingGroup.EndTs;

        // PORTED_RVA: 0x897264c
        public long TournamentRemainingTime => _userUpdater.Entity.QuickRatingGroup.RemainingTime;

        // PORTED_RVA: 0x89727e0
        public IField<bool> IsTournamentActive => _isActiveField;

        // PORTED_RVA: 0x89727e8
        public bool IsPlayStage => _userUpdater.Entity.QuickRatingGroup.IsPlayTime;

        // PORTED_RVA: 0x897297c
        public QuickRatingMessageMode QuickRatingMessageMode => _quickRatingMessageMode;

        // PORTED_RVA: 0x8972984
        public bool HasResults => _hasResultsField.Value;

        // PORTED_RVA: 0x8972a28
        public IQuickRatingParticipantsModel Participants => _participants;

        // PORTED_RVA: 0x8972a30
        public IQuickRatingParticipantsModel ResultParticipants => _resultParticipants;

        // PORTED_RVA: 0x8972a38
        public IQuickRatingLocalPlayerModel LocalPlayerModel => _localPlayerModel;

        // PORTED_RVA: 0x8972a40
        public IChatMessagesModel ChatModel => _chatModel;

        // PORTED_RVA: 0x8970150
        public QuickRatingModel(IUpdater<IQuickRatingGroupEntity> ratingUpdater, IReferences references, IPredictionUpdater<IUserEntity> userUpdater)
        {
            _userUpdater = userUpdater;
            IQuickRatingGroup quickRatingGroup = _userUpdater.Entity.QuickRatingGroup;
            _isActiveField = new QuickRatingIsActiveField(_userUpdater);
            _quickRatingTierModel = new QuickRatingTierModel(_userUpdater, references);
            _rewards = new QuickRatingRewardsModel(quickRatingGroup, ratingUpdater.Entity, userUpdater.Entity.Furniture, _quickRatingTierModel, _isActiveField);
            _participants = new QuickRatingParticipantsModel(ratingUpdater, ratingUpdater.Entity.QuickRatingItems, () => _playerId, _rewards);
            _resultParticipants = new QuickRatingParticipantsModel(userUpdater, quickRatingGroup.ResultItems, () => Convert.ToString(quickRatingGroup.Place), _rewards);
            _localPlayerModel = new QuickRatingLocalPlayerModel(ratingUpdater, _userUpdater.Entity.QuickRatingGroup, _participants);
            _endTsField = new QuickRatingPlayStageEndTsField(_userUpdater);
            _endTsModel = new LongTsModel(_endTsField, ratingUpdater.Entity.Context.Timers);
            _hasResultsField = new QuickRatingTournamentHasResultsField(_userUpdater);
            _chatModel = new ChatMessagesModel(ratingUpdater.Entity.ChatMessages);
        }

        // PORTED_RVA: 0x8970dd8
        public void From(string playerId)
        {
            _playerId = playerId;
        }

        // PORTED_RVA: 0x8970de0
        public void RecalculateResultPlaces()
        {
            _resultParticipants.RecalculatePlaces();
        }

        // PORTED_RVA: 0x8970e14
        private void OnPlayStageFinished()
        {
            _quickRatingMessageMode = QuickRatingMessageMode.PlayStageFinish;
            PlayStageFinished?.Invoke();
        }

        // PORTED_RVA: 0x8970e38
        private void OnActiveChanged(string entityid, bool oldvalue, bool newvalue)
        {
            if (_isActiveField.Value)
            {
                _quickRatingMessageMode = QuickRatingMessageMode.PlayStageStart;
                PlayStageStarted?.Invoke();
            }
            else
            {
                TournamentFinished?.Invoke();
            }
        }

        // PORTED_RVA: 0x8970f14
        private void OnResultsChanged(string entityid, bool oldvalue, bool newvalue)
        {
            if (_hasResultsField.Value)
            {
                ResultsAppeared?.Invoke();
                _endTsModel.ExternalCallElapsed();
            }
        }

        // PORTED_RVA: 0x8970ff8
        public void FinishTournament()
        {
            _isActiveField.Predict(false);
            _userUpdater.CompletePrediction();
        }

        // PORTED_RVA: 0x8971114
        public void ClearPrediction()
        {
            _isActiveField.ClearPrediction();
            _userUpdater.CompletePrediction();
        }

        // PORTED_RVA: 0x8971230
        public void MarkMessageAsViewed()
        {
            _quickRatingMessageMode = QuickRatingMessageMode.Inactive;
            MessageViewed?.Invoke();
        }

        // PORTED_RVA: 0x8971250
        public void AddListeners()
        {
            _isActiveField.AddListener();
            _endTsField.AddListener();
            _endTsModel.AddListeners();
            _participants.AddListeners();
            _localPlayerModel.AddListener();
            _hasResultsField.AddListener();
            _resultParticipants.AddListeners();
            _rewards.AddListeners();
            _endTsModel.Elapsed += OnPlayStageFinished;
            _isActiveField.ValueChanged += OnActiveChanged;
            _hasResultsField.ValueChanged += OnResultsChanged;
        }

        // PORTED_RVA: 0x8971aa8
        public void RemoveListeners()
        {
            _isActiveField.RemoveListener();
            _endTsField.RemoveListener();
            _endTsModel.RemoveListeners();
            _participants.RemoveListeners();
            _localPlayerModel.RemoveListener();
            _hasResultsField.RemoveListener();
            _resultParticipants.RemoveListeners();
            _rewards.RemoveListeners();
            _endTsModel.Elapsed -= OnPlayStageFinished;
            _isActiveField.ValueChanged -= OnActiveChanged;
            _hasResultsField.ValueChanged -= OnResultsChanged;
        }
    }
}
