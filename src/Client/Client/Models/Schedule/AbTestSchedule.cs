// PORTED_CLASS: Client.Models.Schedule.AbTestSchedule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;

namespace Client.Models.Schedule
{
    internal sealed class AbTestSchedule : WindowSchedule
    {
        // PORTED_CLASS: Client.Models.Schedule.AbTestSchedule.Arm
        private sealed class Arm
        {
            private readonly bool _isWindows;
            private readonly double[] _windows;
            private readonly bool _hasFixedAnchor;
            private readonly double _fixedAnchor;
            private readonly double _anchorOffsetSec;
            private readonly IAmount _seasonAnchor;
            private readonly double _periodSec;

            // PORTED_RVA: 0x4a2ab54
            public Arm(IDictionary<string, object> group)
            {
                if (group.GetString("type", string.Empty) == "windows")
                {
                    _isWindows = true;
                    _windows = group.GetDoubleList("windows").ToArray();
                    return;
                }
                IDictionary<string, object> anchorNode = group.TryGetNode("anchor");
                ScheduleHelper.ParseAnchor(anchorNode, out _hasFixedAnchor, out _fixedAnchor, out _anchorOffsetSec);
                if (!_hasFixedAnchor)
                {
                    _seasonAnchor = ScheduleHelper.BuildAmount(ScheduleHelper.External(ScheduleHelper.SeasonAnchorId));
                }
                _periodSec = ScheduleHelper.ParseDuration(group.GetString("period", string.Empty));
            }

            // PORTED_RVA: 0x4a2af08
            public double Start(IEntity entity, IArguments arguments, double activeSec, double now)
            {
                if (_isWindows)
                {
                    return ScheduleHelper.WindowChain(_windows, activeSec, now);
                }
                double anchor = _hasFixedAnchor
                    ? _fixedAnchor
                    : _seasonAnchor.Generate(entity, arguments) + _anchorOffsetSec;
                return ScheduleHelper.PeriodicBorder(anchor, _periodSec, activeSec, now);
            }
        }

        private readonly IRequirement _test;
        private readonly Arm _testArm;
        private readonly Arm _controlArm;

        // PORTED_RVA: 0x4a2a7d4
        public AbTestSchedule(IDictionary<string, object> schedule, string image)
            : base(schedule, image)
        {
            _test = ScheduleHelper.BuildRequirement(ScheduleHelper.External(schedule.GetString("test", string.Empty)));
            IDictionary<string, object> groups = schedule.TryGetNode("groups");
            _testArm = new Arm(groups.TryGetNode("test"));
            _controlArm = new Arm(groups.TryGetNode("control"));
        }

        // PORTED_RVA: 0x4a2acf8
        protected override double GenerateStart(IEntity entity, IArguments arguments)
        {
            Arm arm = _test.Check(entity, arguments) ? _testArm : _controlArm;
            return arm.Start(entity, arguments, ActiveSec, Now(entity));
        }
    }
}
