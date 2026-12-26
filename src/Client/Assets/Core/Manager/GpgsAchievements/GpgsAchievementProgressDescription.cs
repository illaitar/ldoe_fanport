// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAchievementProgressDescription
using System.Collections.Generic;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal abstract class GpgsAchievementProgressDescription : IGpgsAchievementProgressDescription, ITyped
    {
        // PORTED_RVA: 0x588eb1c
        public string Type { get; }

        // PORTED_RVA: 0x588eb24
        public bool Retroactive { get; }

        // PORTED_RVA: 0x588eb2c
        protected GpgsAchievementProgressDescription(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", "");
            Retroactive = descrNode.GetBool("retroactive", false);
        }

        public abstract IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement);
    }
}
