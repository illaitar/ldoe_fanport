// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncountersModelProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Client.Models.Users.EventModel;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncountersModelProvider : BaseCoreController
    {
        public enum Filter
        {
            PoolEncounter = 0,
            ActiveEncounter = 1,
            ActiveBoss = 2,
            OnlyActive = 3,
            All = 4,
        }

        // PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncountersModelProvider/LocationUsedInfo
        public sealed class LocationUsedInfo
        {
            public readonly string LocationId;
            public readonly bool HasBoss;
            public bool Used;

            // PORTED_RVA: 0x5e0c700
            public LocationUsedInfo(string locationId, bool hasBoss, bool used)
            {
                LocationId = locationId;
                HasBoss = hasBoss;
                Used = used;
            }
        }

        private readonly EventModelStorage _eventModelStorage;
        private readonly HashSet<RegionalEncountersModel> _models;
        private readonly HashSet<RegionalEncountersModel> _availableModels;
        private readonly List<LocationUsedInfo> _locationUsedInfos;

        // PORTED_RVA: 0x5dfed40
        // PORTED_RVA: 0x5dfef20
        public event Action Changed = delegate { };

        // PORTED_RVA: 0x5dfdadc
        // PORTED_RVA: 0x5dfde90
        public event Action<RegionalEncountersModel> AvailableModelAdded = delegate { };

        // PORTED_RVA: 0x5dfdb8c
        // PORTED_RVA: 0x5dfdf40
        public event Action<RegionalEncountersModel> AvailableModelRemoved = delegate { };

        // PORTED_RVA: 0x5dfdc3c
        // PORTED_RVA: 0x5dfdff0
        public event Action<EncountersStageDescription, ValueTuple<string, string, int, double>> ActiveEncounterCompleted = delegate { };

        // PORTED_RVA: 0x5e0b550
        // PORTED_RVA: 0x5e0b600
        public event Action<EncountersStageDescription, ValueTuple<string, string>> ActiveEncounterCancelled = delegate { };

        // PORTED_RVA: 0x5e0b6b0
        // PORTED_RVA: 0x5e0b760
        public event Action<EncountersStageDescription, ValueTuple<string, string>> ActiveEncounterExpired = delegate { };

        public bool Inited
        {
            // PORTED_RVA: 0x5e0b810
            get => _inited;
        }

        // PORTED_RVA: 0x5e0b818
        public Descriptions<EventModelRuleDescription> EventModelRules { get; }

        public IReadOnlyCollection<RegionalEncountersModel> Models
        {
            // PORTED_RVA: 0x5e0b820
            get => _models;
        }

        public IReadOnlyCollection<RegionalEncountersModel> AvailableModels
        {
            // PORTED_RVA: 0x5e0b828
            get => _availableModels;
        }

        // PORTED_RVA: 0x5e0b830
        public RegionalEncountersModelProvider(Descriptions<EventModelRuleDescription> eventModelRules, EventModelStorage eventModelStorage)
        {
            EventModelRules = eventModelRules;
            _eventModelStorage = eventModelStorage;
            _models = new HashSet<RegionalEncountersModel>();
            _availableModels = new HashSet<RegionalEncountersModel>();
            _locationUsedInfos = new List<LocationUsedInfo>();
        }

        // PORTED_RVA: 0x5e0bd2c
        protected override void OnActivate()
        {
            IEnumerable<RegionalEncountersModelDescription> descriptions = EventModelRules.Values
                .Select(description => description.ModelDescription)
                .OfType<RegionalEncountersModelDescription>();

            foreach (RegionalEncountersModelDescription description in descriptions)
            {
                RegionalEncountersModel model = _eventModelStorage.GetModel<RegionalEncountersModel>(description.Id);
                model.Changed += CallChanged;
                model.AvailableCompleted += OnModelAvailableCompleted;
                model.AvailableIncompleted += OnModelAvailableIncompleted;
                model.ActiveEncounterCompleted += CallActiveEncounterCompleted;
                model.ActiveEncounterCancelled += CallActiveEncounterCancelled;
                model.ActiveEncounterExpired += CallActiveEncounterExpired;

                if (model.Description.BossStage != null)
                {
                    string bossLocationId = model.Description.BossStage.Location;
                    bool used = TryGetAvailableModelByLocation(bossLocationId, Filter.ActiveBoss, out RegionalEncountersModel _, out string _);
                    _locationUsedInfos.Add(new LocationUsedInfo(bossLocationId, true, used));
                }

                foreach (string locationId in model.Description.EncountersStage.EncountersProvider.LocationsPool.Keys)
                {
                    bool used = TryGetAvailableModelByLocation(locationId, Filter.ActiveEncounter, out RegionalEncountersModel _, out string _);
                    _locationUsedInfos.Add(new LocationUsedInfo(locationId, false, used));
                }

                _models.Add(model);
                if (model.Available)
                {
                    _availableModels.Add(model);
                }
            }
        }

        // PORTED_RVA: 0x5e0c74c
        private void OnModelAvailableCompleted(RegionalEncountersModel model)
        {
            if (_availableModels.Add(model))
            {
                CallAvailableModelAdded(model);
            }
        }

        // PORTED_RVA: 0x5e0c7f0
        private void OnModelAvailableIncompleted(RegionalEncountersModel model)
        {
            if (_availableModels.Remove(model))
            {
                CallAvailableModelRemoved(model);
            }
        }

        // PORTED_RVA: 0x5e0c894
        protected override void OnDeactivate()
        {
            foreach (RegionalEncountersModel model in _models)
            {
                model.Changed -= CallChanged;
                model.AvailableCompleted -= OnModelAvailableCompleted;
                model.AvailableIncompleted -= OnModelAvailableIncompleted;
                model.ActiveEncounterCompleted -= CallActiveEncounterCompleted;
                model.ActiveEncounterCancelled -= CallActiveEncounterCancelled;
                model.ActiveEncounterExpired -= CallActiveEncounterExpired;
            }

            _models.Clear();
            _availableModels.Clear();
        }

        // PORTED_RVA: 0x5e0cc2c
        public IReadOnlyList<LocationUsedInfo> UpdateLocationUsedInfos()
        {
            foreach (LocationUsedInfo info in _locationUsedInfos)
            {
                info.Used = TryGetAvailableModelByLocation(
                    info.LocationId,
                    info.HasBoss ? Filter.ActiveBoss : Filter.ActiveEncounter,
                    out RegionalEncountersModel _,
                    out string _);
            }

            return _locationUsedInfos;
        }

        // PORTED_RVA: 0x5dfd328
        public bool TryGetAvailableModelByLocation(string locationId, Filter filter, out RegionalEncountersModel resultModel, out string questId)
        {
            resultModel = null;
            questId = null;

            foreach (RegionalEncountersModel model in _availableModels)
            {
                bool matched;
                switch (filter)
                {
                    case Filter.PoolEncounter:
                        matched = model.TryGetFirstEncounterByLocation(locationId, out questId);
                        break;
                    case Filter.ActiveEncounter:
                        matched = model.ActiveEncounters.TryGetValue(locationId, out questId);
                        break;
                    case Filter.ActiveBoss:
                        matched = model.TryGetBossEncounterByLocation(locationId, out questId);
                        break;
                    case Filter.OnlyActive:
                        matched = model.ActiveEncounters.TryGetValue(locationId, out questId)
                            || model.TryGetBossEncounterByLocation(locationId, out questId);
                        break;
                    case Filter.All:
                        matched = model.TryGetFirstEncounterByLocation(locationId, out questId)
                            || model.ActiveEncounters.TryGetValue(locationId, out questId)
                            || model.TryGetBossEncounterByLocation(locationId, out questId);
                        break;
                    default:
                        continue;
                }

                if (matched)
                {
                    resultModel = model;
                    break;
                }
            }

            return resultModel != null;
        }

        // PORTED_RVA: 0x5e0cd90
        public int GetActiveEncounterLevel(string locationId)
        {
            if (TryGetAvailableModelByLocation(locationId, Filter.ActiveEncounter, out RegionalEncountersModel model, out string _))
            {
                return model.GetEncounterLevel(locationId);
            }

            foreach (RegionalEncountersModel availableModel in _availableModels)
            {
                if (availableModel.TryGetOpenedLevel(locationId, out int level))
                {
                    return level;
                }
            }

            return 0;
        }

        // PORTED_RVA: 0x5e0d0b4
        public void ReloadUnopenedActiveEncounterLevel(string locationId)
        {
            if (TryGetAvailableModelByLocation(locationId, Filter.ActiveEncounter, out RegionalEncountersModel model, out string _))
            {
                model.ReloadUnopenedEncounterLevel(locationId);
            }
        }

        // PORTED_RVA: 0x5e0d104
        public string GetEncounterViewKey(string locationId)
        {
            if (TryGetActiveEncounter(locationId, out RegionalEncountersModel model, out string _, out RegionalEncounterDescription encounter))
            {
                return GetViewKey(model, locationId, encounter, model.GetEncounterLevel(locationId));
            }

            foreach (RegionalEncountersModel availableModel in _availableModels)
            {
                if (availableModel.TryGetOpenedLevel(locationId, out int level)
                    && availableModel.Description.EncountersStage.EncountersProvider.LocationsPool.TryGetValue(locationId, out RegionalLocationDescription location)
                    && location.TryGetEncounterByLevel(level, out RegionalEncounterDescription encounterByLevel))
                {
                    return GetViewKey(availableModel, locationId, encounterByLevel, level);
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5e0d614
        private static string GetViewKey(RegionalEncountersModel model, string locationId, RegionalEncounterDescription encounter, int level)
        {
            if (!string.IsNullOrEmpty(encounter.ViewKey))
            {
                return encounter.ViewKey;
            }

            IReadOnlyList<string> levelIds = model.Context.Player.GlobalMapMovement.GlobalMapDescription.Locations[locationId].LevelIds;
            return level < levelIds.Count ? levelIds[level] : null;
        }

        // PORTED_RVA: 0x5e0d504
        private bool TryGetActiveEncounter(string locationId, out RegionalEncountersModel resultModel, out string resultQuestId, out RegionalEncounterDescription encounter)
        {
            encounter = null;
            if (!TryGetAvailableModelByLocation(locationId, Filter.ActiveEncounter, out resultModel, out resultQuestId))
            {
                return false;
            }

            if (!resultModel.Description.EncountersStage.EncountersProvider.LocationsPool.TryGetValue(locationId, out RegionalLocationDescription location))
            {
                return false;
            }

            return location.EncountersPool.TryGetValue(resultQuestId, out encounter);
        }

        // PORTED_RVA: 0x5e0c7d0
        private void CallAvailableModelAdded(RegionalEncountersModel model)
        {
            AvailableModelAdded(model);
        }

        // PORTED_RVA: 0x5e0c874
        private void CallAvailableModelRemoved(RegionalEncountersModel model)
        {
            AvailableModelRemoved(model);
        }

        // PORTED_RVA: 0x5e0d7c0
        private void CallActiveEncounterCompleted(EncountersStageDescription description, ValueTuple<string, string, int, double> encounterInfo)
        {
            ActiveEncounterCompleted(description, encounterInfo);
        }

        // PORTED_RVA: 0x5e0d7fc
        private void CallActiveEncounterCancelled(EncountersStageDescription description, ValueTuple<string, string> encounterInfo)
        {
            ActiveEncounterCancelled(description, encounterInfo);
        }

        // PORTED_RVA: 0x5e0d81c
        private void CallActiveEncounterExpired(EncountersStageDescription description, ValueTuple<string, string> encounterInfo)
        {
            ActiveEncounterExpired(description, encounterInfo);
        }

        // PORTED_RVA: 0x5e0d83c
        private void CallChanged()
        {
            Changed();
        }
    }
}
