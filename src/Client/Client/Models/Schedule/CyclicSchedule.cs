// PORTED_CLASS: Client.Models.Schedule.CyclicSchedule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Client.Models.Schedule
{
    internal sealed class CyclicSchedule : WindowSchedule
    {
        // PORTED_RVA: 0x4a2b964
        public CyclicSchedule(IDictionary<string, object> schedule, string image)
            : base(schedule, image)
        {
        }

        // PORTED_RVA: 0x4a2b968
        protected override double GenerateStart(IEntity entity, IArguments arguments)
        {
            return ScheduleHelper.PeriodicBorder(Anchor(entity, arguments), PeriodSec, ActiveSec, Now(entity));
        }
    }
}
