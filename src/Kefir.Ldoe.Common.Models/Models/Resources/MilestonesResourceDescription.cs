// PORTED_CLASS: Models.Resources.MilestonesResourceDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;
using Models.Model.Ratings.Schedule;

namespace Models.Resources
{
    public sealed class MilestonesResourceDescription : Typed, IMilestonesResourceDescription, IScheduledVersionedResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        private readonly string SourceResource;
        private readonly string Operation;

        // PORTED_RVA: 0x8af552c
        public ISchedule Schedule { get; }

        // PORTED_RVA: 0x8af5534
        public long Version { get; }

        // PORTED_RVA: 0x8af553c
        public IReadOnlyList<int> Thresholds { get; }

        // PORTED_RVA: 0x8af5544
        public IReadOnlyList<int> Rewards { get; }

        // PORTED_RVA: 0x8af554c
        public int StepsCount { get; }

        // PORTED_RVA: 0x8adb0f4
        public MilestonesResourceDescription(IDescriptionReader reader)
            : base(reader.Id, reader.GetNode("type").AsString())
        {
            Schedule = ScheduleBase.BuildSchedule(reader.GetNode("schedule"));
            Version = reader.TryGetNode("version").AsLong(0L);
            Thresholds = reader.GetNode("thresholds").AsIntList().ToList();
            Rewards = reader.GetNode("rewards").AsIntList().ToList();
            StepsCount = Math.Min(Thresholds.Count, Rewards.Count);
            IDescriptionReader sourceNode = reader.GetNode("source");
            SourceResource = sourceNode.GetNode("resource").AsString();
            Operation = sourceNode.GetNode("operation").AsString();
        }
    }
}
