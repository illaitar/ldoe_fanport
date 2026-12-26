// PORTED_CLASS: Client.Models.Schedule.PhasedSchedule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Client.Models.Schedule
{
    internal sealed class PhasedSchedule : WindowSchedule
    {
        private readonly double[] _launchAfterSec;
        private readonly double[] _launchActiveSec;

        // PORTED_RVA: 0x4a2c48c
        public PhasedSchedule(IDictionary<string, object> schedule, string image)
            : base(schedule, image)
        {
            IList<IDictionary<string, object>> launches = schedule.GetNodeList("launches");
            _launchAfterSec = new double[launches.Count];
            _launchActiveSec = new double[launches.Count];
            string defaultActive = schedule.GetString("active", schedule.GetString("period", string.Empty));
            for (int i = 0; i < launches.Count; i++)
            {
                _launchAfterSec[i] = ScheduleHelper.ParseDuration(launches[i].GetString("after", string.Empty));
                _launchActiveSec[i] = ScheduleHelper.ParseDuration(launches[i].GetString("active", defaultActive));
            }
        }

        // PORTED_RVA: 0x4a2c854
        protected override double GenerateStart(IEntity entity, IArguments arguments)
        {
            double anchor = Anchor(entity, arguments);
            double now = Now(entity);
            double min = double.MaxValue;
            for (int i = 0; i < _launchAfterSec.Length; i++)
            {
                double start = ScheduleHelper.PeriodicBorder(anchor + _launchAfterSec[i], PeriodSec, _launchActiveSec[i], now);
                if (start < min)
                {
                    min = start;
                }
            }
            return min;
        }

        // PORTED_RVA: 0x4a2c960
        protected override double GenerateEnd(IEntity entity, IArguments arguments)
        {
            double anchor = Anchor(entity, arguments);
            double now = Now(entity);
            double min = double.MaxValue;
            for (int i = 0; i < _launchAfterSec.Length; i++)
            {
                double start = ScheduleHelper.PeriodicBorder(anchor + _launchAfterSec[i], PeriodSec, _launchActiveSec[i], now);
                double end = start + ScheduleHelper.InclusiveActive(_launchActiveSec[i]);
                if (end < min)
                {
                    min = end;
                }
            }
            return min;
        }
    }
}
