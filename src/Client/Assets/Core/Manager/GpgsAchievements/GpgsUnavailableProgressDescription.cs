// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsUnavailableProgressDescription
using System.Collections.Generic;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsUnavailableProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsUnavailableProgressDescription>
        {
            // PORTED_RVA: 0x5897cc8
            public Tracker(GpgsAchievementDescription achievement, GpgsUnavailableProgressDescription description)
                : base(achievement, description)
            {
            }
        }

        // PORTED_RVA: 0x5897c5c
        public GpgsUnavailableProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5897c60
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}
