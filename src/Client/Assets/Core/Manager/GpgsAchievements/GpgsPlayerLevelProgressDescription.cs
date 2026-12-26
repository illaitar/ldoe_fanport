// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsPlayerLevelProgressDescription
using System.Collections.Generic;
using Assets.Core.Models.Resources;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsPlayerLevelProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsPlayerLevelProgressDescription>
        {
            private IExperienceResource _experienceResource;

            // PORTED_RVA: 0x5895e58
            public Tracker(GpgsAchievementDescription achievement, GpgsPlayerLevelProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x5895eb8
            protected override void OnInit()
            {
                _experienceResource = GetExperienceResource();
                if (_experienceResource == null)
                {
                    return;
                }
                _experienceResource.LevelChanged += OnPlayerLevelChanged;
            }

            // PORTED_RVA: 0x5896104
            protected override void OnRefresh()
            {
                IExperienceResource experienceResource = _experienceResource ?? GetExperienceResource();
                if (experienceResource == null)
                {
                    return;
                }
                SetProgressAtLeast(experienceResource.CurrentLevelIndex + 1);
            }

            // PORTED_RVA: 0x58961e4
            protected override void OnDispose()
            {
                if (_experienceResource == null)
                {
                    return;
                }
                _experienceResource.LevelChanged -= OnPlayerLevelChanged;
                _experienceResource = null;
            }

            // PORTED_RVA: 0x5895fd0
            private IExperienceResource GetExperienceResource()
            {
                if (Manager?.Player?.Resources == null)
                {
                    return null;
                }
                if (Manager.Player.Resources.TryGetValue("experience", out IResource resource))
                {
                    return resource as IExperienceResource;
                }
                return null;
            }

            // PORTED_RVA: 0x58962f8
            private void OnPlayerLevelChanged(IResource resource, int oldLevel, int newLevel)
            {
                if (resource.Id != "experience")
                {
                    return;
                }
                SetProgressAtLeast(newLevel + 1);
            }
        }

        // PORTED_RVA: 0x5895dec
        public GpgsPlayerLevelProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5895df0
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}
