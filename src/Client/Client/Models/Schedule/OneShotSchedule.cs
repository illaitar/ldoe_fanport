// PORTED_CLASS: Client.Models.Schedule.OneShotSchedule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Client.Models.Schedule
{
    internal sealed class OneShotSchedule : WindowSchedule
    {
        // PORTED_RVA: 0x4a2c484
        public OneShotSchedule(IDictionary<string, object> schedule, string image)
            : base(schedule, image)
        {
        }

        // PORTED_RVA: 0x4a2c488
        protected override double GenerateStart(IEntity entity, IArguments arguments)
        {
            return Anchor(entity, arguments);
        }
    }
}
