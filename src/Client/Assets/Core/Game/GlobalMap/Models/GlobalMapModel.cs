// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapModel
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapModel : global::Assets.Core.Models.Entity.Entity
    {
        private readonly global::Assets.Core.Models.TsNow.ITsNow _tsNow;
        private readonly global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription _description;
        private readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Models.Users.LocationModel> _locations = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Models.Users.LocationModel>();
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.Users.LocationModel> _locationsBuffer = new global::System.Collections.Generic.List<global::Assets.Core.Models.Users.LocationModel>();

        // PORTED_RVA: 0x4844b54
        public global::System.Collections.Generic.HashSet<string> Actions { get; }

        public global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription Description
        {
            // PORTED_RVA: 0x4844b5c
            get => _description;
        }

        public global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.Users.LocationModel> ExistLocations
        {
            // PORTED_RVA: 0x4844b64
            get => _locations.Values;
        }

        // PORTED_RVA: 0x4844bb4
        public GlobalMapModel(string id, global::Assets.Core.Models.Entity.EntityContext context, global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription description, global::Assets.Core.Models.TsNow.ITsNow tsNow, global::System.Collections.Generic.IDictionary<string, object> initNode, global::Assets.Core.Models.Users.Player player)
            : base(id, context)
        {
            _tsNow = tsNow;
            _description = description;
            Actions = new global::System.Collections.Generic.HashSet<string>();
            global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Models.Location.LocationDescription> locations = context.References.Locations;
            foreach (string key in initNode.Keys)
            {
                if (locations.TryGetValue(key, out global::Assets.Core.Models.Location.LocationDescription locationDescription))
                {
                    global::System.Collections.Generic.IDictionary<string, object> rawNode = initNode.TryGetNode(key);
                    if (!CheckToDeleteCauseNonSerializable(locationDescription, context) && !CheckToDeleteCauseGenerationState(context.References, key, rawNode))
                    {
                        global::Assets.Core.Models.Users.LocationModel locationModel = Build(player, locationDescription, rawNode);
                        _locations.Add(key, locationModel);
                        AttachLocation(locationModel);
                        if (locationModel.Version.GetValue() < locationDescription.Version)
                        {
                            ReloadAllLocationLevels(player, locationDescription);
                            locationModel.SetVersion(locationDescription.Version);
                        }
                        else if (CheckBuilderUpdateLocation(locationDescription, locationModel))
                        {
                            ReloadBuilderLocation(key);
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x48451f4
        private bool CheckToDeleteCauseNonSerializable(global::Assets.Core.Models.Location.LocationDescription locationDescription, global::Assets.Core.Models.Entity.EntityContext context)
        {
            return !locationDescription.Serializable && !locationDescription.IsOnItsGlobalPoint(context);
        }

        // PORTED_RVA: 0x4845230
        private static bool CheckToDeleteCauseGenerationState(global::Client.Models.References.References references, string locationId, global::System.Collections.Generic.IDictionary<string, object> rawLocationData)
        {
            return !references.LocationsView[locationId].AvoidToDeleteCauseGeneration && rawLocationData.GetInt("generation_state", 0) != 2;
        }

        // PORTED_RVA: 0x4845394
        private void ReloadAllLocationLevels(global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Location.LocationDescription locationDescription)
        {
            foreach (global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription desc in _description.Locations.Values)
            {
                global::System.Collections.Generic.IReadOnlyList<string> levelIds = desc.LevelIds;
                for (int i = 0; i < levelIds.Count; i++)
                {
                    if (levelIds[i] == locationDescription.Id)
                    {
                        ReloadLocation(player, desc.Id, i, null, false);
                        break;
                    }
                }
            }
        }

        // PORTED_RVA: 0x483ca40
        public bool LocationAlive(string globalMapLocationId, int level)
        {
            return _locations.ContainsKey(_description.Locations[globalMapLocationId].LevelIds[level]);
        }

        // PORTED_RVA: 0x483cb54
        public global::Assets.Core.Models.Users.LocationModel GetOrCreateLocation(global::Assets.Core.Models.Entity.IEntity player, string globalMapLocationId, int level)
        {
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription mapLocDesc = _description.Locations[globalMapLocationId];
            if (level == 0 && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled)
            {
                global::Assets.Core.Models.Users.LocationModel owLoc = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.TryBuildCellLocation(
                    this, player, mapLocDesc, level, (desc, node) => Build(player, desc, node));
                if (owLoc != null)
                {
                    if (_locations.TryGetValue(owLoc.Description.Id, out global::Assets.Core.Models.Users.LocationModel prev))
                    {
                        if (object.ReferenceEquals(prev, owLoc))
                        {
                            return owLoc;
                        }
                        DetachLocation(prev);
                    }
                    _locations[owLoc.Description.Id] = owLoc;
                    AttachLocation(owLoc);
                    return owLoc;
                }
            }

            global::Assets.Core.Models.Location.LocationDescription locationDescription = mapLocDesc.Levels[level];
            if (!_locations.TryGetValue(locationDescription.Id, out global::Assets.Core.Models.Users.LocationModel locationModel))
            {
                return GenerateLocation(player, globalMapLocationId, level, null);
            }
            if (CheckBuilderUpdateLocation(locationDescription, locationModel))
            {
                ReloadBuilderLocation(locationDescription.Id);
            }
            if (locationDescription.RemoveDeadCharacters)
            {
                locationModel.ClearDeadCharacters();
                locationModel.ClearStashedDeadCharacters();
            }
            if (locationDescription.RenewResourcesRequirement.Check(player, null))
            {
                locationModel.UpdateResources();
            }
            return locationModel;
        }

        // PORTED_RVA: 0x4845cdc
        public void TryToFreeLocation(string globalMapLocationId, bool force = false, bool clearStash = true)
        {
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription desc = _description.Locations[globalMapLocationId];
            for (int i = 0; i < desc.Levels.Count; i++)
            {
                TryToFreeLocation(_description.Locations[globalMapLocationId].Levels[i], force, clearStash);
            }
        }

        // PORTED_RVA: 0x4845fec
        public void TryToFreeLocation(string globalMapLocationId, int level, bool force = false, bool clearStash = true)
        {
            global::System.Collections.Generic.IReadOnlyList<string> levelIds = _description.Locations[globalMapLocationId].LevelIds;
            if ((uint)level >= (uint)levelIds.Count)
            {
                return;
            }
            string levelId = levelIds[level];
            if (!_locations.TryGetValue(levelId, out global::Assets.Core.Models.Users.LocationModel locationModel))
            {
                return;
            }
            if (!force && locationModel.Description.Serializable)
            {
                return;
            }
            if (clearStash && !locationModel.Description.KeepStash)
            {
                _context.Player.Stash.Clear(levelId);
            }
            _context.ProducerScopes?.NotifyLocationDestroyed(locationModel);
            DetachLocation(locationModel);
            _locations.Remove(levelId);
            MarkChanged();
        }

        // PORTED_RVA: 0x4845ea8
        public void TryToFreeLocation(global::Assets.Core.Models.Location.LocationDescription locationDescription, bool force = false, bool clearStash = true)
        {
            if (locationDescription.Serializable && !force)
            {
                return;
            }
            if (!_locations.ContainsKey(locationDescription.Id))
            {
                return;
            }
            global::Assets.Core.Models.Users.LocationModel locationModel = _locations[locationDescription.Id];
            if (clearStash && !locationDescription.KeepStash)
            {
                _context.Player.Stash.Clear(locationDescription.Id);
            }
            _context.ProducerScopes?.NotifyLocationDestroyed(locationModel);
            DetachLocation(locationModel);
            _locations.Remove(locationDescription.Id);
            MarkChanged();
        }

        // PORTED_RVA: 0x4846334
        public void ReloadLocation(global::Assets.Core.Models.Entity.IEntity player, string globalMapLocationId, global::System.Collections.Generic.IDictionary<string, object> initNode = null, bool forceGenerate = false)
        {
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription desc = _description.Locations[globalMapLocationId];
            for (int i = 0; i < desc.LevelIds.Count; i++)
            {
                ReloadLocation(player, desc.Id, i, initNode, forceGenerate);
            }
        }

        // PORTED_RVA: 0x48457d8
        public void ReloadLocation(global::Assets.Core.Models.Entity.IEntity player, string globalMapLocationId, int level, global::System.Collections.Generic.IDictionary<string, object> initNode, bool forceGenerate = false)
        {
            global::Assets.Core.Models.Location.LocationDescription locationDescription = _description.Locations[globalMapLocationId].Levels[level];
            if (_locations.TryGetValue(locationDescription.Id, out global::Assets.Core.Models.Users.LocationModel locationModel))
            {
                _context.ProducerScopes?.NotifyLocationDestroyed(locationModel);
                DetachLocation(locationModel);
                _locations.Remove(locationDescription.Id);
                GenerateLocation(player, globalMapLocationId, level, initNode);
            }
            else if (forceGenerate)
            {
                GenerateLocation(player, globalMapLocationId, level, initNode);
            }
        }

        // PORTED_RVA: 0x4845754
        private void ReloadBuilderLocation(string locationId)
        {
            if (_locations.TryGetValue(locationId, out global::Assets.Core.Models.Users.LocationModel locationModel))
            {
                locationModel.ReloadBuilder();
                MarkChanged();
            }
        }

        // PORTED_RVA: 0x4845990
        private global::Assets.Core.Models.Users.LocationModel GenerateLocation(global::Assets.Core.Models.Entity.IEntity player, string globalMapLocationId, int level, global::System.Collections.Generic.IDictionary<string, object> initNode)
        {
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription mapLocationDescription = _description.Locations[globalMapLocationId];
            global::Assets.Core.Models.Location.LocationDescription locationDescription = mapLocationDescription.Levels[level];
            global::Assets.Core.Models.Users.LocationModel locationModel = Build(player, locationDescription, initNode ?? EmptyRaw.Default);
            global::System.Collections.Generic.Dictionary<string, object> propertiesNode = locationModel.Context.Player.PlayerStorages.GetModel("location_creation_counts").PropertiesNode;
            propertiesNode[locationDescription.Id] = propertiesNode.GetInt(locationDescription.Id, 0) + 1;
            if (initNode == null)
            {
                locationModel.Init(global::Assets.Core.Models.Location.LocationScenarioRequestHelper.GetRequested(locationModel.Context.Player.PlayerStorages, locationDescription.Id));
                _context.AnalyticsManager.SendRaidStart(locationModel);
            }
            else
            {
                mapLocationDescription.LocationLoadedReward.Award(player, null);
            }
            _locations.Add(locationDescription.Id, locationModel);
            AttachLocation(locationModel);
            MarkChanged();
            return locationModel;
        }

        // PORTED_RVA: 0x484646c
        private global::Assets.Core.Models.Users.LocationModel GenerateLocation(global::Assets.Core.Models.Entity.IEntity player, string globalMapLocationId, string level, global::System.Collections.Generic.IDictionary<string, object> initNode)
        {
            int levelIndex = _description.Locations[globalMapLocationId].LevelAssociations[level];
            return GenerateLocation(player, globalMapLocationId, levelIndex, initNode);
        }

        // PORTED_RVA: 0x48452e0
        private global::Assets.Core.Models.Users.LocationModel Build(global::Assets.Core.Models.Entity.IEntity player, global::Assets.Core.Models.Location.LocationDescription description, global::System.Collections.Generic.IDictionary<string, object> initNode)
        {
            return new global::Assets.Core.Models.Users.LocationModel(description.Id, _context, player, _tsNow, initNode);
        }

        // PORTED_RVA: 0x4845660
        private bool CheckBuilderUpdateLocation(global::Assets.Core.Models.Location.LocationDescription locationDescription, global::Assets.Core.Models.Users.LocationModel locationModel)
        {
            double builderUpdatePeriod = locationDescription.BuilderUpdatePeriod;
            if (builderUpdatePeriod <= 0.0)
            {
                return false;
            }
            return _tsNow.Now - locationModel.LastUpdate >= builderUpdatePeriod;
        }

        // PORTED_RVA: 0x484537c
        private void AttachLocation(global::Assets.Core.Models.Users.LocationModel location)
        {
            location.Attach();
        }

        // PORTED_RVA: 0x4846254
        private void DetachLocation(global::Assets.Core.Models.Users.LocationModel location)
        {
            location.Detach();
        }

        // PORTED_RVA: 0x484652c
        public void AddAction(string actionId)
        {
            Actions.Add(actionId);
        }

        // PORTED_RVA: 0x4846584
        public bool TryRequestScenario(string locationId, string scenarioId, string ownerId, out string error)
        {
            return global::Assets.Core.Models.Location.LocationScenarioRequestHelper.TryRequest(_context.References.Locations, _context.Player.PlayerStorages, locationId, scenarioId, ownerId, out error);
        }

        // PORTED_RVA: 0x48465f0
        public bool ReleaseScenario(string locationId, string scenarioId, string ownerId)
        {
            return global::Assets.Core.Models.Location.LocationScenarioRequestHelper.Release(_context.Player.PlayerStorages, locationId, scenarioId, ownerId);
        }

        // PORTED_RVA: 0x484663c
        public bool TryGetLocation(string locationId, out global::Assets.Core.Models.Users.LocationModel locationModel)
        {
            return _locations.TryGetValue(locationId, out locationModel);
        }

        // PORTED_RVA: 0x484626c
        private void MarkChanged()
        {
            global::Assets.Core.Manager.CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x48466a4
        public override void Serialize(global::Assets.Core.Any.ISerializeWriter writer)
        {
            _locationsBuffer.AddRange(_locations.Values);
            writer.WriteDictionaryStart();
            for (int i = 0; i < _locationsBuffer.Count; i++)
            {
                global::Assets.Core.Models.Users.LocationModel locationModel = _locationsBuffer[i];
                if (i != 0)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(locationModel.Description.Id, (global::Assets.Core.Models.SerializableModels.ISerializableObject)locationModel);
            }
            writer.WriteDictionaryEnd();
            _locationsBuffer.Clear();
        }
    }
}
