// PORTED_CLASS: Assets.Core.Ecs.UpdatedItems.PartialUpdatableCollection
using System;
using Client.Models.Common;

namespace Assets.Core.Ecs.UpdatedItems
{
    public class PartialUpdatableCollection : IUpdated
    {
        private readonly IUpdated[] _updateItems;
        private readonly double _itemUpdatePeriod;
        private double _remainingTime;
        private int _index;

        // PORTED_RVA: 0x5b6267c
        public PartialUpdatableCollection(IUpdated[] updateItems, TimeSpan allCollectionUpdatePeriod)
        {
            _updateItems = updateItems;
            _itemUpdatePeriod = (updateItems.Length == 0) ? allCollectionUpdatePeriod.TotalSeconds : (allCollectionUpdatePeriod.TotalSeconds / (double)updateItems.Length);
        }

        // PORTED_RVA: 0x5b6273c
        public void Update(double deltaTime)
        {
            _remainingTime += deltaTime;
            int num = 0;
            while (_remainingTime >= _itemUpdatePeriod && num < _updateItems.Length)
            {
                _remainingTime -= _itemUpdatePeriod;
                _updateItems[_index].Update(deltaTime);
                _index = (_index + 1) % _updateItems.Length;
                num++;
            }
        }
    }
}
