// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsResourceGatheredEventSourceDescription
namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsResourceGatheredEventSourceDescription : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventSourceDescription
    {
        private sealed class Tracker : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventTrackerBase<global::Assets.Core.Manager.GpgsGameStats.GpgsResourceGatheredEventSourceDescription>
        {
            // PORTED_RVA: 0x588e1f8
            public Tracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription gameStatEvent, global::Assets.Core.Manager.GpgsGameStats.GpgsResourceGatheredEventSourceDescription description)
                : base(gameStatEvent, description)
            {
            }

            // PORTED_RVA: 0x588e380
            protected override void OnInit()
            {
                Manager?.GameEventsManager?.Subscribe<global::Assets.Core.Manager.GameEvents.Data.ResourceGatheredEventData>(OnResourceGathered);
            }

            // PORTED_RVA: 0x588e438
            protected override void OnDispose()
            {
                Manager?.GameEventsManager?.Unsubscribe<global::Assets.Core.Manager.GameEvents.Data.ResourceGatheredEventData>(OnResourceGathered);
            }

            // PORTED_RVA: 0x588e4f0
            private void OnResourceGathered(global::Assets.Core.Manager.GameEvents.Data.ResourceGatheredEventData data)
            {
                if (!Description.TryGetAmount(data.Amount, out long amount))
                {
                    return;
                }

                global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder builder = NewEvent().Add(GatherObjectIdProperty, data.ResourceId).Add(AmountProperty, amount);
                Report(builder);
            }
        }

        private const string GatherObjectIdProperty = "gather_object_id";
        private const string AmountProperty = "amount";

        // PORTED_RVA: 0x588e258
        private static readonly global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[] DeclaredProperties = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[]
        {
            new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty(GatherObjectIdProperty, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.String),
            new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty(AmountProperty, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.Int64),
        };

        // PORTED_RVA: 0x588e11c
        public override global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty> Properties => DeclaredProperties;

        // PORTED_RVA: 0x588e174
        public GpgsResourceGatheredEventSourceDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x588e17c
        public bool TryGetAmount(int gatheredAmount, out long amount)
        {
            amount = gatheredAmount;
            return gatheredAmount > 0;
        }

        // PORTED_RVA: 0x588e190
        public override global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker CreateTracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription description)
        {
            return new global::Assets.Core.Manager.GpgsGameStats.GpgsResourceGatheredEventSourceDescription.Tracker(description, this);
        }
    }
}
