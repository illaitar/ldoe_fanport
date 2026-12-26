// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsCraftRecipeProgressDescription
using System.Collections.Generic;
using Assets.Core.Manager.GameEvents;
using Assets.Core.Manager.GameEvents.Data;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsCraftRecipeProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsCraftRecipeProgressDescription>
        {
            // PORTED_RVA: 0x5894e2c
            public Tracker(GpgsAchievementDescription achievement, GpgsCraftRecipeProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x5894e8c
            protected override void OnInit()
            {
                Manager?.GameEventsManager?.Subscribe(CraftCompletedEventData.Fields.RecipeId, (FilterValue)Description.RecipeId, OnCraftCompleted);
            }

            // PORTED_RVA: 0x589500c
            protected override void OnDispose()
            {
                Manager?.GameEventsManager?.Unsubscribe(CraftCompletedEventData.Fields.RecipeId, (FilterValue)Description.RecipeId, OnCraftCompleted);
            }

            // PORTED_RVA: 0x589515c
            private void OnCraftCompleted(CraftCompletedEventData data)
            {
                SetProgressAtLeast(1);
            }
        }

        // PORTED_RVA: 0x5894d30
        public string RecipeId { get; }

        // PORTED_RVA: 0x5894d38
        public GpgsCraftRecipeProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            RecipeId = descrNode.GetString("recipe_id", "");
        }

        // PORTED_RVA: 0x5894dc4
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}
