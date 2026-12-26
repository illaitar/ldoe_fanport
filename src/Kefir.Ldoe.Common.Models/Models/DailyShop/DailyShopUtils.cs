// PORTED_CLASS: Models.DailyShop.DailyShopUtils
using System;
using System.Collections.Generic;
using Models.Model.CurrentDailyShop;
using Models.Model.DailyShop;

namespace Models.DailyShop
{
    public class DailyShopUtils : IDailyShopUtils
    {
        private readonly IDailyShopDescription _dailyShopDescription;
        private readonly long _userShift;
        private readonly IDictionary<IDailyShopSlotDescription, int> _totalSumCache = new Dictionary<IDailyShopSlotDescription, int>();

        // PORTED_RVA: 0x8c46618
        public DailyShopUtils(IDailyShopDescription dailyShopDescription, long userShift)
        {
            _dailyShopDescription = dailyShopDescription;
            _userShift = userShift;
        }

        // PORTED_RVA: 0x8c466c8
        public void GetProducts(IDailyShopSlotDescription dailyShopSlotDescription, ICurrentDailyShopSlot currentDailyShopSlot, out IDailyShopProductDescription product, out IDailyShopProductDescription reserveProduct)
        {
            if (dailyShopSlotDescription.UseSeed)
            {
                double randomNext = _dailyShopDescription.RandomDescription.GetNext((uint)currentDailyShopSlot.Seed);
                if (dailyShopSlotDescription.UseWeights)
                {
                    product = GetWeightRandomProduct(randomNext, dailyShopSlotDescription);
                }
                else
                {
                    int index = (int)(randomNext * dailyShopSlotDescription.Pool.Count);
                    product = dailyShopSlotDescription.Pool[index];
                }
                reserveProduct = null;
            }
            else
            {
                product = dailyShopSlotDescription.Pool[currentDailyShopSlot.ProductIndex];
                reserveProduct = dailyShopSlotDescription.UseReservePool ? _dailyShopDescription.ReservePool[currentDailyShopSlot.ReserveProductIndex] : null;
            }
        }

        // PORTED_RVA: 0x8c47160
        public long GetPeriodIndex(long ts)
        {
            long periodIndexWithoutDelay = GetPeriodIndexWithoutDelay(ts);
            if (ts < CalcPeriodEndTs(periodIndexWithoutDelay - 1L))
            {
                return periodIndexWithoutDelay - 1L;
            }
            return periodIndexWithoutDelay;
        }

        // PORTED_RVA: 0x8c47400
        public long GetPeriodEndTs(long ts)
        {
            return CalcPeriodEndTs(GetPeriodIndex(ts));
        }

        // PORTED_RVA: 0x8c471a4
        private long GetPeriodIndexWithoutDelay(long ts)
        {
            return (ts - _dailyShopDescription.Start) / _dailyShopDescription.Period;
        }

        // PORTED_RVA: 0x8c472c8
        private long CalcPeriodEndTs(long periodIndex)
        {
            long periodDelay = GetPeriodDelay(periodIndex);
            return _dailyShopDescription.Start + _dailyShopDescription.Period * (periodIndex + 1L) + periodDelay;
        }

        // PORTED_RVA: 0x8c4744c
        private long GetPeriodDelay(long periodIndex)
        {
            return (long)(_dailyShopDescription.RandomDescription.GetNext((uint)(_userShift + periodIndex)) * _dailyShopDescription.PeriodMaxDelay);
        }

        // PORTED_RVA: 0x8c47610
        public int GetSlotBoughtCount(bool isNewPeriod, IDailyShopSlot dailyShopSlot)
        {
            if (isNewPeriod)
            {
                return 0;
            }
            return dailyShopSlot.Count;
        }

        // PORTED_RVA: 0x8c46e4c
        private IDailyShopProductDescription GetWeightRandomProduct(double randomNext, IDailyShopSlotDescription dailyShopSlotDescription)
        {
            int totalSum = GetTotalSum(dailyShopSlotDescription);
            int count = dailyShopSlotDescription.Pool.Count;
            int sum = 0;
            for (int i = 0; i < count; i++)
            {
                IDailyShopProductDescription product = dailyShopSlotDescription.Pool[i];
                int weight = product.Weight;
                if (i == count - 1)
                {
                    return product;
                }
                sum += weight;
                if (randomNext <= (float)sum / (float)totalSum)
                {
                    return product;
                }
            }
            throw new Exception("DailyShopUtils.GetWeightRandomProduct");
        }

        // PORTED_RVA: 0x8c476c8
        private int GetTotalSum(IDailyShopSlotDescription dailyShopSlotDescription)
        {
            if (_totalSumCache.TryGetValue(dailyShopSlotDescription, out int sum))
            {
                return sum;
            }
            foreach (IDailyShopProductDescription product in dailyShopSlotDescription.Pool)
            {
                sum += product.Weight;
            }
            _totalSumCache[dailyShopSlotDescription] = sum;
            return sum;
        }
    }
}
