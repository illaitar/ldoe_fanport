// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAchievementDebugInfo
using System;

namespace Assets.Core.Manager.GpgsAchievements
{
    public readonly struct GpgsAchievementDebugInfo
    {
        public readonly string Id;
        public readonly string GpgsId;
        public readonly string GpgsType;
        public readonly int Target;
        public readonly int Progress;
        public readonly int Steps;
        public readonly int ReportedSteps;
        public readonly string ProgressType;
        public readonly bool Retroactive;

        // PORTED_RVA: 0x588e6b0
        public bool IsComplete => Target > 0 && Steps >= Target;

        // PORTED_RVA: 0x588e6d4
        public bool HasGpgsId => !string.IsNullOrEmpty(GpgsId);

        // PORTED_RVA: 0x588e61c
        public GpgsAchievementDebugInfo(string id, string gpgsId, string gpgsType, int target, int progress, int steps, int reportedSteps, string progressType, bool retroactive)
        {
            Id = id;
            GpgsId = gpgsId;
            GpgsType = gpgsType;
            Target = target;
            Progress = progress;
            Steps = steps;
            ReportedSteps = reportedSteps;
            ProgressType = progressType;
            Retroactive = retroactive;
        }
    }
}
