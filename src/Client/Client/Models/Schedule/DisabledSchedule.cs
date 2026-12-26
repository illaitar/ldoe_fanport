// PORTED_CLASS: Client.Models.Schedule.DisabledSchedule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Client.Models.Schedule
{
    internal sealed class DisabledSchedule : ScheduleBase
    {
        // PORTED_RVA: 0x4a2bba8
        public DisabledSchedule(IDictionary<string, object> schedule)
            : base(schedule)
        {
        }

        // PORTED_RVA: 0x4a2bbac
        protected override double GenerateStart(IEntity entity, IArguments arguments)
        {
            return 0d;
        }

        // PORTED_RVA: 0x4a2bbb4
        protected override double GenerateEnd(IEntity entity, IArguments arguments)
        {
            return 0d;
        }

        // PORTED_RVA: 0x4a2bbbc
        protected override bool IsActive(IEntity entity, IArguments arguments)
        {
            return false;
        }

        // PORTED_RVA: 0x4a2bbc4
        protected override bool IsVisible(IEntity entity, IArguments arguments)
        {
            return false;
        }
    }
}
