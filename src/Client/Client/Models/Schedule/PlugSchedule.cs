// PORTED_CLASS: Client.Models.Schedule.PlugSchedule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;

namespace Client.Models.Schedule
{
    internal sealed class PlugSchedule : ScheduleBase
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x4a2ca94
        public PlugSchedule(IDictionary<string, object> schedule)
            : base(schedule)
        {
            _requirement = ScheduleHelper.BuildRequirement(ScheduleHelper.External(schedule.GetString("requirement", string.Empty)));
        }

        // PORTED_RVA: 0x4a2cb28
        protected override double GenerateStart(IEntity entity, IArguments arguments)
        {
            return 0d;
        }

        // PORTED_RVA: 0x4a2cb30
        protected override bool IsActive(IEntity entity, IArguments arguments)
        {
            return !_requirement.Check(entity, arguments);
        }

        // PORTED_RVA: 0x4a2cbf4
        protected override bool IsVisible(IEntity entity, IArguments arguments)
        {
            return !_requirement.Check(entity, arguments);
        }
    }
}
