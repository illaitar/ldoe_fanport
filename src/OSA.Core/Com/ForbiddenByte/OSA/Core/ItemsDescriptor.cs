// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.ItemsDescriptor
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Com.ForbiddenByte.OSA.Core
{
    public class ItemsDescriptor
    {
        public class SizeInfo
        {
            public double size;
            public double cumulativeSize;

            // PORTED_RVA: 0x902cb8c
            public SizeInfo()
            {
            }
        }

        public int itemsCount;
        public int realIndexOfFirstItemInView;
        public int maxVisibleItemsSeenSinceLastScrollViewSizeChange;
        public int destroyedItemsSinceLastScrollViewSizeChange;
        private List<int> _Keys = new List<int>();
        private Dictionary<int, SizeInfo> _SizeInfos = new Dictionary<int, SizeInfo>();
        private double _DefaultSize;
        private bool _ChangingItemsSizesInProgress;
        private int _IndexInViewOfFirstItemThatChangesSizeDuringSizesChange;
        private int _IndexInViewOfLastItemThatChangedSizeDuringSizesChange = -1;
        private double _CumulatedSizesUntilNowDuringSizesChange;

        public double CumulatedSizeOfAllItems
        {
            // PORTED_RVA: 0x902c570
            get { return itemsCount == 0 ? 0d : GetItemSizeCumulative(itemsCount - 1, false); }
        }

        public double this[int itemIndexInView]
        {
            // PORTED_RVA: 0x902c804
            get
            {
                SizeInfo val;
                if (_SizeInfos.TryGetValue(itemIndexInView, out val))
                    return val.size;

                return _DefaultSize;
            }
            // PORTED_RVA: 0x902c88c
            set
            {
                if (_ChangingItemsSizesInProgress)
                {
                    if (itemIndexInView != _IndexInViewOfLastItemThatChangedSizeDuringSizesChange + 1)
                        throw new OSAException("itemIndexInView=" + itemIndexInView + ", while the expected one is " + (_IndexInViewOfLastItemThatChangedSizeDuringSizesChange + 1) + ". Sizes can only be changed for items one by one, one after another(e.g. 3,4,5,6,7..), starting with the one passed to BeginChangingItemsSizes(int)!");

                    BinaryAddKeyToSortedListIfDoesntExist(itemIndexInView);
                    _CumulatedSizesUntilNowDuringSizesChange += value;
                    SizeInfo sizeInfo;
                    if (!_SizeInfos.TryGetValue(itemIndexInView, out sizeInfo))
                        _SizeInfos.Add(itemIndexInView, sizeInfo = new SizeInfo());
                    sizeInfo.size = value;
                    sizeInfo.cumulativeSize = _CumulatedSizesUntilNowDuringSizesChange;
                    _IndexInViewOfLastItemThatChangedSizeDuringSizesChange = itemIndexInView;
                }
                else
                    throw new OSAException("Call BeginChangingItemsSizes() before");
            }
        }

        // PORTED_RVA: 0x902cb94
        public ItemsDescriptor(double defaultSize)
        {
            if (defaultSize <= 0d)
                throw new OSAException("ItemsDescriptor can't be initialized with a 0 or negative itemDefaultSize: " + defaultSize);

            ReinitializeSizes(ItemCountChangeMode.RESET, 0, -1, defaultSize);
            ReinitializeRealIndexOfFirstItemInView(0, ItemCountChangeMode.RESET, 0, -1, -1, false);
        }

        // PORTED_RVA: 0x902d160
        public void ReinitializeRealIndexOfFirstItemInView(int oldCount, ItemCountChangeMode changeMode, int count, int indexIfInsertingOrRemoving, int itemIndexOfFirstVHIfInsertingOrRemoving, bool canLoop)
        {
            if (itemsCount == 0)
            {
                realIndexOfFirstItemInView = -1;
                return;
            }

            if (changeMode == ItemCountChangeMode.RESET)
            {
                realIndexOfFirstItemInView = 0;
                return;
            }

            if (canLoop)
                throw new OSAException("At the moment, only ItemCountChangeMode.RESET is supported when looping");

            realIndexOfFirstItemInView = 0;
        }

        // PORTED_RVA: 0x902cd4c
        public void ReinitializeSizes(ItemCountChangeMode changeMode, int count, int indexIfInsertingOrRemoving, double? newDefaultSize = null)
        {
            if (newDefaultSize != null)
            {
                if (newDefaultSize != _DefaultSize)
                {
                    if (changeMode != ItemCountChangeMode.RESET)
                        throw new OSAException("Cannot preserve old sizes if the newDefaultItemSize is different!");

                    _DefaultSize = newDefaultSize.Value;
                }

                AssureValidDefaultItemSizeOrThrow();
            }

            int newCount;
            if (changeMode == ItemCountChangeMode.RESET)
            {
                newCount = count;
                if (newCount < 0)
                    throw new ArgumentOutOfRangeException("OSA.ItemsDescriptor.ReinitializeSizes: Can't have negative count: " + newCount);

                ClearAllKeysAndSizes();
            }
            else
            {
                if (indexIfInsertingOrRemoving < 0)
                    throw new ArgumentOutOfRangeException("indexIfInsertingOrRemoving", indexIfInsertingOrRemoving, "Should be positive or 0");

                if (count < 0)
                    throw new ArgumentOutOfRangeException("count", count, "Cannot be negative!");

                if (changeMode == ItemCountChangeMode.REMOVE)
                {
                    if (indexIfInsertingOrRemoving + count > itemsCount)
                        throw new ArgumentOutOfRangeException("RemoveItems: index + count", indexIfInsertingOrRemoving + count, "Should be positive and less than- or or equal to itemsCount=" + itemsCount);
                }
                else
                {
                    if (indexIfInsertingOrRemoving > itemsCount)
                        throw new ArgumentOutOfRangeException("InsertItems: indexIfInsertingOrRemoving", indexIfInsertingOrRemoving, "Should be positive and less than- or equal to itemsCount=" + itemsCount);
                }

                newCount = itemsCount + (int)changeMode * count;
                if (newCount < 0)
                    throw new ArgumentOutOfRangeException("newCount", "OSA.ItemsDescriptor.ReinitializeSizes: Can't have negative count " + newCount);

                if (newCount == 0)
                {
                    ClearAllKeysAndSizes();
                }
                else if (itemsCount > 0 && indexIfInsertingOrRemoving < itemsCount)
                {
                    ShiftSizesKeysAfterInsertOrRemove(GetItemViewIndexFromRealIndexChecked(indexIfInsertingOrRemoving), (int)changeMode * count);
                }
            }

            itemsCount = newCount;
        }

        // PORTED_RVA: 0x902d9e8
        public ReadOnlyCollection<int> GetIndicesInViewOfNonDefaultItems()
        {
            return _Keys.AsReadOnly();
        }

        // PORTED_RVA: 0x902da38
        public Dictionary<int, SizeInfo> GetSizeInfosOfNonDefaultItems()
        {
            return _SizeInfos;
        }

        // PORTED_RVA: 0x902d1c8
        private void AssureValidDefaultItemSizeOrThrow()
        {
            if (_DefaultSize <= 0d)
                throw new OSAException("ItemsDescriptor.AssureValidDefaultItemSizeOrThrow: Item prefab's size is zero or negative(" + _DefaultSize + "). This is not allowed. Is your prefab badly resized at initialization?");
        }

        // PORTED_RVA: 0x902d254
        private void ClearAllKeysAndSizes()
        {
            _SizeInfos = new Dictionary<int, SizeInfo>();
            _Keys = new List<int>();
        }

        // PORTED_RVA: 0x902caf4
        private void BinaryAddKeyToSortedListIfDoesntExist(int key)
        {
            int indexOfKey = _Keys.BinarySearch(key);
            if (indexOfKey < 0)
                _Keys.Insert(~indexOfKey, key);
        }

        // PORTED_RVA: 0x902da40
        private void BinaryRemoveKeyFromSortedList(int key)
        {
            _Keys.RemoveAt(_Keys.BinarySearch(key));
        }

        // PORTED_RVA: 0x902d494
        private void ShiftSizesKeysAfterInsertOrRemove(int startingKey, int amount)
        {
            if (_SizeInfos.Count != _Keys.Count)
                throw new OSAException("The sizes state was corrupted");

            int indexOfKey = _Keys.BinarySearch(startingKey);
            if (indexOfKey < 0)
                indexOfKey = ~indexOfKey;

            double itemsSizesDelta = 0d;
            if (amount < 0)
            {
                int countBefore = _Keys.Count;
                long lastItemIndexExclusive = (long)startingKey - amount;
                while (indexOfKey < _Keys.Count)
                {
                    int key = _Keys[indexOfKey];
                    if (key >= lastItemIndexExclusive)
                        break;

                    itemsSizesDelta -= _SizeInfos[key].size;
                    _SizeInfos.Remove(key);
                    _Keys.RemoveAt(indexOfKey);
                }

                int countAfter = _Keys.Count;
                double defaultSize = _DefaultSize;
                for (int i = indexOfKey; i < _Keys.Count; ++i)
                {
                    int key = _Keys[i];
                    var sizeInfo = _SizeInfos[key];
                    _SizeInfos.Remove(key);
                    int newKey = key + amount;
                    if (newKey < 0)
                    {
                        _Keys.RemoveAt(i);
                    }
                    else
                    {
                        _Keys[i] = newKey;
                        SizeInfo newSizeInfo;
                        if (!_SizeInfos.TryGetValue(newKey, out newSizeInfo))
                            _SizeInfos.Add(newKey, newSizeInfo = new SizeInfo());
                        newSizeInfo.size = sizeInfo.size;
                        newSizeInfo.cumulativeSize = (itemsSizesDelta - defaultSize * ((long)countAfter - ((long)countBefore + amount))) + sizeInfo.cumulativeSize;
                    }
                }
            }
            else
            {
                double defaultSize = _DefaultSize;
                for (int i = _Keys.Count - 1; i >= indexOfKey; --i)
                {
                    int key = _Keys[i];
                    var sizeInfo = _SizeInfos[key];
                    _SizeInfos.Remove(key);
                    int newKey = key + amount;
                    _Keys[i] = newKey;
                    SizeInfo newSizeInfo;
                    if (!_SizeInfos.TryGetValue(newKey, out newSizeInfo))
                        _SizeInfos.Add(newKey, newSizeInfo = new SizeInfo());
                    newSizeInfo.size = sizeInfo.size;
                    newSizeInfo.cumulativeSize = defaultSize * amount + sizeInfo.cumulativeSize;
                }
            }
        }

        // PORTED_RVA: 0x902dac0
        public void BeginChangingItemsSizes(int indexInViewOfFirstItemThatWillChangeSize)
        {
            if (_ChangingItemsSizesInProgress)
                throw new OSAException("Call EndChangingItemsSizes() when done doing it");

            _ChangingItemsSizesInProgress = true;
            _IndexInViewOfFirstItemThatChangesSizeDuringSizesChange = indexInViewOfFirstItemThatWillChangeSize;
            _IndexInViewOfLastItemThatChangedSizeDuringSizesChange = _IndexInViewOfFirstItemThatChangesSizeDuringSizesChange - 1;
            _CumulatedSizesUntilNowDuringSizesChange = _IndexInViewOfFirstItemThatChangesSizeDuringSizesChange == 0
                ? 0d
                : GetItemSizeCumulative(_IndexInViewOfFirstItemThatChangesSizeDuringSizesChange - 1, false);
        }

        // PORTED_RVA: 0x902db4c
        public void EndChangingItemsSizes()
        {
            _ChangingItemsSizesInProgress = false;

            if (_IndexInViewOfLastItemThatChangedSizeDuringSizesChange == _IndexInViewOfFirstItemThatChangesSizeDuringSizesChange - 1)
                return;

            int indexOfLastKeyThatChanged = _Keys.BinarySearch(_IndexInViewOfLastItemThatChangedSizeDuringSizesChange);
            if (indexOfLastKeyThatChanged < 0)
                throw new OSAException("The sizes state was corrupted");

            double cumulatedSizesOfAllItemsUntilNow = _CumulatedSizesUntilNowDuringSizesChange;
            int prevKey = _IndexInViewOfLastItemThatChangedSizeDuringSizesChange;
            for (int i = indexOfLastKeyThatChanged + 1; i < _Keys.Count; ++i)
            {
                int currentKey = _Keys[i];
                var sizeInfo = _SizeInfos[currentKey];
                cumulatedSizesOfAllItemsUntilNow += (currentKey - prevKey - 1) * _DefaultSize + sizeInfo.size;
                sizeInfo.cumulativeSize = cumulatedSizesOfAllItemsUntilNow;
                prevKey = currentKey;
            }
        }

        // PORTED_RVA: 0x902dcd0
        public int GetItemRealIndexFromViewIndex(int indexInView)
        {
            return (int)(((long)realIndexOfFirstItemInView + indexInView) % itemsCount);
        }

        // PORTED_RVA: 0x902dce4
        private int GetItemViewIndexFromRealIndexWithoutChecks(int realIndex)
        {
            return (int)(((long)itemsCount - realIndexOfFirstItemInView + realIndex) % itemsCount);
        }

        // PORTED_RVA: 0x902d324
        public int GetItemViewIndexFromRealIndexChecked(int realIndex)
        {
            if (realIndex < 0)
                throw new ArgumentOutOfRangeException("realIndex", realIndex, "OSA.GetItemViewIndexFromRealIndexNotAllowingTotalCount: argument should be >=0");
            if (realIndex >= itemsCount)
                throw new ArgumentOutOfRangeException("realIndex", realIndex, "OSA.GetItemViewIndexFromRealIndexNotAllowingTotalCount: argument should be < totalCount(=" + itemsCount + ")");

            return GetItemViewIndexFromRealIndexWithoutChecks(realIndex);
        }

        // PORTED_RVA: 0x902dcfc
        public double GetItemSizeOrDefault(int itemIndexInView)
        {
            SizeInfo sizeInfo;
            if (_SizeInfos.TryGetValue(itemIndexInView, out sizeInfo))
                return sizeInfo.size;

            return _DefaultSize;
        }

        // PORTED_RVA: 0x902c58c
        public double GetItemSizeCumulative(int itemIndexInView, bool allowInferringFromNeighborAfter = true)
        {
            if (_Keys.Count > 0)
            {
                SizeInfo sizeInfo;
                if (_SizeInfos.TryGetValue(itemIndexInView, out sizeInfo))
                    return sizeInfo.cumulativeSize;

                int indexOfNextKey = _Keys.BinarySearch(itemIndexInView);
                if (indexOfNextKey >= 0)
                    throw new OSAException("The sizes state was corrupted. key not in _SizesCumulative, but present in _Keys");

                indexOfNextKey = ~indexOfNextKey;
                int indexOfPrevKey = indexOfNextKey - 1;
                if (indexOfNextKey < _Keys.Count && allowInferringFromNeighborAfter)
                {
                    int nextKey = _Keys[indexOfNextKey];
                    if (indexOfPrevKey >= 0)
                    {
                        int prevKey = _Keys[indexOfPrevKey];
                        if (itemIndexInView - prevKey <= nextKey - itemIndexInView)
                            return _SizeInfos[prevKey].cumulativeSize + (itemIndexInView - prevKey) * _DefaultSize;
                    }

                    return _SizeInfos[nextKey].cumulativeSize - (this[nextKey] + (nextKey - itemIndexInView - 1) * _DefaultSize);
                }

                if (indexOfPrevKey >= 0)
                {
                    int prevKey = _Keys[indexOfPrevKey];
                    return _SizeInfos[prevKey].cumulativeSize + (itemIndexInView - prevKey) * _DefaultSize;
                }
            }

            return (itemIndexInView + 1) * _DefaultSize;
        }

        // PORTED_RVA: 0x902dd84
        public void RotateItemsSizesOnScrollViewLooped(int newValueOf_RealIndexOfFirstItemInView)
        {
            int prevValueOf_realIndexOfFirstItemInView = realIndexOfFirstItemInView;
            realIndexOfFirstItemInView = newValueOf_RealIndexOfFirstItemInView;

            int rotateAmount = prevValueOf_realIndexOfFirstItemInView - realIndexOfFirstItemInView;
            int keysCount = _Keys.Count;
            if (rotateAmount == 0 && keysCount == 0)
                return;
            if (rotateAmount < 0)
                rotateAmount += itemsCount;

            var keysOld = _Keys;
            var sizeInfosOld = _SizeInfos;
            _Keys = new List<int>(keysCount);
            _SizeInfos = new Dictionary<int, SizeInfo>(keysCount);

            for (int i = 0; i < keysCount; ++i)
            {
                int oldKey = keysOld[i];
                int newKey = (oldKey + rotateAmount) % itemsCount;
                BinaryAddKeyToSortedListIfDoesntExist(newKey);
                var oldSizeInfo = sizeInfosOld[oldKey];
                SizeInfo newSizeInfo;
                if (!_SizeInfos.TryGetValue(newKey, out newSizeInfo))
                    _SizeInfos.Add(newKey, newSizeInfo = new SizeInfo());
                newSizeInfo.size = oldSizeInfo.size;
            }

            double cumulatedSize = 0d;
            int prevKey = -1;
            for (int i = 0; i < keysCount; ++i)
            {
                int key = _Keys[i];
                var sizeInfo = _SizeInfos[key];
                cumulatedSize += (key - prevKey - 1) * _DefaultSize + sizeInfo.size;
                sizeInfo.cumulativeSize = cumulatedSize;
                prevKey = key;
            }
        }
    }
}
