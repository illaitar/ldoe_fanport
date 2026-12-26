// PORTED_CLASS: Assets.Core.Models.Placement.PlacementAllocation
using System;
using System.Collections.Generic;
using Assets.Core.Models.Loot;
using Assets.Core.Models.Pools;

namespace Assets.Core.Models.Placement
{
    public sealed class PlacementAllocation
    {
        private readonly List<int> _order = new List<int>();
        private readonly List<int> _placed = new List<int>();
        private readonly List<int> _cursor = new List<int>();
        private readonly List<Random> _randoms = new List<Random>();
        private readonly List<string> _refused = new List<string>();
        private bool _isRunning;

        // PORTED_RVA: 0x5cab0b4
        public PlacementAllocation()
        {
        }

        // PORTED_RVA: 0x5caa698
        public void Distribute(List<PlacementGroupPlan> groups, List<PoolWeight> candidates, List<int> placeOrder, PoolQuota quota, int locationSeed, PlacementAttempt attempt, List<PlacementAllocatedPlace> result)
        {
            if (result == null || _isRunning)
            {
                return;
            }
            result.Clear();
            if (groups == null || quota == null || placeOrder == null || groups.Count == 0)
            {
                return;
            }
            _isRunning = true;
            Prepare(groups, locationSeed);
            RunRounds(groups, candidates, placeOrder, quota, attempt, result, true);
            RunRounds(groups, candidates, placeOrder, quota, attempt, result, false);
            _isRunning = false;
        }

        // PORTED_RVA: 0x5caa810
        private void Prepare(List<PlacementGroupPlan> groups, int locationSeed)
        {
            _placed.Clear();
            _cursor.Clear();
            _randoms.Clear();
            int count = groups.Count;
            for (int i = 0; i < count; i++)
            {
                _placed.Add(0);
                _cursor.Add(0);
                _randoms.Add(new Random(groups[i].Seed));
            }
            PlaceSelection.Pick(count, count, new Random(LootGroupResolver.OrderSeed(locationSeed)), _order);
        }

        // PORTED_RVA: 0x5caaae0
        private void RunRounds(List<PlacementGroupPlan> groups, List<PoolWeight> candidates, List<int> placeOrder, PoolQuota quota, PlacementAttempt attempt, List<PlacementAllocatedPlace> result, bool guarantees)
        {
            bool progress;
            do
            {
                progress = false;
                for (int i = 0; i < _order.Count; i++)
                {
                    int group = _order[i];
                    if (_placed[group] < Target(groups[group], guarantees))
                    {
                        if (TryPlaceOne(group, groups[group], candidates, placeOrder, quota, attempt, result))
                        {
                            progress = true;
                        }
                    }
                }
            } while (progress);
        }

        // PORTED_RVA: 0x5caad14
        private bool TryPlaceOne(int group, PlacementGroupPlan plan, List<PoolWeight> candidates, List<int> placeOrder, PoolQuota quota, PlacementAttempt attempt, List<PlacementAllocatedPlace> result)
        {
            while (_cursor[group] < plan.PlacesCount)
            {
                int placeIndex = placeOrder[plan.PlacesFrom + _cursor[group]];
                _refused.Clear();
                while (quota.TryDraw(candidates, plan.PoolsFrom, plan.PoolsCount, _refused, _randoms[group], out string candidateId))
                {
                    if (attempt == null || attempt(group, placeIndex, candidateId))
                    {
                        quota.TrySpend(candidateId);
                        result.Add(new PlacementAllocatedPlace(group, placeIndex, candidateId));
                        _placed[group] = _placed[group] + 1;
                        _cursor[group] = _cursor[group] + 1;
                        return true;
                    }
                    _refused.Add(candidateId);
                }
                if (_refused.Count == 0)
                {
                    return false;
                }
                _cursor[group] = _cursor[group] + 1;
            }
            return false;
        }

        // PORTED_RVA: 0x5caac74
        private static int Target(PlacementGroupPlan plan, bool guarantees)
        {
            int target = Math.Max(plan.GuaranteedCount, 0);
            if (!guarantees)
            {
                target += plan.RolledCount;
            }
            return Math.Min(target, plan.PlacesCount);
        }
    }
}
