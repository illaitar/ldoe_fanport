// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.EncountersProgress
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class EncountersProgress
    {
        private readonly int _maxBossPointsPerPeriod;
        private readonly int _targetBossPointsInCycle;
        private readonly Dictionary<string, int> _cooldowns;
        private int _periodBossPoints;
        private int _cycleBossPoints;
        private int _despawnedCompletedVisitedLocationsCount;
        private int _despawnedExpiredVisitedLocationsCount;

        public ValueTuple<int, int> BossPointsInPeriod
        {
            // PORTED_RVA: 0x5e113d8
            get => new ValueTuple<int, int>(_periodBossPoints, _maxBossPointsPerPeriod);
        }

        public ValueTuple<int, int> BossPointsInCycle
        {
            // PORTED_RVA: 0x5e1143c
            get => new ValueTuple<int, int>(_cycleBossPoints, _targetBossPointsInCycle);
        }

        public IReadOnlyDictionary<string, int> Cooldowns
        {
            // PORTED_RVA: 0x5e114a0
            get => _cooldowns;
        }

        // PORTED_RVA: 0x5e114a8
        // PORTED_RVA: 0x5e114b0
        public int TotalCompletedEncountersCount { get; private set; }

        public ValueTuple<int, int> DespawnedVisitedLocationsCount
        {
            // PORTED_RVA: 0x5e114b8
            get => new ValueTuple<int, int>(_despawnedCompletedVisitedLocationsCount, _despawnedExpiredVisitedLocationsCount);
        }

        // PORTED_RVA: 0x5e11518
        public EncountersProgress(IDictionary<string, object> initNode, int maxBossPointsPerPeriod, int targetBossPointsInCycle)
        {
            _maxBossPointsPerPeriod = maxBossPointsPerPeriod;
            _targetBossPointsInCycle = targetBossPointsInCycle;
            _periodBossPoints = Math.Min(initNode.GetInt("period_accumulated_boss_points"), maxBossPointsPerPeriod);
            _cycleBossPoints = Math.Min(initNode.GetInt("cycle_accumulated_boss_points"), targetBossPointsInCycle);
            _cooldowns = ReadCooldowns(initNode.TryGetNode("completed_encounters_cooldowns"));
            TotalCompletedEncountersCount = initNode.GetInt("total_completed_encounters_count");
            _despawnedCompletedVisitedLocationsCount = initNode.GetInt("despawned_completed_visited_locations_count");
            _despawnedExpiredVisitedLocationsCount = initNode.GetInt("despawned_expired_visited_locations_count");
        }

        // PORTED_RVA: 0x5e116dc
        // PORTED_RVA: 0x5e12684
        // PORTED_RVA: 0x5e127d8
        private static Dictionary<string, int> ReadCooldowns(IDictionary<string, object> node)
        {
            return node.Keys.ToDictionary(questId => questId, questId => node.GetInt(questId));
        }

        // PORTED_RVA: 0x5e118f4
        public int Consume(string questId, int bossPoints, int cooldownInPeriods, EncounterOutcome outcome)
        {
            _periodBossPoints += bossPoints;
            int addedCyclePoints = 0;
            if (outcome == EncounterOutcome.Completed)
            {
                addedCyclePoints = Math.Min(bossPoints, _targetBossPointsInCycle - _cycleBossPoints);
                _cycleBossPoints += addedCyclePoints;
                TotalCompletedEncountersCount++;
            }

            if (cooldownInPeriods > 0 || cooldownInPeriods == EncountersStageDescription.OneCycleCompletedEncountersCooldown)
            {
                _cooldowns[questId] = cooldownInPeriods;
            }

            return addedCyclePoints;
        }

        // PORTED_RVA: 0x5e119f4
        public void CountDespawnedVisitedLocation(EncounterOutcome outcome)
        {
            switch (outcome)
            {
                case EncounterOutcome.Completed:
                    _despawnedCompletedVisitedLocationsCount++;
                    break;
                case EncounterOutcome.Expired:
                    _despawnedExpiredVisitedLocationsCount++;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(outcome), outcome, null);
            }
        }

        // PORTED_RVA: 0x5e11a94
        public void ResetDespawnedVisitedLocations()
        {
            _despawnedCompletedVisitedLocationsCount = 0;
            _despawnedExpiredVisitedLocationsCount = 0;
        }

        // PORTED_RVA: 0x5e11a9c
        public void ResetPeriodBossPoints()
        {
            _periodBossPoints = 0;
        }

        // PORTED_RVA: 0x5e11aa4
        // PORTED_RVA: 0x5e1268c
        // PORTED_RVA: 0x5e126cc
        public void DecrementPeriodCooldowns()
        {
            foreach (ValueTuple<string, int> item in _cooldowns
                .Where(pair => pair.Value != EncountersStageDescription.OneCycleCompletedEncountersCooldown)
                .Select(pair => new ValueTuple<string, int>(pair.Key, pair.Value - 1))
                .ToList())
            {
                if (item.Item2 <= 0)
                {
                    _cooldowns.Remove(item.Item1);
                }
                else
                {
                    _cooldowns[item.Item1] = item.Item2;
                }
            }
        }

        // PORTED_RVA: 0x5e11ddc
        // PORTED_RVA: 0x5e12754
        // PORTED_RVA: 0x5e12794
        public void StartCycle()
        {
            _cycleBossPoints = 0;
            foreach (string questId in _cooldowns
                .Where(pair => pair.Value == EncountersStageDescription.OneCycleCompletedEncountersCooldown)
                .Select(pair => pair.Key)
                .ToList())
            {
                _cooldowns.Remove(questId);
            }
        }

        // PORTED_RVA: 0x5e120dc
        public void SetCycleBossPointsToTarget()
        {
            _cycleBossPoints = _targetBossPointsInCycle;
        }

        // PORTED_RVA: 0x5e120e8
        public void Reset()
        {
            _periodBossPoints = 0;
            _cycleBossPoints = 0;
            _cooldowns.Clear();
            TotalCompletedEncountersCount = 0;
            _despawnedCompletedVisitedLocationsCount = 0;
            _despawnedExpiredVisitedLocationsCount = 0;
        }

        // PORTED_RVA: 0x5e12148
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteKeyValue("period_accumulated_boss_points", _periodBossPoints);
            writer.NextValue();
            writer.WriteKeyValue("cycle_accumulated_boss_points", _cycleBossPoints);
            writer.NextValue();
            SerializationUtils.WriteCustomKeyValue(writer, "completed_encounters_cooldowns", _cooldowns);
            writer.NextValue();
            writer.WriteKeyValue("total_completed_encounters_count", TotalCompletedEncountersCount);
            writer.NextValue();
            writer.WriteKeyValue("despawned_completed_visited_locations_count", _despawnedCompletedVisitedLocationsCount);
            writer.NextValue();
            writer.WriteKeyValue("despawned_expired_visited_locations_count", _despawnedExpiredVisitedLocationsCount);
        }
    }
}
