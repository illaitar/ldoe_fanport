// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.EncounterLifetimes
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users.LocalTimers;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class EncounterLifetimes
    {
        private readonly EntityContext _context;
        private readonly EncountersStageDescription _description;
        private readonly IReadOnlyDictionary<string, string> _activeEncounters;
        private readonly Dictionary<string, int> _openedLevels;
        private readonly IDebugLogger _logger;
        private List<ValueTuple<string, string>> _expiredVisits;
        private List<string> _fadingOutLocations;

        // PORTED_RVA: 0x5e0e6b0
        public EncounterLifetimes(EntityContext context, EncountersStageDescription description, IReadOnlyDictionary<string, string> activeEncounters, Dictionary<string, int> openedLevels, IDebugLogger logger)
        {
            _context = context;
            _description = description;
            _activeEncounters = activeEncounters;
            _openedLevels = openedLevels;
            _logger = logger;
        }

        // PORTED_RVA: 0x5e0e740
        public void MarkLevelOpened(string locationId, int level)
        {
            if (TracksOpenedLevel(locationId))
            {
                _openedLevels[locationId] = level;
            }
        }

        // PORTED_RVA: 0x5e0e7c8
        public bool TracksOpenedLevel(string locationId)
        {
            if (!_description.EncountersProvider.LocationsPool.TryGetValue(locationId, out RegionalLocationDescription locationDescription))
            {
                return false;
            }

            return locationDescription.OptionalEventId.IsRight;
        }

        // PORTED_RVA: 0x5e076bc
        public bool TryGetOpenedLevel(string locationId, out int level)
        {
            return _openedLevels.TryGetValue(locationId, out level);
        }

        // PORTED_RVA: 0x5e07724
        public void ForgetOpenedLevel(string locationId)
        {
            _openedLevels.Remove(locationId);
        }

        // PORTED_RVA: 0x5e0e8d4
        public bool StartVisit(string locationId, EncounterLifetimeDescription.StartTrigger trigger)
        {
            EncounterLifetimeDescription lifetime = _description.EncounterLifetime;
            if (lifetime == null || lifetime.StartCondition != trigger)
            {
                return false;
            }

            string visitTimerId = _description.EncountersProvider.LocationsPool[locationId].VisitTimerId;
            if (_context.LocalTimersStorage.TryGetTimer(visitTimerId, out ILocalTimer _))
            {
                return false;
            }

            _context.LocalTimersStorage.RentFixedTimer(visitTimerId, lifetime.Duration);
            return true;
        }

        // PORTED_RVA: 0x5e0e9cc
        public void ForceExpireVisit(string locationId)
        {
            if (_description.EncounterLifetime == null)
            {
                return;
            }

            string visitTimerId = _description.EncountersProvider.LocationsPool[locationId].VisitTimerId;
            _context.LocalTimersStorage.RentFixedTimer(visitTimerId, 0.0).Reset(0.0);
        }

        // PORTED_RVA: 0x5e075c4
        public bool Release(string locationId)
        {
            if (!TryGetVisitTimer(locationId, out ILocalTimer timer))
            {
                return false;
            }

            _context.LocalTimersStorage.ReleaseTimer(timer.Id);
            return true;
        }

        // PORTED_RVA: 0x5e0ebc4
        public void ReleaseAll()
        {
            foreach (RegionalLocationDescription location in _description.EncountersProvider.LocationsPool.Values)
            {
                Release(location.Id);
            }
        }

        // PORTED_RVA: 0x5e0ed30
        public List<ValueTuple<string, string>> CollectExpiredVisits()
        {
            _expiredVisits ??= new List<ValueTuple<string, string>>();
            _expiredVisits.Clear();
            if (_description.EncounterLifetime == null)
            {
                return _expiredVisits;
            }

            foreach (KeyValuePair<string, string> pair in _activeEncounters)
            {
                if (IsVisitExpired(pair.Key) && !IsPlayerOnLocation(pair.Key))
                {
                    _expiredVisits.Add(new ValueTuple<string, string>(pair.Key, pair.Value));
                }
            }

            return _expiredVisits;
        }

        // PORTED_RVA: 0x5e0f2c4
        public List<string> CollectFadingOutLocations()
        {
            _fadingOutLocations ??= new List<string>();
            _fadingOutLocations.Clear();
            foreach (RegionalLocationDescription location in _description.EncountersProvider.LocationsPool.Values)
            {
                if (!IsEncounterActive(location.Id) && TryGetVisitTimer(location.Id, out ILocalTimer _))
                {
                    _fadingOutLocations.Add(location.Id);
                }
            }

            return _fadingOutLocations;
        }

        // PORTED_RVA: 0x5e0f624
        public int CountVisitedLocations()
        {
            int count = 0;
            foreach (RegionalLocationDescription location in _description.EncountersProvider.LocationsPool.Values)
            {
                if (TryGetVisitTimer(location.Id, out ILocalTimer _))
                {
                    count++;
                }
            }

            return count;
        }

        // PORTED_RVA: 0x5e0f7a8
        public ILocalTimer GetVisitTimer(string locationId)
        {
            return TryGetVisitTimer(locationId, out ILocalTimer timer) ? timer : null;
        }

        // PORTED_RVA: 0x5e041e0
        public double GetRemainingLifetime(string locationId)
        {
            double resetRemaining = _description.GetEncountersResetTimer(_context).GetActivityInfo().Item2.TotalSeconds;
            double? visitRemaining = TryGetVisitTimer(locationId, out ILocalTimer timer)
                ? timer.RemainingTime.TotalSeconds
                : (double?)null;
            return CalculateRemainingLifetime(IsEncounterActive(locationId), resetRemaining, visitRemaining);
        }

        // PORTED_RVA: 0x5e0f7c8
        public static double CalculateRemainingLifetime(bool isEncounterActive, double resetRemaining, double? visitRemaining)
        {
            if (!visitRemaining.HasValue)
            {
                return isEncounterActive ? resetRemaining : 0.0;
            }

            return visitRemaining.Value > 0.0 ? Math.Min(resetRemaining, visitRemaining.Value) : 0.0;
        }

        // PORTED_RVA: 0x5e0f1a8
        private bool IsVisitExpired(string locationId)
        {
            return TryGetVisitTimer(locationId, out ILocalTimer timer) && timer.IsCompleted;
        }

        // PORTED_RVA: 0x5e0f57c
        private bool IsEncounterActive(string locationId)
        {
            return _activeEncounters.ContainsKey(locationId);
        }

        // PORTED_RVA: 0x5e0f280
        private bool IsPlayerOnLocation(string locationId)
        {
            return _context.Player.GlobalMapMovement.GlobalMapLocationDescription.Id == locationId;
        }

        // PORTED_RVA: 0x5e0eaf8
        private bool TryGetVisitTimer(string locationId, out ILocalTimer timer)
        {
            timer = null;
            if (!_description.EncountersProvider.LocationsPool.TryGetValue(locationId, out RegionalLocationDescription locationDescription))
            {
                return false;
            }

            return _context.LocalTimersStorage.TryGetTimer(locationDescription.VisitTimerId, out timer);
        }
    }
}
