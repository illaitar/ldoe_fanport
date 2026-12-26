// PORTED_CLASS: LocalPackages.Producer.Tasks.SpawnStatsTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class SpawnStatsTask : ProducerNumericValueTask<SpawnStatsTaskDescription>
    {
        // PORTED_RVA: 0x48dd138
        public SpawnStatsTask(SpawnStatsTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x48dd198
        public override bool TryEvaluateNumericValue(FlowPort port, out NumericValue value)
        {
            value = default;
            SpawnedEntitiesTracker tracker = Context?.EntityTracker;
            if (tracker == null)
            {
                return false;
            }

            string rawGroup = Values.Read("group", Description.Group);
            string group = string.IsNullOrEmpty(rawGroup) ? null : rawGroup;

            int count;
            if (port.Equals(SpawnStatsTaskDescription.SpawnedValuePort))
            {
                count = group == null ? tracker.SpawnedCount : tracker.SpawnedInGroup(group).Count;
            }
            else if (port.Equals(SpawnStatsTaskDescription.KilledValuePort))
            {
                count = tracker.KilledCount(group);
            }
            else if (port.Equals(SpawnStatsTaskDescription.AliveValuePort))
            {
                if (RuntimeProducer == null)
                {
                    return false;
                }

                count = group == null ? RuntimeProducer.AliveCountAll() : RuntimeProducer.AliveCount(group);
            }
            else
            {
                return false;
            }

            value = new NumericValue(count);
            return true;
        }
    }
}
