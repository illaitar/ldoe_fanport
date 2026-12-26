// PORTED_CLASS: Assets.Core.Models.Pools.PoolQuota
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.Pools
{
    public sealed class PoolQuota
    {
        public const int Unlimited = 2147483647;
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();
        private readonly List<int> _limits = new List<int>();
        private readonly List<int> _spent = new List<int>();
        private List<int> _candidates;
        private List<float> _weights;

        // PORTED_RVA: 0x5c94254
        public PoolQuota()
        {
        }

        // PORTED_RVA: 0x5c931fc
        public void Reset()
        {
            _counters.Clear();
            _limits.Clear();
            _spent.Clear();
        }

        // PORTED_RVA: 0x5c93284
        public void Reset(IReadOnlyList<PoolLimitDescription> limits)
        {
            Reset();
            if (limits == null)
            {
                return;
            }
            for (int i = 0; i < limits.Count; i++)
            {
                Add(limits[i].Ids, limits[i].Count);
            }
        }

        // PORTED_RVA: 0x5c93698
        public void Add(string poolId, int count)
        {
            if (string.IsNullOrEmpty(poolId) || _counters.ContainsKey(poolId))
            {
                return;
            }
            _counters.Add(poolId, AddCounter(Math.Max(count, 0)));
        }

        // PORTED_RVA: 0x5c9343c
        public void Add(IReadOnlyList<string> poolIds, int count)
        {
            if (poolIds == null || poolIds.Count == 0)
            {
                return;
            }
            int counter = -1;
            for (int i = 0; i < poolIds.Count; i++)
            {
                string poolId = poolIds[i];
                if (string.IsNullOrEmpty(poolId) || _counters.ContainsKey(poolId))
                {
                    continue;
                }
                if (counter < 0)
                {
                    counter = AddCounter(Math.Max(count, 0));
                }
                _counters[poolId] = counter;
            }
        }

        // PORTED_RVA: 0x5c938a4
        public int Limit(string poolId)
        {
            if (!TryGetCounter(poolId, out int counter))
            {
                return Unlimited;
            }
            return _limits[counter];
        }

        // PORTED_RVA: 0x5c939b0
        public int Remaining(string poolId)
        {
            if (!TryGetCounter(poolId, out int counter))
            {
                return Unlimited;
            }
            return _limits[counter] - _spent[counter];
        }

        // PORTED_RVA: 0x5c93a54
        public int Spent(string poolId)
        {
            if (!TryGetCounter(poolId, out int counter))
            {
                return 0;
            }
            return _spent[counter];
        }

        // PORTED_RVA: 0x5c93ad8
        public bool HasLimit(string poolId)
        {
            return TryGetCounter(poolId, out _);
        }

        // PORTED_RVA: 0x5c93af4
        public bool TryDraw(List<PoolWeight> candidates, int from, int count, List<string> refused, Random random, out string poolId)
        {
            poolId = null;
            if (candidates == null || count < 1)
            {
                return false;
            }
            if (_candidates == null)
            {
                _candidates = new List<int>();
            }
            if (_weights == null)
            {
                _weights = new List<float>();
            }
            _candidates.Clear();
            _weights.Clear();
            for (int i = 0; i < count; i++)
            {
                int index = from + i;
                PoolWeight candidate = candidates[index];
                if (Remaining(candidate.Id) > 0 && !IsRefused(refused, candidate.Id))
                {
                    _candidates.Add(index);
                    _weights.Add(candidate.Weight);
                }
            }
            int picked = WeightedPick.Pick(_weights, random);
            if (picked < 0)
            {
                return false;
            }
            poolId = candidates[_candidates[picked]].Id;
            return true;
        }

        // PORTED_RVA: 0x5c94010
        public bool TrySpend(string poolId)
        {
            if (!TryGetCounter(poolId, out int counter))
            {
                return true;
            }
            if (_spent[counter] >= _limits[counter])
            {
                return false;
            }
            _spent[counter] = _spent[counter] + 1;
            return true;
        }

        // PORTED_RVA: 0x5c94100
        public void Restore(string poolId, int spent)
        {
            if (!TryGetCounter(poolId, out int counter))
            {
                return;
            }
            _spent[counter] = Math.Clamp(spent, 0, _limits[counter]);
        }

        // PORTED_RVA: 0x5c93790
        private int AddCounter(int count)
        {
            _limits.Add(count);
            _spent.Add(0);
            return _limits.Count - 1;
        }

        // PORTED_RVA: 0x5c93928
        private bool TryGetCounter(string poolId, out int counter)
        {
            if (poolId != null && _counters.TryGetValue(poolId, out counter))
            {
                return true;
            }
            counter = -1;
            return false;
        }

        // PORTED_RVA: 0x5c93e14
        private static bool IsRefused(List<string> refused, string poolId)
        {
            if (refused == null || refused.Count < 1)
            {
                return false;
            }
            for (int i = 0; i < refused.Count; i++)
            {
                if (refused[i] == poolId)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
