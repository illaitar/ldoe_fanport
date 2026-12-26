// PORTED_CLASS: Models.Resources.ScheduledVersionedResourceDescription
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;
using Models.Model.Ratings.Schedule;

namespace Models.Resources
{
    public sealed class ScheduledVersionedResourceDescription : Typed, IScheduledVersionedResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8af6084
        public ISchedule Schedule { get; }

        // PORTED_RVA: 0x8af608c
        public long Version { get; }

        // PORTED_RVA: 0x8adad7c
        public ScheduledVersionedResourceDescription(IDescriptionReader reader)
            : base(reader.Id, reader.GetNode("type").AsString())
        {
            Schedule = ScheduleBase.BuildSchedule(reader.GetNode("schedule"));
            Version = reader.TryGetNode("version").AsLong(0L);
        }
    }
}
