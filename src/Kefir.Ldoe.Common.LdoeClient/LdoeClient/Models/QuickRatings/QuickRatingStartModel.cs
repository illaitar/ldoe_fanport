// PORTED_CLASS: LdoeClient.Models.QuickRatings.QuickRatingStartModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.QuickRating;

namespace LdoeClient.Models.QuickRatings
{
    public class QuickRatingStartModel : IQuickRatingStartModel
    {
        private readonly IQuickRating _quickRating;
        private readonly IField<bool> _isAvailableField;
        private readonly IField<bool> _isActiveField;
        private bool _isLastAvailable;

        // PORTED_RVA: 0x8975eb4
        public event Action AvailableChanged;

        // PORTED_RVA: 0x8975fec
        public event Action InviteAvailableChanged;

        // PORTED_RVA: 0x8976124
        public event Action MatchmakingProgressChanged;

        // PORTED_RVA: 0x897625c
        public event Action MessageViewed;

        // PORTED_RVA: 0x89767d4
        public bool IsAvailable => IsInviteAvailable || IsMatchmakingInProgress;

        // PORTED_RVA: 0x8976dac
        public bool IsInviteAvailable => _isAvailableField.Value;

        // PORTED_RVA: 0x8976e50
        public bool IsMatchmakingInProgress => _isActiveField.Value;

        // PORTED_RVA: 0x8976ef4
        public long MatchmakingStartTs => _quickRating.StartTs;

        // PORTED_RVA: 0x8976f98
        public long AverageMatchmakingDuration => _quickRating.AvgTime;

        // PORTED_RVA: 0x897703c
        public int MatchmakingParticipantsCount => _quickRating.Count;

        // PORTED_RVA: 0x8976394
        public QuickRatingStartModel(IUpdater<IUserEntity> userUpdater, IUpdater<IUserTempEntity> userTempUpdater)
        {
            _quickRating = userTempUpdater.Entity.QuickRating;
            _isAvailableField = new BoolField(userUpdater, userUpdater.Entity.IsQuickRatingAvailable);
            _isActiveField = new GenericField<IQuickRating, bool>(
                userTempUpdater,
                action => _quickRating.ActiveChanged += action,
                action => _quickRating.ActiveChanged -= action,
                () => _quickRating.IsActive);
        }

        // PORTED_RVA: 0x8976738
        private void OnInviteAvailableChange(string entityid, bool oldValue, bool newValue)
        {
            if (_isLastAvailable != IsAvailable)
            {
                _isLastAvailable = IsAvailable;
                AvailableChanged?.Invoke();
            }

            InviteAvailableChanged?.Invoke();
        }

        // PORTED_RVA: 0x89767fc
        private void OnMatchmakingProgressChangeChange(string entityid, bool oldValue, bool newValue)
        {
            if (_isLastAvailable != IsAvailable)
            {
                _isLastAvailable = IsAvailable;
                AvailableChanged?.Invoke();
            }

            MatchmakingProgressChanged?.Invoke();
        }

        // PORTED_RVA: 0x8976898
        public void AddListener()
        {
            _isAvailableField.AddListener();
            _isActiveField.AddListener();
            _isAvailableField.ValueChanged += OnInviteAvailableChange;
            _isActiveField.ValueChanged += OnMatchmakingProgressChangeChange;
            _isLastAvailable = IsAvailable;
        }

        // PORTED_RVA: 0x8976b20
        public void RemoveListener()
        {
            _isAvailableField.RemoveListener();
            _isActiveField.RemoveListener();
            _isAvailableField.ValueChanged -= OnInviteAvailableChange;
            _isActiveField.ValueChanged -= OnMatchmakingProgressChangeChange;
        }

        // PORTED_RVA: 0x8976d90
        public void MarkMessageAsViewed()
        {
            MessageViewed?.Invoke();
        }
    }
}
