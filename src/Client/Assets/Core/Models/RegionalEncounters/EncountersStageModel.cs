// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.EncountersStageModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Location;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocalTimers;
using Client.Models.Common;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class EncountersStageModel : IStageModel, IModel, ISerializableObject, IUpdated, IIdentified
    {
        public enum BossAccessUnlockMethod
        {
            CompleteEncounter = 0,
            Force = 1,
        }

        public const char EncounterUidSeparator = '\u002e';
        private readonly EntityContext _context;
        private readonly EncountersStageDescription _description;
        private readonly EncountersProgress _progress;
        private readonly Dictionary<string, string> _activeEncounters;
        private readonly EncounterLifetimes _lifetimes;
        private readonly Dictionary<string, int> _openedLevels;
        private readonly GlobalMapEventsHandler _globalMapEventsHandler;
        private readonly IDebugLogger _logger;
        private readonly EncountersFinder _encountersFinder;
        private readonly IPeriodCompletionChecker _periodCompletionChecker;
        private readonly IEncountersStageCompletionChecker _stageCompletionChecker;

        // PORTED_RVA: 0x5e12928
        // PORTED_RVA: 0x5e129c4
        public event Action Changed = delegate { };

        // PORTED_RVA: 0x5e12a60
        // PORTED_RVA: 0x5e12b10
        public event Action<EncountersStageDescription, ValueTuple<string, string, int, double>> ActiveEncounterCompleted = delegate { };

        // PORTED_RVA: 0x5e12bc0
        // PORTED_RVA: 0x5e12c70
        public event Action<EncountersStageDescription, ValueTuple<string, string>> ActiveEncounterCancelled = delegate { };

        // PORTED_RVA: 0x5e12d20
        // PORTED_RVA: 0x5e12dd0
        public event Action<EncountersStageDescription, ValueTuple<string, string>> ActiveEncounterExpired = delegate { };

        // PORTED_RVA: 0x5e12e80
        // PORTED_RVA: 0x5e12f30
        public event Action<BossAccessUnlockMethod> BossAccessUnlocked = delegate { };

        public string Id
        {
            // PORTED_RVA: 0x5e12fe0
            get => _description.Id;
        }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5e12ff8
            get => true;
        }

        public bool IsCompleted
        {
            // PORTED_RVA: 0x5e13000
            get => _stageCompletionChecker.Check();
        }

        public ValueTuple<int, int> BossPointsInPeriod
        {
            // PORTED_RVA: 0x5e130a0
            get => _progress.BossPointsInPeriod;
        }

        public ValueTuple<int, int> BossPointsInCycle
        {
            // PORTED_RVA: 0x5e1290c
            get => _progress.BossPointsInCycle;
        }

        public IReadOnlyDictionary<string, string> ActiveEncounters
        {
            // PORTED_RVA: 0x5e130b8
            get => _activeEncounters;
        }

        public IReadOnlyDictionary<string, int> CompletedEncountersCooldowns
        {
            // PORTED_RVA: 0x5e130c0
            get => _progress.Cooldowns;
        }

        public int TotalCompletedEncountersCount
        {
            // PORTED_RVA: 0x5e130d8
            get => _progress.TotalCompletedEncountersCount;
        }

        public int VisitedLocationsCount
        {
            // PORTED_RVA: 0x5e130f0
            get => _lifetimes.CountVisitedLocations();
        }

        public ValueTuple<int, int> DespawnedVisitedLocationsCount
        {
            // PORTED_RVA: 0x5e13108
            get => _progress.DespawnedVisitedLocationsCount;
        }

        public GlobalMapEventsHandler GlobalMapEventsHandler
        {
            // PORTED_RVA: 0x5e13120
            get => _globalMapEventsHandler;
        }

        public IGlobalTimer NextEncountersResetTimer
        {
            // PORTED_RVA: 0x5e13128
            get => _description.GetEncountersResetTimer(_context);
        }

        // PORTED_RVA: 0x5e13148
        // PORTED_RVA: 0x5e16d70
        // PORTED_RVA: 0x5e16d78
        public EncountersStageModel(EntityContext context, IDictionary<string, object> initNode, EncountersStageDescription description, IDebugLogger logger)
        {
            _context = context;
            _description = description;
            _logger = logger;
            _progress = new EncountersProgress(initNode, _description.MaxBossPointsPerPeriod, _description.TargetBossPointsInCycle);
            _activeEncounters = initNode.GetHashSetString("active_encounters").ToDictionary(
                id => ParseEncounterUid(id).Item1,
                id => ParseEncounterUid(id).Item2);
            _openedLevels = ReadOpenedLevels(initNode.TryGetNode("opened_levels"));
            _lifetimes = new EncounterLifetimes(context, description, _activeEncounters, _openedLevels, logger);
            _globalMapEventsHandler = new GlobalMapEventsHandler(context, description, _activeEncounters, _lifetimes, logger);
            _encountersFinder = new EncountersFinder(context, description, _activeEncounters, _progress.Cooldowns, _globalMapEventsHandler, logger);

            if (_description.OptionalEncountersResetGlobalTimerId.IsRight)
            {
                _periodCompletionChecker = new TimerPeriodCompletionChecker(
                    context,
                    _description.EncountersResetObserverTimerId,
                    _description.OptionalEncountersResetGlobalTimerId.AsRight,
                    logger);
            }
            else
            {
                switch (_description.DefaultPeriodCompletionChecker)
                {
                    case EncountersStageDescription.PeriodCompletionChecker.BossPoints:
                        _periodCompletionChecker = new BossPointsPeriodCompletionChecker(this);
                        break;
                    case EncountersStageDescription.PeriodCompletionChecker.Infinite:
                        _periodCompletionChecker = new InfinitePeriodCompletionChecker();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            _stageCompletionChecker = _description.Region.StagesProvider.CreateStageCompletionChecker(this);

            // PORTED_RVA: 0x5e13b04
            // PORTED_RVA: 0x5e16d90
            // PORTED_RVA: 0x5e16e74
            static Dictionary<string, int> ReadOpenedLevels(IDictionary<string, object> node)
            {
                return node.Keys.ToDictionary(
                    locationId => locationId,
                    locationId => node.TryGetValue(locationId, out object value) ? Convert.ToInt32(value, CultureInfo.InvariantCulture) : 0);
            }
        }

        // PORTED_RVA: 0x5e13dc8
        void IStageModel.Reset()
        {
            CancelActiveEncounters(true);
            DespawnFadingOutLocations();
            _periodCompletionChecker.Deactivate();
            _lifetimes.ReleaseAll();
            _progress.Reset();
            CallChanged();
        }

        // PORTED_RVA: 0x5e13ef0
        public void SetDependencies()
        {
            RefreshEncounters();
            CallChanged();
        }

        // PORTED_RVA: 0x5e13eb4
        public void ResetDependencies()
        {
            CancelActiveEncounters(true);
            DespawnFadingOutLocations();
        }

        // PORTED_RVA: 0x5e144a8
        private void DespawnFadingOutLocations()
        {
            foreach (string locationId in _lifetimes.CollectFadingOutLocations())
            {
                _lifetimes.Release(locationId);
                _globalMapEventsHandler.MarkLocationAsUnused(locationId);
            }
        }

        // PORTED_RVA: 0x5e14614
        void IStageModel.Start()
        {
            _periodCompletionChecker.Activate();
            StartNewEncountersCycle();
            CallChanged();
        }

        // PORTED_RVA: 0x5e146d8
        private void StartNewEncountersCycle()
        {
            _progress.StartCycle();
            if (!_periodCompletionChecker.HasPeriodBoundary)
            {
                _progress.ResetPeriodBossPoints();
                _progress.ResetDespawnedVisitedLocations();
                _lifetimes.ReleaseAll();
                CancelActiveEncounters(true);
                RelocateEncounterLocations();
                RefreshEncounters();
                return;
            }

            if (_periodCompletionChecker.HandleCompletion())
            {
                StartNewEncountersPeriod();
                return;
            }

            RestartEncounters(true);
        }

        // PORTED_RVA: 0x5e148d4
        void IStageModel.Attach()
        {
            _periodCompletionChecker.Activate();
            _context.Player.QuestsCollection.CancelEvent += OnQuestCancelled;
            _context.Player.QuestsCollection.QuestCompleted += OnQuestCompleted;
            _context.Player.GlobalMapMovement.EnteredLocation += OnLocationEntered;
            _globalMapEventsHandler.ExternalEventEnded += OnGlobalMapExternalEventsEnded;
            _globalMapEventsHandler.VisitedLocationDespawned += OnVisitedLocationDespawned;
        }

        // PORTED_RVA: 0x5e14b7c
        void IUpdated.Update(double deltaTime)
        {
            bool periodCompleted = _periodCompletionChecker.HandleCompletion();
            _stageCompletionChecker.HandleCompletion(periodCompleted);
            if (periodCompleted)
            {
                StartNewEncountersPeriod();
                CallChanged();
                return;
            }

            ExpireVisitedEncounters();
        }

        // PORTED_RVA: 0x5e14cd4
        private void ExpireVisitedEncounters()
        {
            foreach (ValueTuple<string, string> pair in _lifetimes.CollectExpiredVisits())
            {
                ExpireEncounter(pair.Item1, pair.Item2);
            }
        }

        // PORTED_RVA: 0x5e14f14
        private void OnLocationEntered()
        {
            HandleLocationEntered(_context.Player.GlobalMapMovement.GlobalMapLocationDescription.Id);
        }

        // PORTED_RVA: 0x5e14f54
        public void HandleLocationEntered(string locationId)
        {
            if (!_activeEncounters.ContainsKey(locationId))
            {
                return;
            }

            _lifetimes.MarkLevelOpened(locationId, GetEncounterLevel(locationId));
            if (_lifetimes.StartVisit(locationId, EncounterLifetimeDescription.StartTrigger.LocationEntered))
            {
                CallChanged();
            }
        }

        // PORTED_RVA: 0x5e150dc
        public double GetRemainingLifetime(string locationId)
        {
            return _lifetimes.GetRemainingLifetime(locationId);
        }

        // PORTED_RVA: 0x5e150f4
        public ILocalTimer GetVisitTimer(string locationId)
        {
            return _lifetimes.GetVisitTimer(locationId);
        }

        // PORTED_RVA: 0x5e1510c
        public void ForceExpireVisit(string locationId)
        {
            _lifetimes.ForceExpireVisit(locationId);
        }

        // PORTED_RVA: 0x5e15124
        public bool TryGetOpenedLevel(string locationId, out int level)
        {
            return _lifetimes.TryGetOpenedLevel(locationId, out level);
        }

        // PORTED_RVA: 0x5e15018
        public int GetEncounterLevel(string locationId)
        {
            if (_activeEncounters.TryGetValue(locationId, out string questId) && TryGetEncounterDescription(locationId, questId, out RegionalEncounterDescription encounter))
            {
                return RollEncounterLevel(locationId, questId, encounter);
            }

            return TryGetOpenedLevel(locationId, out int level) ? level : 0;
        }

        // PORTED_RVA: 0x5e15354
        public void ReloadUnopenedEncounterLevel(string locationId)
        {
            if (!_activeEncounters.ContainsKey(locationId) || !_lifetimes.TracksOpenedLevel(locationId) || _lifetimes.TryGetOpenedLevel(locationId, out int _))
            {
                return;
            }

            GlobalMapLocationDescription mapLocation = _context.GlobalMap.Description.Locations[locationId];
            if (mapLocation.UseLevelAmountOnlyFirstEnter)
            {
                return;
            }

            int level = GetEncounterLevel(locationId);
            if (_context.GlobalMap.LocationAlive(locationId, level))
            {
                _context.GlobalMap.ReloadLocation(_context.Player, locationId, level, null, false);
            }
        }

        // PORTED_RVA: 0x5e154cc
        public void SetBossPointsInCycleToTarget()
        {
            _progress.SetCycleBossPointsToTarget();
            CallBossAccessUnlocked(BossAccessUnlockMethod.Force);
            CallChanged();
        }

        // PORTED_RVA: 0x5e15540
        public ValueTuple<int, double> GetRealAwardedEncounterPoints(string questId)
        {
            if (!_description.EncountersInfo.ContainsKey(questId))
            {
                return new ValueTuple<int, double>(0, 0.0);
            }

            RegionalEncounterInfoDescription info = _description.EncountersInfo[questId];
            int bossPoints = !IsCompleted && _description.ShowBossPoints ? info.BossPoints : 0;
            double additionalResourceAmount = _description.Region.HasAdditionalResource ? info.AdditionalResourceAmount : 0.0;
            return new ValueTuple<int, double>(bossPoints, additionalResourceAmount);
        }

        // PORTED_RVA: 0x5e15680
        public void ForceNextCycle()
        {
            _progress.StartCycle();
            ResetEncounters(false);
            CallChanged();
        }

        // PORTED_RVA: 0x5e156c4
        public void StartNextCycle()
        {
            _progress.StartCycle();
            if (!_periodCompletionChecker.HasPeriodBoundary)
            {
                ResetEncounters(true);
            }

            CallChanged();
        }

        // PORTED_RVA: 0x5e1579c
        private void OnQuestCompleted(string questId)
        {
            if (TryRemoveActiveEncounter(questId, out string locationId))
            {
                CompleteEncounter(locationId, questId);
            }
        }

        // PORTED_RVA: 0x5e15964
        private void CompleteEncounter(string locationId, string questId)
        {
            ValueTuple<int, double> awarded = AccrueEncounterProgress(questId, EncounterOutcome.Completed);
            if (awarded.Item2 > 0.0 && _description.Region.TryGetAdditionalResource(_context, out IResource additionalResource))
            {
                additionalResource.AddAmount(awarded.Item2);
            }

            _lifetimes.StartVisit(locationId, EncounterLifetimeDescription.StartTrigger.EncounterCompleted);
            _globalMapEventsHandler.MarkLocationAsUnused(locationId);
            RefreshEncounters();
            CallActiveEncounterCompleted(locationId, questId, awarded.Item1, awarded.Item2);
            if (IsCompleted)
            {
                CallBossAccessUnlocked(BossAccessUnlockMethod.CompleteEncounter);
            }

            CallChanged();
        }

        // PORTED_RVA: 0x5e14e0c
        private void ExpireEncounter(string locationId, string questId)
        {
            _activeEncounters.Remove(locationId);
            _lifetimes.Release(locationId);
            _context.Player.QuestsCollection.CancelQuest(questId);
            AccrueEncounterProgress(questId, EncounterOutcome.Expired);
            _progress.CountDespawnedVisitedLocation(EncounterOutcome.Expired);
            _globalMapEventsHandler.MarkLocationAsUnused(locationId);
            RefreshEncounters();
            CallActiveEncounterExpired(locationId, questId);
            CallChanged();
        }

        // PORTED_RVA: 0x5e15afc
        private ValueTuple<int, double> AccrueEncounterProgress(string questId, EncounterOutcome outcome)
        {
            int bossPoints = _description.EncountersInfo[questId].BossPoints;
            ValueTuple<int, double> awarded = GetRealAwardedEncounterPoints(questId);
            int cooldown = _description.GetCompletedEncounterCooldownInPeriods(questId);
            _progress.Consume(questId, bossPoints, cooldown, outcome);
            return new ValueTuple<int, double>(awarded.Item1, awarded.Item2);
        }

        // PORTED_RVA: 0x5e15d68
        private void OnQuestCancelled(IQuest quest)
        {
            if (!TryRemoveActiveEncounter(quest.Id, out string locationId))
            {
                return;
            }

            _lifetimes.Release(locationId);
            RememberUnopenedEncounterLevel(locationId, quest.Id);
            _globalMapEventsHandler.MarkLocationAsUnused(locationId);
            RefreshEncounters();
            CallChanged();
        }

        // PORTED_RVA: 0x5e15f80
        private void OnGlobalMapExternalEventsEnded(GlobalMapLocationDescription mapLocation)
        {
            if (_activeEncounters.TryGetValue(mapLocation.Id, out string questId))
            {
                CancelEncounter(mapLocation.Id, questId);
            }
        }

        // PORTED_RVA: 0x5e1605c
        private void OnVisitedLocationDespawned(string locationId)
        {
            _progress.CountDespawnedVisitedLocation(EncounterOutcome.Completed);
            CallChanged();
        }

        // PORTED_RVA: 0x5e14894
        private void StartNewEncountersPeriod()
        {
            ResetEncounters(true);
            _progress.DecrementPeriodCooldowns();
        }

        // PORTED_RVA: 0x5e1482c
        private void ResetEncounters(bool encounterLocationDespawnIsDeferred = true)
        {
            _progress.ResetPeriodBossPoints();
            _progress.ResetDespawnedVisitedLocations();
            _lifetimes.ReleaseAll();
            CancelActiveEncounters(encounterLocationDespawnIsDeferred);
            RelocateEncounterLocations();
            RefreshEncounters();
        }

        // PORTED_RVA: 0x5e16098
        private void RelocateEncounterLocations()
        {
            GlobalMapMovement movement = _context.Player.GlobalMapMovement;
            string currentLocationId = movement.GlobalMapLocationDescription.Id;
            string movingToLocationId = movement.IsMoving ? movement.LastGlobalMapLocationDescription.Id : null;
            int relocatedCount = 0;
            foreach (RegionalLocationDescription location in _description.EncountersProvider.LocationsPool.Values)
            {
                if (location.Id != currentLocationId && location.Id != movingToLocationId && CanRelocate(location.Id))
                {
                    _globalMapEventsHandler.MarkLocationAsUnusedWithoutDeferred(location.Id);
                    relocatedCount++;
                }
            }

            if (relocatedCount > 0)
            {
                _globalMapEventsHandler.FlushCommands();
            }
        }

        // PORTED_RVA: 0x5e162d0
        private bool CanRelocate(string locationId)
        {
            return _globalMapEventsHandler.TryGetPointsGroup(locationId, out string pointsGroup)
                && _globalMapEventsHandler.CountGroupPoints(pointsGroup) > 1;
        }

        // PORTED_RVA: 0x5e148bc
        private void RestartEncounters(bool encounterLocationDespawnIsDeferred = true)
        {
            CancelActiveEncounters(encounterLocationDespawnIsDeferred);
            RefreshEncounters();
        }

        // PORTED_RVA: 0x5e14110
        // PORTED_RVA: 0x5e16dac
        // PORTED_RVA: 0x5e16de8
        private void CancelActiveEncounters(bool encounterLocationDespawnIsDeferred = true)
        {
            Dictionary<string, string> copy = _activeEncounters.ToDictionary(q => q.Key, q => q.Value);
            _activeEncounters.Clear();
            foreach (KeyValuePair<string, string> pair in copy)
            {
                string locationId = pair.Key;
                string questId = pair.Value;
                _lifetimes.Release(locationId);
                RememberUnopenedEncounterLevel(locationId, questId);
                CancelEncounter(locationId, questId);
                if (encounterLocationDespawnIsDeferred)
                {
                    _globalMapEventsHandler.MarkLocationAsUnused(locationId);
                }
                else
                {
                    _globalMapEventsHandler.MarkLocationAsUnusedWithoutDeferred(locationId);
                }
            }
        }

        // PORTED_RVA: 0x5e15ee8
        private void RememberUnopenedEncounterLevel(string locationId, string questId)
        {
            if (!_lifetimes.TryGetOpenedLevel(locationId, out int _) && TryGetEncounterDescription(locationId, questId, out RegionalEncounterDescription encounter))
            {
                _lifetimes.MarkLevelOpened(locationId, RollEncounterLevel(locationId, questId, encounter));
            }
        }

        // PORTED_RVA: 0x5e16004
        private void CancelEncounter(string locationId, string questId)
        {
            _context.Player.QuestsCollection.CancelQuest(questId);
            CallActiveEncounterCancelled(locationId, questId);
        }

        // PORTED_RVA: 0x5e157d8
        private bool TryRemoveActiveEncounter(string questId, out string locationId)
        {
            locationId = _activeEncounters.FirstOrDefault(encounter => encounter.Value == questId).Key;
            return !string.IsNullOrEmpty(locationId) && _activeEncounters.Remove(locationId);
        }

        // PORTED_RVA: 0x5e13f1c
        // PORTED_RVA: 0x5e16c88
        private void RefreshEncounters()
        {
            if (_description.Region.StagesExecutionMode == RegionDescription.ExecutionMode.Single && IsCompleted)
            {
                return;
            }

            int activeBossPoints = _activeEncounters.Sum(pair => _description.EncountersInfo[pair.Value].BossPoints);
            int maxPoints = _progress.BossPointsInPeriod.Item2 - _progress.BossPointsInPeriod.Item1 - activeBossPoints;
            if (maxPoints <= 0)
            {
                return;
            }

            int targetCount = Math.Min(_description.ConcurrentlyEncountersLimit, _encountersFinder.CountPlaceableLocations());
            while (_activeEncounters.Count < targetCount)
            {
                if (!TryActivateNewEncounter(maxPoints, out string questId))
                {
                    return;
                }

                maxPoints -= _description.EncountersInfo[questId].BossPoints;
                if (maxPoints <= 0)
                {
                    return;
                }
            }
        }

        // PORTED_RVA: 0x5e163cc
        private bool TryActivateNewEncounter(int maxBossPoints, out string questId)
        {
            RegionalEncounterDescription encounter = _encountersFinder.Find(maxBossPoints, out string requirementType);
            string locationId = encounter.LocationId;
            questId = encounter.Id;
            _lifetimes.Release(locationId);
            _lifetimes.ForgetOpenedLevel(locationId);
            _globalMapEventsHandler.MarkLocationAsUsed(locationId, questId);

            if (StartEncounterQuest(questId, requirementType) && _context.Player.QuestsCollection.GetQuestInfo(questId).InProgress)
            {
                _activeEncounters.Add(locationId, questId);
                return true;
            }

            _globalMapEventsHandler.MarkLocationAsUnused(locationId);
            return false;
        }

        // PORTED_RVA: 0x5e16590
        private bool StartEncounterQuest(string questId, string encounterRequirementType)
        {
            QuestsCollection quests = _context.Player.QuestsCollection;
            if (quests.IsQuestComplete(questId))
            {
                return quests.RestartQuest(questId);
            }

            return quests.StartNewQuest(questId);
        }

        // PORTED_RVA: 0x5e13ed0
        private void CallChanged()
        {
            Changed();
        }

        // PORTED_RVA: 0x5e15c0c
        private void CallActiveEncounterCompleted(string locationId, string questId, int bossPoints, double additionalResourceAmount)
        {
            ActiveEncounterCompleted(_description, new ValueTuple<string, string, int, double>(locationId, questId, bossPoints, additionalResourceAmount));
        }

        // PORTED_RVA: 0x5e1632c
        private void CallActiveEncounterCancelled(string locationId, string questId)
        {
            ActiveEncounterCancelled(_description, new ValueTuple<string, string>(locationId, questId));
        }

        // PORTED_RVA: 0x5e15cd0
        private void CallActiveEncounterExpired(string locationId, string questId)
        {
            ActiveEncounterExpired(_description, new ValueTuple<string, string>(locationId, questId));
        }

        // PORTED_RVA: 0x5e15520
        private void CallBossAccessUnlocked(BossAccessUnlockMethod method)
        {
            BossAccessUnlocked(method);
        }

        // PORTED_RVA: 0x5e16604
        private static ValueTuple<string, string> ParseEncounterUid(string encounterId)
        {
            string[] parts = encounterId.Split(EncounterUidSeparator);
            return new ValueTuple<string, string>(parts[0], parts[1]);
        }

        // PORTED_RVA: 0x5e16698
        private static string CreateEncounterUid(string locationId, string questId)
        {
            return string.Format("{0}{1}{2}", locationId, EncounterUidSeparator, questId);
        }

        // PORTED_RVA: 0x5e1671c
        void IStageModel.Detach()
        {
            _context.Player.QuestsCollection.CancelEvent -= OnQuestCancelled;
            _context.Player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
            _context.Player.GlobalMapMovement.EnteredLocation -= OnLocationEntered;
            _globalMapEventsHandler.ExternalEventEnded -= OnGlobalMapExternalEventsEnded;
            _globalMapEventsHandler.VisitedLocationDespawned -= OnVisitedLocationDespawned;
            CancelActiveEncounters(true);
        }

        // PORTED_RVA: 0x5e1513c
        private bool TryGetEncounterDescription(string locationId, string questId, out RegionalEncounterDescription encounter)
        {
            encounter = null;
            if (!_description.EncountersProvider.LocationsPool.TryGetValue(locationId, out RegionalLocationDescription location))
            {
                return false;
            }

            return location.EncountersPool.TryGetValue(questId, out encounter);
        }

        // PORTED_RVA: 0x5e1521c
        private int RollEncounterLevel(string locationId, string questId, RegionalEncounterDescription encounter)
        {
            int range = encounter.LevelTo - encounter.LevelFrom + 1;
            if (range <= 1)
            {
                return encounter.LevelFrom;
            }

            IGlobalTimer resetTimer = _description.GetEncountersResetTimer(_context);
            int periodsCount = resetTimer != null ? resetTimer.GetNowPeriodsCount() : 0;
            string seedKey = string.Concat(_context.Player.Uid, locationId, questId);
            return SeedHash.Of(seedKey, periodsCount) % range + encounter.LevelFrom;
        }

        // PORTED_RVA: 0x5e16958
        // PORTED_RVA: 0x5e16e24
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            _progress.Serialize(writer);
            writer.NextValue();
            SerializationUtils.WriteCustomKeyValue(
                writer,
                "active_encounters",
                _activeEncounters.Select(encounter => CreateEncounterUid(encounter.Key, encounter.Value)).ToList());
            writer.NextValue();
            SerializationUtils.WriteCustomKeyValue(writer, "opened_levels", _openedLevels);
            writer.WriteDictionaryEnd();
        }
    }
}
