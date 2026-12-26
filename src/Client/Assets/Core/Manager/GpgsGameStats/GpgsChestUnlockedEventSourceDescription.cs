// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsChestUnlockedEventSourceDescription
namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsChestUnlockedEventSourceDescription : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventSourceDescription
    {
        private sealed class Tracker : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventTrackerBase<global::Assets.Core.Manager.GpgsGameStats.GpgsChestUnlockedEventSourceDescription>
        {
            // PORTED_RVA: 0x5867b48
            public Tracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription gameStatEvent, global::Assets.Core.Manager.GpgsGameStats.GpgsChestUnlockedEventSourceDescription description)
                : base(gameStatEvent, description)
            {
            }

            // PORTED_RVA: 0x5867c80
            protected override void OnInit()
            {
                Manager?.GameEventsManager?.Subscribe<global::Assets.Core.Manager.GameEvents.Data.ChestStateChangedEventData>(OnChestStateChanged);
            }

            // PORTED_RVA: 0x5867d38
            protected override void OnDispose()
            {
                Manager?.GameEventsManager?.Unsubscribe<global::Assets.Core.Manager.GameEvents.Data.ChestStateChangedEventData>(OnChestStateChanged);
            }

            // PORTED_RVA: 0x5867df0
            private void OnChestStateChanged(global::Assets.Core.Manager.GameEvents.Data.ChestStateChangedEventData data)
            {
                if (!Description.ShouldReport(data.OldState, data.NewState))
                {
                    return;
                }

                global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder builder = NewEvent();
                builder.Add(ContainerIdProperty, data.EntityId);
                Report(builder);
            }
        }

        private const string ContainerIdProperty = "container_id";

        // PORTED_RVA: 0x5867ba8
        private static readonly global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[] DeclaredProperties = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[]
        {
            new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty(ContainerIdProperty, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.String),
        };

        // PORTED_RVA: 0x5867a74
        public override global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty> Properties => DeclaredProperties;

        // PORTED_RVA: 0x5867acc
        public GpgsChestUnlockedEventSourceDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5867ad0
        public bool ShouldReport(global::LdoeClient.Models.Battle.ChestState oldState, global::LdoeClient.Models.Battle.ChestState newState)
        {
            return oldState != global::LdoeClient.Models.Battle.ChestState.Unlocked && newState == global::LdoeClient.Models.Battle.ChestState.Unlocked;
        }

        // PORTED_RVA: 0x5867ae0
        public override global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker CreateTracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription description)
        {
            return new global::Assets.Core.Manager.GpgsGameStats.GpgsChestUnlockedEventSourceDescription.Tracker(description, this);
        }
    }
}
