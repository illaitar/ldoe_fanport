// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsCraftCompletedEventSourceDescription
namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsCraftCompletedEventSourceDescription : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventSourceDescription
    {
        private sealed class Tracker : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventTrackerBase<global::Assets.Core.Manager.GpgsGameStats.GpgsCraftCompletedEventSourceDescription>
        {
            // PORTED_RVA: 0x5867f90
            public Tracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription gameStatEvent, global::Assets.Core.Manager.GpgsGameStats.GpgsCraftCompletedEventSourceDescription description)
                : base(gameStatEvent, description)
            {
            }

            // PORTED_RVA: 0x58680c8
            protected override void OnInit()
            {
                Manager?.GameEventsManager?.Subscribe<global::Assets.Core.Manager.GameEvents.Data.CraftCompletedEventData>(OnCraftCompleted);
            }

            // PORTED_RVA: 0x5868180
            protected override void OnDispose()
            {
                Manager?.GameEventsManager?.Unsubscribe<global::Assets.Core.Manager.GameEvents.Data.CraftCompletedEventData>(OnCraftCompleted);
            }

            // PORTED_RVA: 0x5868238
            private void OnCraftCompleted(global::Assets.Core.Manager.GameEvents.Data.CraftCompletedEventData data)
            {
                global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder builder = NewEvent();
                builder.Add(RecipeIdProperty, data.RecipeId);
                Report(builder);
            }
        }

        private const string RecipeIdProperty = "recipe_id";

        // PORTED_RVA: 0x5867ff0
        private static readonly global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[] DeclaredProperties = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[]
        {
            new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty(RecipeIdProperty, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.String),
        };

        // PORTED_RVA: 0x5867ecc
        public override global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty> Properties => DeclaredProperties;

        // PORTED_RVA: 0x5867f24
        public GpgsCraftCompletedEventSourceDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5867f28
        public override global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker CreateTracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription description)
        {
            return new global::Assets.Core.Manager.GpgsGameStats.GpgsCraftCompletedEventSourceDescription.Tracker(description, this);
        }
    }
}
