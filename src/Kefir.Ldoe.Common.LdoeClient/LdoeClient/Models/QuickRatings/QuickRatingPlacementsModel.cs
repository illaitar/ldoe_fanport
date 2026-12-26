// PORTED_CLASS: LdoeClient.Models.QuickRatings.QuickRatingPlacementsModel
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using Models.Model.QuickRatingItem;

namespace LdoeClient.Models.QuickRatings
{
    public class QuickRatingPlacementsModel
    {
        private class QuickRatingItemComparer : IComparer<IQuickRatingItem>
        {
            // PORTED_RVA: 0x8974984
            public int Compare(IQuickRatingItem x, IQuickRatingItem y)
            {
                int result = y.Score - x.Score;
                if (result == 0)
                {
                    result = x.SortIndex - y.SortIndex;
                }

                return result;
            }

            // PORTED_RVA: 0x897495c
            public QuickRatingItemComparer()
            {
            }
        }

        private readonly ICollectionModel<IQuickRatingItem> _items;
        private readonly IComparer<IQuickRatingItem> _comparer;
        private readonly IUpdater<IEntity> _updater;
        private List<string> _sortedByPlace;
        private bool _isNeedRecalculation;

        // PORTED_RVA: 0x897314c
        public event Action PlacesRecalculated;

        // PORTED_RVA: 0x8973c34
        public QuickRatingPlacementsModel(ICollectionModel<IQuickRatingItem> items, IUpdater<IEntity> updater)
        {
            _items = items;
            _updater = updater;
            _comparer = new QuickRatingItemComparer();
            _sortedByPlace = new List<string>();
        }

        // PORTED_RVA: 0x8972e94
        public int GetPlace(IQuickRatingItem quickRatingItem)
        {
            if (_sortedByPlace.Contains(quickRatingItem.Id))
            {
                return _sortedByPlace.IndexOf(quickRatingItem.Id);
            }

            return -1;
        }

        // PORTED_RVA: 0x8972e44
        public void RequestRecalculate()
        {
            _isNeedRecalculation = true;
        }

        // PORTED_RVA: 0x8974964
        private void OnUpdated(long ts)
        {
            if (!_isNeedRecalculation)
            {
                return;
            }

            _isNeedRecalculation = false;
            Recalculate();
        }

        // PORTED_RVA: 0x8974978
        private void OnCollectionChanged(ICollectionModel<IQuickRatingItem> model, IQuickRatingItem item)
        {
            _isNeedRecalculation = true;
        }

        // PORTED_RVA: 0x89741dc
        public void Recalculate()
        {
            SortedSet<IQuickRatingItem> sorted = new SortedSet<IQuickRatingItem>(_items, _comparer);
            _sortedByPlace = sorted.Select(x => x.Id).ToList();
            PlacesRecalculated?.Invoke();
        }

        // PORTED_RVA: 0x897440c
        public void AddListeners()
        {
            _updater.Updated += OnUpdated;
            _items.Added += OnCollectionChanged;
            _items.Removed += OnCollectionChanged;
        }

        // PORTED_RVA: 0x8974644
        public void RemoveListeners()
        {
            _updater.Updated -= OnUpdated;
            _items.Added -= OnCollectionChanged;
            _items.Removed -= OnCollectionChanged;
        }
    }
}
