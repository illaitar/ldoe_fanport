// PORTED_CLASS: LocalPackages.Producer.Tasks.SpawnLocationObjectsTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class SpawnLocationObjectsTask : ProducerTask<SpawnLocationObjectsTaskDescription>
    {
        // PORTED_RVA: 0x48dc2f8
        public override bool IsInstant => true;

        // PORTED_RVA: 0x48dc298
        public SpawnLocationObjectsTask(SpawnLocationObjectsTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x48dc300
        protected override void OnStart()
        {
            LocationModel location = Context.Location;
            var references = Context.EntityContext?.References;
            if (location == null || references == null)
            {
                return;
            }

            foreach (LocationObjectSpawnEntryData entry in Description.Entries)
            {
                if (string.IsNullOrEmpty(entry.LocationObjectId))
                {
                    continue;
                }

                if (!references.LocationObjectDescriptions.ContainsKey(entry.LocationObjectId))
                {
                    continue;
                }

                if (!TryPlace(location, entry, out Vector3 position, out float rotation))
                {
                    continue;
                }

                var initNode = new Dictionary<string, object>
                {
                    {
                        "position",
                        new List<float> { position.x, position.y, position.z }
                    },
                    {
                        "rotation",
                        new List<float> { 0f, rotation, 0f }
                    }
                };

                LocationObjectModel model = location.LocationObjects.CreateItem(null, entry.LocationObjectId, initNode);
                if (model.TryGetProperty("position", out Vector3Property posProp))
                {
                    posProp.Value = position;
                }

                if (model.TryGetProperty("rotation", out Vector3Property rotProp))
                {
                    rotProp.Value = new Vector3(0f, rotation, 0f);
                }

                location.LocationObjects.AddItem(model, string.Empty, initNode);
                if (Description.CleanupOnEnd || Description.CleanupOnLeave)
                {
                    model.SetSerializable(false);
                }

                if (!location.LocationObjects.TryGetIndex(model, out string uid))
                {
                    continue;
                }

                var spawn = new SpawnedEntity
                {
                    NodeId = Description.Id,
                    CleanupOnEnd = Description.CleanupOnEnd,
                    CleanupOnLeave = Description.CleanupOnLeave,
                    LocationId = location.Description?.Id,
                    Uid = uid,
                    Location = location
                };
                TrackSpawn(spawn);
                Context.EntityTracker.WatchObject(spawn, model);

                if (TaskState != ProducerTaskState.Running)
                {
                    return;
                }

                if (!string.IsNullOrEmpty(entry.ProducerId))
                {
                    ProducerScope ownerScope = Context.EntityContext?.ProducerScopes?.ForOwner(model) ?? default;
                    OwnerScopedProducerLauncher.Start(Context, Description.Id, entry.ProducerId, ownerScope, uid);
                }
            }

            _ = LogsTrace;
            Complete();
        }

        // PORTED_RVA: 0x48dcfa4
        private bool TryPlace(LocationModel location, LocationObjectSpawnEntryData entry, out Vector3 position, out float rotation)
        {
            position = entry.Position;
            rotation = entry.Rotation;
            if (string.IsNullOrEmpty(entry.PoiId))
            {
                return true;
            }

            if (!location.ActiveMajorMinorPointsOfInterests.TryGetValue(entry.PoiId, out MajorMinorPointOfInterestModel poi))
            {
                return false;
            }

            position = poi.AdjustPosition(entry.Position);
            rotation = poi.AdjustRotation(entry.Rotation);
            return true;
        }

        // PORTED_RVA: 0x48dd0a0
        internal override void CleanupSpawn(SpawnedEntity spawn)
        {
            LocationModel location = spawn.Location;
            if (location == null || location.LocationObjects == null)
            {
                return;
            }

            if (location.LocationObjects.GetItem(spawn.Uid) != null)
            {
                location.LocationObjects.RemoveItem(spawn.Uid);
            }
        }
    }
}
