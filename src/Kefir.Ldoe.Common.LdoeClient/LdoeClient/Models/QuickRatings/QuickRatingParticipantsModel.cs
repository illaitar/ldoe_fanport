// PORTED_CLASS: LdoeClient.Models.QuickRatings.QuickRatingParticipantsModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using Models.Model.QuickRatingItem;

namespace LdoeClient.Models.QuickRatings
{
    public class QuickRatingParticipantsModel : IQuickRatingParticipantsModel
    {
        private readonly ICollectionModel<IQuickRatingItem> _items;
        private readonly Dictionary<string, QuickRatingParticipantModel> _participants;
        private readonly QuickRatingPlacementsModel _placementsModel;
        private readonly Func<string> _playerId;
        private readonly QuickRatingRewardsModel _rewards;

        // PORTED_RVA: 0x8973974
        public event Action<IQuickRatingParticipantModel> Added;

        // PORTED_RVA: 0x8973ad4
        public event Action<IQuickRatingParticipantModel> Removed;

        // PORTED_RVA: 0x8974884
        public IEnumerable<IQuickRatingParticipantModel> Participants => _participants.Values;

        // PORTED_RVA: 0x89748d4
        public IQuickRatingParticipantModel Player
        {
            get
            {
                string playerId = _playerId();
                if (playerId == null)
                {
                    return null;
                }

                return _participants.TryGetValue(playerId, out QuickRatingParticipantModel participant) ? participant : null;
            }
        }

        // PORTED_RVA: 0x8970cc4
        public QuickRatingParticipantsModel(IUpdater<IEntity> updater, ICollectionModel<IQuickRatingItem> items, Func<string> playerId, QuickRatingRewardsModel rewards)
        {
            _items = items;
            _playerId = playerId;
            _rewards = rewards;
            _participants = new Dictionary<string, QuickRatingParticipantModel>();
            _placementsModel = new QuickRatingPlacementsModel(items, updater);
        }

        // PORTED_RVA: 0x8973d24
        private void OnItemAdded(ICollectionModel<IQuickRatingItem> model, IQuickRatingItem item)
        {
            if (!_participants.ContainsKey(item.Id))
            {
                AddParticipant(item);
            }
        }

        // PORTED_RVA: 0x8973f64
        private void OnItemRemoved(ICollectionModel<IQuickRatingItem> model, IQuickRatingItem item)
        {
            if (_participants.ContainsKey(item.Id))
            {
                RemoveParticipant(item);
            }
        }

        // PORTED_RVA: 0x8973e0c
        private void AddParticipant(IQuickRatingItem item)
        {
            QuickRatingParticipantModel participant = new QuickRatingParticipantModel(item, _placementsModel, _playerId, _rewards);
            participant.AddListener();
            _participants.Add(item.Id, participant);
            Added?.Invoke(participant);
        }

        // PORTED_RVA: 0x897404c
        private void RemoveParticipant(IQuickRatingItem item)
        {
            QuickRatingParticipantModel participant = _participants[item.Id];
            participant.RemoveListeners();
            _participants.Remove(item.Id);
            Removed?.Invoke(participant);
        }

        // PORTED_RVA: 0x8970e00
        public void RecalculatePlaces()
        {
            _placementsModel.Recalculate();
        }

        // PORTED_RVA: 0x897437c
        public IQuickRatingParticipantModel GetParticipantsByIndex(string id)
        {
            return _participants[id];
        }

        // PORTED_RVA: 0x89743d4
        public bool IsIdBelongsToPlayer(string id)
        {
            return id == _playerId();
        }

        // PORTED_RVA: 0x89715b0
        public void AddListeners()
        {
            _items.Added += OnItemAdded;
            _items.Removed += OnItemRemoved;
            foreach (IQuickRatingItem item in _items)
            {
                AddParticipant(item);
            }

            _placementsModel.AddListeners();
        }

        // PORTED_RVA: 0x8971e1c
        public void RemoveListeners()
        {
            _items.Added -= OnItemAdded;
            _items.Removed -= OnItemRemoved;
            foreach (IQuickRatingItem item in _items)
            {
                RemoveParticipant(item);
            }

            _placementsModel.RemoveListeners();
        }
    }
}
