// PORTED_CLASS: Client.Models.Schedule.ModelSchedule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;

namespace Client.Models.Schedule
{
    internal sealed class ModelSchedule : ScheduleBase
    {
        private readonly IAmount _modelBegin;
        private readonly IAmount _modelEnd;
        private readonly IRequirement _modelAvailable;
        private readonly IRequirement _modelSoon;

        // PORTED_RVA: 0x4a2bbcc
        public ModelSchedule(IDictionary<string, object> schedule)
            : base(schedule)
        {
            string model = schedule.GetString("model", string.Empty);
            string filter = schedule.GetString("filter", string.Empty);
            _modelBegin = ScheduleHelper.BuildAmount(ScheduleHelper.EventModel(model, "begin_ts"));
            _modelEnd = ScheduleHelper.BuildAmount(ScheduleHelper.EventModel(model, "end_ts"));
            _modelAvailable = ScheduleHelper.BuildRequirement(ScheduleHelper.EventModelAvailable(model, filter));
            _modelSoon = ScheduleHelper.BuildRequirement(ScheduleHelper.EventModelSoonAvailable(model));
        }

        // PORTED_RVA: 0x4a2c08c
        protected override double GenerateStart(IEntity entity, IArguments arguments)
        {
            return _modelBegin.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x4a2c144
        protected override double GenerateEnd(IEntity entity, IArguments arguments)
        {
            return _modelEnd.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x4a2c1fc
        protected override bool IsActive(IEntity entity, IArguments arguments)
        {
            return _modelAvailable.Check(entity, arguments) && CheckAccess(entity, arguments);
        }

        // PORTED_RVA: 0x4a2c3a4
        protected override bool IsVisible(IEntity entity, IArguments arguments)
        {
            return _modelSoon.Check(entity, arguments) && CheckAccess(entity, arguments);
        }
    }
}
