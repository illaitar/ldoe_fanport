// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.EncounterLifetimeDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class EncounterLifetimeDescription
    {
        public enum StartTrigger
        {
            LocationEntered = 0,
            EncounterCompleted = 1,
        }

        // PORTED_RVA: 0x5dfff8c
        public double Duration { get; }

        // PORTED_RVA: 0x5dfff94
        public StartTrigger StartCondition { get; }

        // PORTED_RVA: 0x5dfff9c
        public EncounterLifetimeDescription(IDictionary<string, object> descrNode)
        {
            Duration = descrNode.GetDouble("duration");
            StartCondition = descrNode.GetEnum<StartTrigger>("start_condition")
                .AssertIsTrue("Parameter 'start_condition' must be one of 'location_entered', 'encounter_completed'");
        }
    }
}
