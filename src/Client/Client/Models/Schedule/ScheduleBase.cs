// PORTED_CLASS: Client.Models.Schedule.ScheduleBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Preview;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;

namespace Client.Models.Schedule
{
    internal abstract class ScheduleBase : ISchedule
    {
        protected readonly double PeriodSec;
        protected readonly double ActiveSec;
        protected readonly double PreviewSec;
        private readonly IRequirement _access;

        // PORTED_RVA: 0x4a2ccb8
        public IAmount StartTsAmount { get; }

        // PORTED_RVA: 0x4a2ccc0
        public IAmount EndTsAmount { get; }

        // PORTED_RVA: 0x4a2ccc8
        public IRequirement ActiveRequirement { get; }

        // PORTED_RVA: 0x4a2ccd0
        public IRequirement VisibleRequirement { get; }

        // PORTED_RVA: 0x4a2ccd8
        public virtual IPreviewEventDescription PreviewEventDescription => null;

        // PORTED_RVA: 0x4a2b614
        protected ScheduleBase(IDictionary<string, object> schedule)
        {
            PeriodSec = ScheduleHelper.ParseDuration(schedule.GetString("period", string.Empty));
            ActiveSec = ScheduleHelper.ParseDuration(schedule.GetString("active", schedule.GetString("period", string.Empty)));
            PreviewSec = ScheduleHelper.ParseDuration(schedule.GetString("preview", "5d"));
            string access = schedule.GetString("access", string.Empty);
            if (!string.IsNullOrEmpty(access))
            {
                _access = ScheduleHelper.BuildRequirement(ScheduleHelper.External(access));
            }
            StartTsAmount = new DelegateAmount("schedule_start_ts", GenerateStart);
            EndTsAmount = new DelegateAmount("schedule_end_ts", GenerateEnd);
            ActiveRequirement = new DelegateRequirement("schedule_active", IsActive);
            VisibleRequirement = new DelegateRequirement("schedule_visible", IsVisible);
        }

        protected abstract double GenerateStart(IEntity entity, IArguments arguments);

        // PORTED_RVA: 0x4a2cce0
        protected virtual double GenerateEnd(IEntity entity, IArguments arguments)
        {
            return GenerateStart(entity, arguments) + ScheduleHelper.InclusiveActive(ActiveSec);
        }

        protected abstract bool IsActive(IEntity entity, IArguments arguments);

        protected abstract bool IsVisible(IEntity entity, IArguments arguments);

        // PORTED_RVA: 0x4a2c2dc
        protected bool CheckAccess(IEntity entity, IArguments arguments)
        {
            return _access == null || _access.Check(entity, arguments);
        }

        // PORTED_RVA: 0x4a2adf4
        protected static double Now(IEntity entity)
        {
            return entity.Context.TsNow.Now;
        }
    }
}
