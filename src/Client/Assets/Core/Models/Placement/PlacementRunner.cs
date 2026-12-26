// PORTED_CLASS: Assets.Core.Models.Placement.PlacementRunner
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location;
using Assets.Core.Models.Loot;
using Assets.Core.Models.Pools;
using Assets.Core.Models.Users;
using Client.Models.References;
using Kefir.Runtime.Utility;
using UnityEngine.Pool;

namespace Assets.Core.Models.Placement
{
    public sealed class PlacementRunner
    {
        private readonly PoolQuota _quota = new PoolQuota();
        private readonly PlacementAllocation _allocation = new PlacementAllocation();
        private readonly LootFillDeferral _lootFillDeferral = new LootFillDeferral();
        private bool _isRunning;
        private PlacementAttempt _attempt;
        private IPlacementGrid _grid;
        private LocationModel _location;
        private IReadOnlyList<PlacementGroupDescription> _groups;

        // PORTED_RVA: 0x5cadfb0
        public PlacementRunner()
        {
        }

        // PORTED_RVA: 0x5caca68
        public void Run(IPlacementGrid grid, LocationModel location, IReadOnlyList<PlacementGroupDescription> groups, IReadOnlyList<PoolLimitDescription> limits)
        {
            if (groups == null || groups.Count == 0 || _isRunning)
            {
                return;
            }
            _isRunning = true;
            using (CollectionPool<List<PlacementGroupPlan>, PlacementGroupPlan>.Get(out List<PlacementGroupPlan> plans))
            using (CollectionPool<List<PoolWeight>, PoolWeight>.Get(out List<PoolWeight> candidates))
            using (CollectionPool<List<int>, int>.Get(out List<int> placeOrder))
            using (CollectionPool<List<int>, int>.Get(out List<int> groupPlaces))
            using (CollectionPool<List<PlacementAllocatedPlace>, PlacementAllocatedPlace>.Get(out List<PlacementAllocatedPlace> allocated))
            {
                for (int i = 0; i < groups.Count; i++)
                {
                    AddPlan(location, groups[i], plans, candidates, placeOrder, groupPlaces);
                }
                _quota.Reset(limits);
                _grid = grid;
                _location = location;
                _groups = groups;
                if (_attempt == null)
                {
                    _attempt = TryPut;
                }
                try
                {
                    using (_lootFillDeferral.Begin(location.Seed))
                    {
                        _allocation.Distribute(plans, candidates, placeOrder, _quota, location.Seed, _attempt, allocated);
                    }
                }
                finally
                {
                    _grid = null;
                    _isRunning = false;
                    _location = null;
                    _groups = null;
                }
            }
        }

        // PORTED_RVA: 0x5cad298
        private static void AddPlan(LocationModel location, PlacementGroupDescription group, List<PlacementGroupPlan> plans, List<PoolWeight> candidates, List<int> placeOrder, List<int> groupPlaces)
        {
            int poolsFrom = candidates.Count;
            int placesFrom = placeOrder.Count;
            IClientReferences references = location.Context.References;
            if (group.Candidates.Count == 0)
            {
                plans.Add(new PlacementGroupPlan(0, 0, poolsFrom, 0, placesFrom, 0, 0));
                return;
            }
            for (int i = 0; i < group.Candidates.Count; i++)
            {
                IPlacementCandidateDescription candidate = group.Candidates[i];
                if (candidate.TryPrepare(references))
                {
                    candidates.Add(new PoolWeight(candidate.Id, candidate.Weight));
                }
            }
            if (candidates.Count == poolsFrom)
            {
                plans.Add(new PlacementGroupPlan(0, 0, poolsFrom, 0, placesFrom, 0, 0));
                return;
            }
            int groupSeed = LootGroupResolver.GroupSeed(group.Id, location.Seed);
            int rolledCount;
            using (new RandomScope(groupSeed))
            {
                rolledCount = (int)group.Count.Generate(location, location.Arguments);
            }
            PlaceSelection.Pick(group.Places.Count, group.Places.Count, new Random(groupSeed), groupPlaces);
            for (int i = 0; i < groupPlaces.Count; i++)
            {
                placeOrder.Add(groupPlaces[i]);
            }
            plans.Add(new PlacementGroupPlan(group.GuaranteedCount, rolledCount, poolsFrom, candidates.Count - poolsFrom, placesFrom, groupPlaces.Count, LootGroupResolver.PoolSeed(group.Id, location.Seed)));
        }

        // PORTED_RVA: 0x5cadc1c
        private bool TryPut(int groupIndex, int placeIndex, string candidateId)
        {
            PlacementGroupDescription group = _groups[groupIndex];
            IPlacementCandidateDescription candidate = FindCandidate(group, candidateId);
            if (candidate == null)
            {
                return false;
            }
            PlacementContext context = new PlacementContext(_grid, _location, _location.Context.References, group.Id);
            BuilderPlaceDescription place = group.Places[placeIndex];
            return candidate.TryPlace(in context, in place);
        }

        // PORTED_RVA: 0x5caddd8
        private static IPlacementCandidateDescription FindCandidate(PlacementGroupDescription group, string candidateId)
        {
            for (int i = 0; i < group.Candidates.Count; i++)
            {
                IPlacementCandidateDescription candidate = group.Candidates[i];
                if (candidate.Id == candidateId)
                {
                    return candidate;
                }
            }
            return null;
        }
    }
}
