// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsPlayerLevelEventSourceDescription
namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsPlayerLevelEventSourceDescription : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventSourceDescription
    {
        private sealed class Tracker : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventTrackerBase<global::Assets.Core.Manager.GpgsGameStats.GpgsPlayerLevelEventSourceDescription>
        {
            private global::Assets.Core.Models.Resources.IExperienceResource _experienceResource;

            // PORTED_RVA: 0x588d610
            public Tracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription gameStatEvent, global::Assets.Core.Manager.GpgsGameStats.GpgsPlayerLevelEventSourceDescription description)
                : base(gameStatEvent, description)
            {
            }

            // PORTED_RVA: 0x588d748
            protected override void OnInit()
            {
                _experienceResource = GetExperienceResource();
                if (_experienceResource == null)
                {
                    return;
                }

                _experienceResource.LevelChanged += OnLevelChanged;
                ReportLevel(_experienceResource.CurrentLevelIndex + 1);
            }

            // PORTED_RVA: 0x588dad8
            protected override void OnDispose()
            {
                if (_experienceResource == null)
                {
                    return;
                }

                _experienceResource.LevelChanged -= OnLevelChanged;
                _experienceResource = null;
            }

            // PORTED_RVA: 0x588d8d8
            private global::Assets.Core.Models.Resources.IExperienceResource GetExperienceResource()
            {
                if (Manager?.Player?.Resources == null)
                {
                    return null;
                }

                if (Manager.Player.Resources.TryGetValue("experience", out global::Assets.Core.Models.Resources.IResource resource))
                {
                    return resource as global::Assets.Core.Models.Resources.IExperienceResource;
                }

                return null;
            }

            // PORTED_RVA: 0x588dbec
            private void OnLevelChanged(global::Assets.Core.Models.Resources.IResource resource, int oldLevel, int newLevel)
            {
                if (resource.Id != "experience")
                {
                    return;
                }

                ReportLevel(newLevel + 1);
            }

            // PORTED_RVA: 0x588da0c
            private void ReportLevel(int level)
            {
                if (!Description.TryAcceptLevel(level))
                {
                    return;
                }

                global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder builder = NewEvent().Add(CurrentProgressProperty, (long)level);
                Report(builder);
            }
        }

        private const string CurrentProgressProperty = "currentProgress";

        // PORTED_RVA: 0x588d670
        private static readonly global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[] DeclaredProperties = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[]
        {
            new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty(CurrentProgressProperty, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.Int64),
        };

        private int _lastReportedLevel = int.MinValue;

        // PORTED_RVA: 0x588d524
        public override global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty> Properties => DeclaredProperties;

        // PORTED_RVA: 0x588d57c
        public GpgsPlayerLevelEventSourceDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x588d58c
        public bool TryAcceptLevel(int level)
        {
            if (_lastReportedLevel == level)
            {
                return false;
            }

            _lastReportedLevel = level;
            return true;
        }

        // PORTED_RVA: 0x588d5a8
        public override global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker CreateTracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription description)
        {
            return new global::Assets.Core.Manager.GpgsGameStats.GpgsPlayerLevelEventSourceDescription.Tracker(description, this);
        }
    }
}
