// PORTED_CLASS: Client.Models.Schedule.SeriesSchedule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Client.Models.Schedule
{
    internal sealed class SeriesSchedule : WindowSchedule
    {
        private readonly int _count;

        // PORTED_RVA: 0x4a2cdd4
        public SeriesSchedule(IDictionary<string, object> schedule, string image)
            : base(schedule, image)
        {
            _count = schedule.GetInt("count", 0);
        }

        // PORTED_RVA: 0x4a2ce4c
        protected override double GenerateStart(IEntity entity, IArguments arguments)
        {
            double anchor = Anchor(entity, arguments);
            double[] starts = new double[_count];
            for (int i = 0; i < _count; i++)
            {
                starts[i] = anchor + PeriodSec * i;
            }
            return ScheduleHelper.WindowChain(starts, ActiveSec, Now(entity));
        }
    }
}
