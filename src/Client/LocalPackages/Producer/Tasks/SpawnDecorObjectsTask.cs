// PORTED_CLASS: LocalPackages.Producer.Tasks.SpawnDecorObjectsTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Threading;
using Assets.Core.Models.DecorObjects;
using Assets.Core.Models.Users;
using Client.Models.References;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class SpawnDecorObjectsTask : ProducerTask<SpawnDecorObjectsTaskDescription>
    {
        private const string ModelKey = "decor_model";
        private static int _spawnCounter;

        // PORTED_RVA: 0x48db80c
        public override bool IsInstant => true;

        // PORTED_RVA: 0x48db7ac
        public SpawnDecorObjectsTask(SpawnDecorObjectsTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x48db814
        protected override void OnStart()
        {
            LocationModel location = Context.Location;
            if (location != null)
            {
                References references = Context.EntityContext?.References;
                if (references != null)
                {
                    foreach (DecorObjectSpawnEntryData entry in Description.Entries)
                    {
                        if (string.IsNullOrEmpty(entry.DecorObjectId) ||
                            !references.LocationDecorObjectViews.ContainsKey(entry.DecorObjectId))
                        {
                            continue;
                        }

                        if (!string.IsNullOrEmpty(entry.PoiId) &&
                            !location.ActiveMajorMinorPointsOfInterests.ContainsKey(entry.PoiId))
                        {
                            continue;
                        }

                        DecorObjectModel model = location.SpawnHelper.AddDecorObject(
                            entry.DecorObjectId,
                            entry.Position,
                            entry.Rotation,
                            entry.PoiId);

                        SpawnedEntity spawn = new SpawnedEntity
                        {
                            NodeId = Description.Id,
                            CleanupOnEnd = Description.CleanupOnEnd,
                            CleanupOnLeave = Description.CleanupOnLeave,
                            LocationId = location.Description?.Id,
                            Uid = string.Format("decor_{0}", Interlocked.Increment(ref _spawnCounter)),
                            Data = new Dictionary<string, object>
                            {
                                [ModelKey] = model
                            },
                            Location = location
                        };
                        TrackSpawn(spawn);
                    }

                    _ = LogsTrace;
                    Complete();
                    return;
                }
            }

            Fail();
        }

        // PORTED_RVA: 0x48dbe3c
        internal override void CleanupSpawn(SpawnedEntity spawn)
        {
            if (spawn.Data != null &&
                spawn.Data.TryGetValue(ModelKey, out object rawModel) &&
                rawModel is DecorObjectModel model &&
                spawn.Location != null)
            {
                spawn.Location.DecorObjects.Remove(model);
            }
        }
    }
}
