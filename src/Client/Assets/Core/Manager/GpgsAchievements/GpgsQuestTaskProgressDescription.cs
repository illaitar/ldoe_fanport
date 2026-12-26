// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsQuestTaskProgressDescription
using System.Collections.Generic;
using Assets.Core.Models.QuestsNew;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsQuestTaskProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsQuestTaskProgressDescription>
        {
            // PORTED_RVA: 0x5896a3c
            public Tracker(GpgsAchievementDescription achievement, GpgsQuestTaskProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x5896a9c
            protected override void OnInit()
            {
                if (Manager?.Player?.QuestsCollection == null)
                {
                    return;
                }
                Manager.Player.QuestsCollection.TaskCompleted += OnTaskCompleted;
                Manager.Player.QuestsCollection.QuestCompleted += OnQuestCompleted;
            }

            // PORTED_RVA: 0x5896bdc
            protected override void OnRefresh()
            {
                if (IsTaskCompleted())
                {
                    SetProgressAtLeast(1);
                }
            }

            // PORTED_RVA: 0x5896d9c
            protected override void OnDispose()
            {
                if (Manager?.Player?.QuestsCollection == null)
                {
                    return;
                }
                Manager.Player.QuestsCollection.TaskCompleted -= OnTaskCompleted;
                Manager.Player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
            }

            // PORTED_RVA: 0x5896edc
            private void OnTaskCompleted(string questId, string taskId)
            {
                if (Description.QuestId != questId || Description.TaskId != taskId)
                {
                    return;
                }
                SetProgressAtLeast(1);
            }

            // PORTED_RVA: 0x5896f90
            private void OnQuestCompleted(string questId)
            {
                if (Description.QuestId != questId)
                {
                    return;
                }
                Refresh();
            }

            // PORTED_RVA: 0x5896c40
            private bool IsTaskCompleted()
            {
                if (Manager?.References?.QuestCatalog == null)
                {
                    return false;
                }
                if (!Manager.References.QuestCatalog.ContainsTask(Description.QuestId, Description.TaskId))
                {
                    return false;
                }
                if (Manager?.Player?.QuestsCollection == null)
                {
                    return false;
                }
                IQuestInfo questInfo = Manager.Player.QuestsCollection.GetQuestInfo(Description.QuestId);
                return questInfo != null && questInfo.IsTaskCompleted(Description.TaskId);
            }
        }

        // PORTED_RVA: 0x58968f8
        public string QuestId { get; }

        // PORTED_RVA: 0x5896900
        public string TaskId { get; }

        // PORTED_RVA: 0x5896908
        public GpgsQuestTaskProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            QuestId = descrNode.GetString("quest_id", "");
            TaskId = descrNode.GetString("task_id", "");
        }

        // PORTED_RVA: 0x58969d4
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}
