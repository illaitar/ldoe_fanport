// PORTED_CLASS: LocalPackages.Producer.Tasks.RunSpawnerTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Location.Spawners;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class RunSpawnerTask : ProducerTask<RunSpawnerTaskDescription>
    {
        // PORTED_RVA: 0x48d83fc
        public override bool IsInstant => true;

        // PORTED_RVA: 0x48d839c
        public RunSpawnerTask(RunSpawnerTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x48d8404
        protected override void OnStart()
        {
            string spawnerId = Description.SpawnerId.Read(Values);
            if (string.IsNullOrEmpty(spawnerId))
            {
                Fail();
                return;
            }

            LocationModel location = Context.Location;
            if (location == null)
            {
                Fail();
                return;
            }

            if (!string.IsNullOrEmpty(Description.Location) && location.Description.Id != Description.Location)
            {
                Fail();
                return;
            }

            if (!location.Description.Spawners.TryGetValue(spawnerId, out ISpawnerDescription spawner) || !spawner.IsOnRequest)
            {
                Fail();
                return;
            }

            location.RunSpawner(spawnerId, Description.Serialized);
            Complete();
        }
    }
}
