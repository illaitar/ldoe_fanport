// PORTED_CLASS: LdoeClient.Models.QuickRatings.QuickRatingLocalPlayerModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.QuickRatingGroup;

namespace LdoeClient.Models.QuickRatings
{
    public class QuickRatingLocalPlayerModel : IQuickRatingLocalPlayerModel
    {
        private readonly IQuickRatingGroup _quickRatingGroup;
        private readonly IQuickRatingParticipantsModel _quickRatingParticipantsModel;
        private readonly IField<int> _scoreField;
        private IQuickRatingParticipantModel _player;

        // PORTED_RVA: 0x896e824
        public event Action LocalPlayerPlaceChanged;

        // PORTED_RVA: 0x896e95c
        public event Action<int, int> LocalPlayerScoreChanged;

        // PORTED_RVA: 0x896f82c
        public int LocalPlayerPlace => (_player != null ? _player.Place : _quickRatingGroup.Place) + 1;

        // PORTED_RVA: 0x896eabc
        public QuickRatingLocalPlayerModel(IUpdater<IQuickRatingGroupEntity> updater, IQuickRatingGroup quickRatingGroup, IQuickRatingParticipantsModel quickRatingParticipantsModel)
        {
            _quickRatingGroup = quickRatingGroup;
            _quickRatingParticipantsModel = quickRatingParticipantsModel;
            _scoreField = new GenericField<IQuickRatingGroup, int>(
                updater,
                handler => quickRatingGroup.ScoreChanged += handler,
                handler => quickRatingGroup.ScoreChanged -= handler,
                () => quickRatingGroup.Score);
        }

        // PORTED_RVA: 0x896ec9c
        private void OnScoreChange(string entityId, int oldValue, int newValue)
        {
            LocalPlayerScoreChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x896ecc4
        private void OnPlaceChange()
        {
            LocalPlayerPlaceChanged?.Invoke();
        }

        // PORTED_RVA: 0x896ece0
        public void UpdateLocalPlayer()
        {
            if (_player != null)
            {
                _player.PlaceChanged -= OnPlaceChange;
            }

            _player = _quickRatingParticipantsModel.Player;
            _player.PlaceChanged += OnPlaceChange;
        }

        // PORTED_RVA: 0x896eee8
        private void OnParticipantAdd(IQuickRatingParticipantModel participant)
        {
            if (participant.IsPlayer)
            {
                _player = participant;
                _player.PlaceChanged += OnPlaceChange;
                LocalPlayerPlaceChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x896f07c
        private void OnParticipantRemove(IQuickRatingParticipantModel participant)
        {
            if (_player == participant)
            {
                participant.PlaceChanged -= OnPlaceChange;
                _player = null;
                LocalPlayerPlaceChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x896f1b8
        public void AddListener()
        {
            _scoreField.AddListener();
            _scoreField.ValueChanged += OnScoreChange;
            _quickRatingParticipantsModel.Added += OnParticipantAdd;
            _quickRatingParticipantsModel.Removed += OnParticipantRemove;
        }

        // PORTED_RVA: 0x896f478
        public void RemoveListener()
        {
            _scoreField.RemoveListener();
            _scoreField.ValueChanged -= OnScoreChange;
            _quickRatingParticipantsModel.Added -= OnParticipantAdd;
            _quickRatingParticipantsModel.Removed -= OnParticipantRemove;
            if (_player != null)
            {
                _player.PlaceChanged -= OnPlaceChange;
                _player = null;
            }
        }
    }
}
