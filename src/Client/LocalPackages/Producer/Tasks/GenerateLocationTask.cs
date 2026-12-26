// PORTED_CLASS: LocalPackages.Producer.Tasks.GenerateLocationTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Location;
using Client.Models.References;
using Extensions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class GenerateLocationTask : ProducerTask<GenerateLocationTaskDescription>
    {
        private const string ProducerLocationsKey = "producer_locations";

        private string _locationId;
        private string _locationName;
        private string _eventId;
        private string _pointsGroupId;
        private GlobalMapLocationDescription _globalMapLocationDesc;
        private GlobalMapMovement _globalMapMovement;
        private References _references;
        private bool _registeredInDescriptions;
        private SpawnedEntity _activeSpawn;

        // PORTED_RVA: 0x4796bc0
        public override bool IsInstant => true;

        // PORTED_RVA: 0x4796b60
        public GenerateLocationTask(GenerateLocationTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4796bc8
        protected override void OnStart()
        {
            if (Description.LocationConfig == null
                || Description.LocationConfig.Count == 0
                || Description.SpawnPoints == null
                || Description.SpawnPoints.Count == 0)
            {
                Fail();
                return;
            }

            _globalMapMovement = Context.EntityContext?.Player?.GlobalMapMovement;
            if (_globalMapMovement == null)
            {
                Fail();
                return;
            }

            _locationName = string.IsNullOrEmpty(Description.LocationName)
                ? Description.Id
                : Description.LocationName;
            _locationId = string.Format("producer_loc_{0}_{1}", Description.Id, GetHashCode());
            _eventId = _locationId + "_evt";
            _pointsGroupId = _locationId + "_pts";

            _references = Context.EntityContext?.References;
            if (_references == null)
            {
                Fail();
                return;
            }

            Dictionary<string, object> locationConfig = CloneObjectMap(Description.LocationConfig);
            EnsureDefaultResources(locationConfig);
            _references.Locations[_locationId] = new LocationDescription(_locationId, locationConfig);

            if (Description.LocationViewConfig != null && Description.LocationViewConfig.Count > 0)
            {
                Dictionary<string, object> viewConfig = CloneObjectMap(Description.LocationViewConfig);
                EnsureDefaultAmbientSounds(viewConfig);
                _references.LocationsView[_locationId] = new LocationViewDescription(_locationId, viewConfig);
            }

            int baseIndex = _globalMapMovement.GlobalMapDescription.MapPoints.Points.Count;
            foreach (Vector2 point in Description.SpawnPoints)
            {
                _globalMapMovement.GlobalMapDescription.MapPoints.Points.Add(point);
            }

            List<int> pointIndices = new List<int>(Description.SpawnPoints.Count);
            for (int i = 0; i < Description.SpawnPoints.Count; i++)
            {
                pointIndices.Add(baseIndex + i);
            }

            _globalMapMovement.GlobalMapDescription.MapPoints.Groups[_pointsGroupId] = pointIndices;

            List<int> freePoints = _globalMapMovement.MapPoints.GetFreePoints(_pointsGroupId);
            if (freePoints.Count == 0)
            {
                CleanupPartial();
                Fail();
                return;
            }

            int chosenPoint = freePoints[UnityEngine.Random.Range(0, freePoints.Count)];

            Dictionary<string, object> globalLocNode = new Dictionary<string, object>
            {
                { "type", "event" },
                { "levels", new List<object> { _locationId } },
                { "walk_requirement", new Dictionary<string, object> { { "type", "true" } } },
                { "run_requirement", new Dictionary<string, object> { { "type", "true" } } }
            };
            _globalMapLocationDesc = new GlobalMapLocationDescription(_locationId, globalLocNode);
            _globalMapMovement.GlobalMapDescription.Locations[_locationId] = _globalMapLocationDesc;

            Dictionary<string, object> globalViewNode = new Dictionary<string, object>
            {
                { "name", string.Empty },
                { "large_icon", "GlobalMap/Image_Forest_t1" },
                { "event", _eventId },
                { "event_3d_model", Description.Event3dModel },
                { "is_visible", true },
                { "hide_timer", true }
            };
            GlobalMapLocationViewDescription viewDesc = new GlobalMapLocationViewDescription(_locationId, globalViewNode);
            _references.GlobalMapsView[_globalMapMovement.GlobalMapDescription.Id].Locations[_locationId] = viewDesc;
            _registeredInDescriptions = true;

            _globalMapMovement.MapPoints.AssociateLocation(_globalMapLocationDesc, chosenPoint);
            RegisterLocation();

            _activeSpawn = new SpawnedEntity
            {
                NodeId = Description.Id,
                CleanupOnEnd = Description.CleanupOnEnd,
                LocationId = _locationId,
                Uid = _locationId,
                Data = new Dictionary<string, object>
                {
                    { "location_name", _locationName },
                    { "event_id", _eventId },
                    { "points_group_id", _pointsGroupId },
                    { "registered_in_descriptions", _registeredInDescriptions }
                }
            };
            TrackSpawn(_activeSpawn);
            _ = LogsTrace;
        }

        // PORTED_RVA: 0x47986f0
        private void RegisterLocation()
        {
            Dictionary<string, string> locations = Context.Get<Dictionary<string, string>>(ProducerLocationsKey);
            if (locations == null)
            {
                locations = new Dictionary<string, string>();
                Context.Set(ProducerLocationsKey, locations);
            }

            locations[_locationName] = _locationId;
        }

        // PORTED_RVA: 0x47988dc
        protected override void OnReset()
        {
            if (_activeSpawn != null)
            {
                CleanupSpawn(_activeSpawn);
            }
            else
            {
                UnregisterLocation();
            }

            _activeSpawn = null;
            _locationId = null;
            _locationName = null;
            _eventId = null;
            _pointsGroupId = null;
            _registeredInDescriptions = false;
            _globalMapLocationDesc = null;
            _globalMapMovement = null;
            _references = null;
        }

        // PORTED_RVA: 0x4798990
        private void UnregisterLocation()
        {
            if (string.IsNullOrEmpty(_locationName))
            {
                return;
            }

            Dictionary<string, string> locations = Context.Get<Dictionary<string, string>>(ProducerLocationsKey);
            if (locations != null
                && locations.TryGetValue(_locationName, out string existingId)
                && (string.IsNullOrEmpty(_locationId) || existingId == _locationId))
            {
                locations.Remove(_locationName);
            }
        }

        // PORTED_RVA: 0x4798b00
        internal override void CleanupSpawn(SpawnedEntity spawn)
        {
            if (spawn == null)
            {
                return;
            }

            string uid = spawn.Uid;
            string locationName = spawn.Data.GetString("location_name", string.Empty);
            string eventId = spawn.Data.GetString("event_id", string.Empty);
            string pointsGroupId = spawn.Data.GetString("points_group_id", string.Empty);
            bool registered = spawn.Data.GetBool("registered_in_descriptions", false);

            if (!string.IsNullOrEmpty(locationName))
            {
                Dictionary<string, string> locations = Context.Get<Dictionary<string, string>>(ProducerLocationsKey);
                locations?.Remove(locationName);
            }

            GlobalMapMovement gmm = Context.EntityContext?.Player?.GlobalMapMovement;
            References refs = Context.EntityContext?.References;
            if (gmm == null || refs == null)
            {
                return;
            }

            if (!gmm.GlobalMapDescription.Locations.TryGetValue(uid, out GlobalMapLocationDescription desc))
            {
                return;
            }

            gmm.MapPoints.FreeLocation(desc);
            if (registered)
            {
                refs.GlobalMapsView[gmm.GlobalMapDescription.Id].Locations.Remove(uid);
            }

            gmm.GlobalMapDescription.Locations.Remove(uid);
            gmm.Events.Remove(eventId);
            gmm.LocationEvents.Remove(uid);
            refs.Locations.Remove(uid);
            refs.LocationsView.Remove(uid);
            gmm.GlobalMapDescription.MapPoints.Groups.Remove(pointsGroupId);
            _ = LogsTrace;
        }

        // PORTED_RVA: 0x479800c
        private static void EnsureDefaultResources(IDictionary<string, object> config)
        {
            if (!config.TryGetValue("resources", out object rawResources)
                || !(rawResources is IDictionary<string, object> resources))
            {
                resources = new Dictionary<string, object>();
                config["resources"] = resources;
            }

            if (!resources.ContainsKey("danger_level"))
            {
                resources["danger_level"] = new Dictionary<string, object>
                {
                    { "type", "limited_resource" },
                    { "max_amount", 0 }
                };
            }
        }

        // PORTED_RVA: 0x4798338
        private static void EnsureDefaultAmbientSounds(IDictionary<string, object> viewConfig)
        {
            if (viewConfig.ContainsKey("ambient_sounds"))
            {
                return;
            }

            viewConfig["ambient_sounds"] = new List<object>
            {
                "sounds/abient_night",
                "sounds/abient_night"
            };
        }

        // PORTED_RVA: 0x4797cdc
        private static Dictionary<string, object> CloneObjectMap(IDictionary<string, object> source)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> kvp in source)
            {
                result[kvp.Key] = CloneRawValue(kvp.Value);
            }

            return result;
        }

        // PORTED_RVA: 0x47991f4
        private static object CloneRawValue(object value)
        {
            if (value is IDictionary<string, object> dict)
            {
                Dictionary<string, object> copy = new Dictionary<string, object>();
                foreach (KeyValuePair<string, object> kvp in dict)
                {
                    copy[kvp.Key] = CloneRawValue(kvp.Value);
                }

                return copy;
            }

            if (value is IDictionary nonGenericDict)
            {
                Dictionary<string, object> copy = new Dictionary<string, object>();
                foreach (DictionaryEntry entry in nonGenericDict)
                {
                    string key = entry.Key?.ToString();
                    if (!string.IsNullOrEmpty(key))
                    {
                        copy[key] = CloneRawValue(entry.Value);
                    }
                }

                return copy;
            }

            if (value is IList list && !(value is string))
            {
                List<object> copy = new List<object>();
                foreach (object item in list)
                {
                    copy.Add(CloneRawValue(item));
                }

                return copy;
            }

            return value;
        }

        // PORTED_RVA: 0x479859c
        private void CleanupPartial()
        {
            if (_references != null)
            {
                _references.Locations.Remove(_locationId);
                _references.LocationsView.Remove(_locationId);
            }

            _globalMapMovement?.GlobalMapDescription?.MapPoints?.Groups?.Remove(_pointsGroupId);
            _globalMapMovement = null;
            _references = null;
        }
    }
}
