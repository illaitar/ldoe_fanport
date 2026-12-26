// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsQuestCompletedProgressDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsQuestCompletedProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsQuestCompletedProgressDescription>
        {
            // PORTED_RVA: 0x58964f8
            public Tracker(GpgsAchievementDescription achievement, GpgsQuestCompletedProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x5896558
            protected override void OnInit()
            {
                if (Manager?.Player?.QuestsCollection == null)
                {
                    return;
                }
                Manager.Player.QuestsCollection.QuestCompleted += OnQuestCompleted;
            }

            // PORTED_RVA: 0x5896628
            protected override void OnRefresh()
            {
                if (IsQuestComplete())
                {
                    SetProgressAtLeast(1);
                }
            }

            // PORTED_RVA: 0x58967a0
            protected override void OnDispose()
            {
                if (Manager?.Player?.QuestsCollection == null)
                {
                    return;
                }
                Manager.Player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
            }

            // PORTED_RVA: 0x5896870
            private void OnQuestCompleted(string questId)
            {
                if (Description.QuestId != questId)
                {
                    return;
                }
                SetProgressAtLeast(1);
            }

            // PORTED_RVA: 0x589668c
            private bool IsQuestComplete()
            {
                if (Manager?.References?.QuestCatalog == null)
                {
                    return false;
                }
                if (!Manager.References.QuestCatalog.Contains(Description.QuestId))
                {
                    return false;
                }
                return Manager?.Player?.QuestsCollection?.IsQuestComplete(Description.QuestId) == true;
            }
        }

        // PORTED_RVA: 0x58963fc
        public string QuestId { get; }

        // PORTED_RVA: 0x5896404
        public GpgsQuestCompletedProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            QuestId = descrNode.GetString("quest_id", "");
        }

        // PORTED_RVA: 0x5896490
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}
