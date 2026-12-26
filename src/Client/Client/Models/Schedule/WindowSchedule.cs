// PORTED_CLASS: Client.Models.Schedule.WindowSchedule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Preview;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Client.Models.Schedule
{
    internal abstract class WindowSchedule : ScheduleBase
    {
        private const string _previewPrefab = "prefab_CalendarEventItem";
        private const int _previewSortOrder = 50;
        private readonly bool _hasFixedAnchor;
        private readonly double _fixedAnchor;
        private readonly double _anchorOffsetSec;
        private readonly IAmount _seasonAnchor;
        private readonly IPreviewEventDescription _preview;

        // PORTED_RVA: 0x4a2cf2c
        public override IPreviewEventDescription PreviewEventDescription => _preview;

        // PORTED_RVA: 0x4a2a944
        protected WindowSchedule(IDictionary<string, object> schedule, string image)
            : base(schedule)
        {
            IDictionary<string, object> anchorNode = schedule.TryGetNode("anchor");
            ScheduleHelper.ParseAnchor(anchorNode, out _hasFixedAnchor, out _fixedAnchor, out _anchorOffsetSec);
            if (anchorNode != null && !_hasFixedAnchor)
            {
                _seasonAnchor = ScheduleHelper.BuildAmount(ScheduleHelper.External(ScheduleHelper.SeasonAnchorId));
            }
            _preview = BuildPreview(image);
        }

        // PORTED_RVA: 0x4a2b9fc
        protected double Anchor(IEntity entity, IArguments arguments)
        {
            if (_hasFixedAnchor)
            {
                return _fixedAnchor;
            }
            return _seasonAnchor.Generate(entity, arguments) + _anchorOffsetSec;
        }

        // PORTED_RVA: 0x4a2d110
        protected override bool IsActive(IEntity entity, IArguments arguments)
        {
            double now = Now(entity);
            return now > GenerateStart(entity, arguments) && now < GenerateEnd(entity, arguments);
        }

        // PORTED_RVA: 0x4a2d18c
        protected override bool IsVisible(IEntity entity, IArguments arguments)
        {
            double now = Now(entity);
            if (now <= GenerateStart(entity, arguments) - PreviewSec || now >= GenerateEnd(entity, arguments))
            {
                return false;
            }
            return CheckAccess(entity, arguments);
        }

        // PORTED_RVA: 0x4a2cf34
        private IPreviewEventDescription BuildPreview(string image)
        {
            IAmount localTimezoneOffset = ScheduleHelper.BuildAmount(ScheduleHelper.LocalTimezoneOffset());
            return new SchedulePreviewEventDescription(
                image,
                _previewPrefab,
                _previewSortOrder,
                new DelegateAmount("schedule_preview_start_ts", (entity, arguments) => GenerateStart(entity, arguments) + localTimezoneOffset.Generate(entity, arguments)),
                new DelegateAmount("schedule_preview_end_ts", (entity, arguments) => GenerateEnd(entity, arguments) + localTimezoneOffset.Generate(entity, arguments)));
        }
    }
}
