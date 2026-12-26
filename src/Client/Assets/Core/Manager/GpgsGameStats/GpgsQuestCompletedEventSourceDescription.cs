// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsQuestCompletedEventSourceDescription
namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsQuestCompletedEventSourceDescription : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventSourceDescription
    {
        private sealed class Tracker : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventTrackerBase<global::Assets.Core.Manager.GpgsGameStats.GpgsQuestCompletedEventSourceDescription>
        {
            // PORTED_RVA: 0x588dda0
            public Tracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription gameStatEvent, global::Assets.Core.Manager.GpgsGameStats.GpgsQuestCompletedEventSourceDescription description)
                : base(gameStatEvent, description)
            {
            }

            // PORTED_RVA: 0x588ded8
            protected override void OnInit()
            {
                if (Manager?.Player?.QuestsCollection != null)
                {
                    Manager.Player.QuestsCollection.QuestCompleted += OnQuestCompleted;
                }
            }

            // PORTED_RVA: 0x588dfa8
            protected override void OnDispose()
            {
                if (Manager?.Player?.QuestsCollection != null)
                {
                    Manager.Player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
                }
            }

            // PORTED_RVA: 0x588e078
            private void OnQuestCompleted(string questId)
            {
                global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder builder = NewEvent().Add(QuestIdProperty, questId);
                Report(builder);
            }
        }

        private const string QuestIdProperty = "quest_id";

        // PORTED_RVA: 0x588de00
        private static readonly global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[] DeclaredProperties = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[]
        {
            new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty(QuestIdProperty, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.String),
        };

        // PORTED_RVA: 0x588dcd8
        public override global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty> Properties => DeclaredProperties;

        // PORTED_RVA: 0x588dd30
        public GpgsQuestCompletedEventSourceDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x588dd38
        public override global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker CreateTracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription description)
        {
            return new global::Assets.Core.Manager.GpgsGameStats.GpgsQuestCompletedEventSourceDescription.Tracker(description, this);
        }
    }
}
