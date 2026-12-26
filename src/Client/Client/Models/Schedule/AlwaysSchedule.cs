// PORTED_CLASS: Client.Models.Schedule.AlwaysSchedule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Client.Models.Schedule
{
    internal sealed class AlwaysSchedule : ScheduleBase
    {
        // PORTED_RVA: 0x4a2b610
        public AlwaysSchedule(IDictionary<string, object> schedule)
            : base(schedule)
        {
        }

        // PORTED_RVA: 0x4a2b94c
        protected override double GenerateStart(IEntity entity, IArguments arguments)
        {
            return 0d;
        }

        // PORTED_RVA: 0x4a2b954
        protected override bool IsActive(IEntity entity, IArguments arguments)
        {
            return true;
        }

        // PORTED_RVA: 0x4a2b95c
        protected override bool IsVisible(IEntity entity, IArguments arguments)
        {
            return true;
        }
    }
}
