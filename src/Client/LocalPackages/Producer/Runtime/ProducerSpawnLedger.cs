// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerSpawnLedger
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerSpawnLedger
    {
        private readonly IProducerContext _context;
        private readonly ProducerNodeSet _nodes;

        // PORTED_RVA: 0x5f0d390
        public ProducerSpawnLedger(IProducerContext context, ProducerNodeSet nodes)
        {
            _context = context;
            _nodes = nodes;
        }

        // PORTED_RVA: 0x5f0d3d4
        public int CountAlive(string group, ProducerBranch? within = null)
        {
            SpawnedEntitiesTracker tracker = _context?.EntityTracker;
            if (tracker == null)
                return 0;

            IReadOnlyList<SpawnedEntity> spawns = group == null ? tracker.Spawned : tracker.SpawnedInGroup(group);
            int count = 0;
            string lastNodeId = null;
            ProducerTask lastTask = null;

            for (int i = 0; i < spawns.Count; i++)
            {
                SpawnedEntity spawn = spawns[i];
                if (i == 0 || !string.Equals(spawn.NodeId, lastNodeId, StringComparison.Ordinal))
                {
                    lastNodeId = spawn.NodeId;
                    lastTask = _nodes.Find(lastNodeId);
                }

                if (lastTask == null)
                    continue;

                if (within.HasValue && !within.Value.Contains(lastTask.RuntimeIndex))
                    continue;

                if (lastTask.IsSpawnAlive(spawn))
                    count++;
            }

            return count;
        }

        // PORTED_RVA: 0x5f0d748
        public void CleanupBranch(ProducerBranch branch)
        {
            SpawnedEntitiesTracker tracker = _context?.EntityTracker;
            if (tracker == null)
                return;

            IReadOnlyList<SpawnedEntity> spawns = tracker.Spawned;
            List<SpawnedEntity> toRemove = null;

            for (int i = 0; i < spawns.Count; i++)
            {
                SpawnedEntity spawn = spawns[i];
                ProducerTask task = _nodes.Find(spawn.NodeId);
                if (task != null && branch.Contains(task.RuntimeIndex))
                {
                    if (spawn.CleanupOnEnd)
                        task.ReleaseSpawn(spawn);

                    if (toRemove == null)
                        toRemove = new List<SpawnedEntity>();

                    toRemove.Add(spawn);
                }
            }

            if (toRemove != null)
            {
                foreach (SpawnedEntity spawn in toRemove)
                    tracker.Untrack(spawn);
            }
        }

        // PORTED_RVA: 0x5f0ddc0
        public void CleanupRunEnd()
        {
            SpawnedEntitiesTracker tracker = _context?.EntityTracker;
            if (tracker == null)
                return;

            IReadOnlyList<SpawnedEntity> spawns = tracker.Spawned;
            for (int i = 0; i < spawns.Count; i++)
            {
                SpawnedEntity spawn = spawns[i];
                if (spawn.CleanupOnEnd)
                {
                    ProducerTask task = _nodes.Find(spawn.NodeId);
                    if (task != null)
                        task.ReleaseSpawn(spawn);
                }
            }

            tracker.ClearAll();
        }
    }
}
