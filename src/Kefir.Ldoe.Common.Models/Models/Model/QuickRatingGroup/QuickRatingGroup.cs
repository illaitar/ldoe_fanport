// PORTED_CLASS: Models.Model.QuickRatingGroup.QuickRatingGroup
using System;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Models.Model.QuickRatingItem;
using Models.Model.QuickTournament;
using EcsModel = Framework.Legacy.Ecs.Model.Model;

namespace Models.Model.QuickRatingGroup
{
    public class QuickRatingGroup : EcsModel, IQuickRatingGroup
    {
        private Action<IQuickRatingGroup> ResultsAppeared;
        private readonly StringProperty _room = new StringProperty("room");
        private readonly LongProperty _endTs = new LongProperty("end_ts", 0L);
        private readonly ReferenceProperty<IQuickTournamentDescription> _tournament;
        private readonly IntProperty _score = new IntProperty("score", 0);
        private readonly IntProperty _verifiedScore = new IntProperty("verified_score", 0);
        private readonly ICollectionModel<IQuickRatingItem> _resultItems;
        private readonly IntProperty _place = new IntProperty("place", 0);
        private readonly LongProperty _waitTime = new LongProperty("wait_time", 0L);

        // PORTED_RVA: 0x8b6c388
        // PORTED_RVA: 0x8b6c438
        public event Action<IQuickRatingGroup, bool, bool> ActiveChanged;

        // PORTED_RVA: 0x8b6c4e8
        // PORTED_RVA: 0x8b6c598
        public event Action<IQuickRatingGroup, int, int> ScoreChanged;

        // PORTED_RVA: 0x8b6c648
        // PORTED_RVA: 0x8b6c6f8
        public event Action<IQuickRatingGroup, long, long> EndTsChanged;

        // PORTED_RVA: 0x8b6d3c4
        public long EndTs => _endTs.Value;

        // PORTED_RVA: 0x8b6d40c
        public long RemainingTime => Math.Max(0L, _endTs.Value - _entity.Context.Timers.Now);

        // PORTED_RVA: 0x8b6d5f0
        public IQuickTournamentDescription Tournament => _tournament.Value;

        // PORTED_RVA: 0x8b6d638
        public int Score => _score.Value;

        // PORTED_RVA: 0x8b6d680
        public ICollectionModel<IQuickRatingItem> ResultItems => _resultItems;

        // PORTED_RVA: 0x8b6d688
        public int Place => _place.Value;

        // PORTED_RVA: 0x8b6d2f4
        public bool HasResults => _resultItems.Count > 0;

        // PORTED_RVA: 0x8b6d6d0
        public bool IsPlayTime => IsActive && _entity.Context.Timers.Now < _endTs.Value;

        // PORTED_RVA: 0x8b6d898
        public bool IsActive => CheckIsActive(_room.Value);

        // PORTED_RVA: 0x8b6c7a8
        public QuickRatingGroup(string id, IEntity entity)
            : base(id, entity)
        {
            _tournament = new ReferenceProperty<IQuickTournamentDescription>(
                "tournament",
                entity.Context.References.Get<IQuickTournamentDescription>("quick_tournaments"));
            _resultItems = new CollectionModel<IQuickRatingItem>(
                "result_items",
                key => new QuickRatingArrayItem(key, entity));
            _data.AddProperty(_room);
            _data.AddProperty(_endTs);
            _data.AddProperty(_tournament);
            _data.AddProperty(_score);
            _data.AddProperty(_verifiedScore);
            _data.AddProperty(_resultItems);
            _data.AddProperty(_place);
            _room.Updated += OnRoomUpdated;
            _score.Updated += OnScoreUpdated;
            _endTs.Updated += OnEndTsUpdated;
            _resultItems.Added += OnResultItemsChanged;
            _resultItems.Removed += OnResultItemsChanged;
        }

        // PORTED_RVA: 0x8b6d150
        private void OnEndTsUpdated(long oldValue, long newValue)
        {
            CallEndTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b6d1a8
        private void OnRoomUpdated(string oldValue, string newValue)
        {
            CallActiveChanged(CheckIsActive(oldValue), CheckIsActive(newValue));
        }

        // PORTED_RVA: 0x8b6d264
        private void OnScoreUpdated(int oldValue, int newValue)
        {
            CallScoreChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b6d2bc
        private void OnResultItemsChanged(ICollectionModel<IQuickRatingItem> model, IQuickRatingItem item)
        {
            if (HasResults)
            {
                CallResultsAppeared();
            }
        }

        // PORTED_RVA: 0x8b6d214
        private bool CheckIsActive(string room)
        {
            return !string.IsNullOrEmpty(room);
        }

        // PORTED_RVA: 0x8b6d234
        private void CallActiveChanged(bool oldValue, bool newValue)
        {
            ActiveChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b6d290
        private void CallScoreChanged(int oldValue, int newValue)
        {
            ScoreChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b6d17c
        private void CallEndTsChanged(long oldValue, long newValue)
        {
            EndTsChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b6d3a4
        private void CallResultsAppeared()
        {
            ResultsAppeared?.Invoke(this);
        }
    }
}
