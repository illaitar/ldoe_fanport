// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeQuestTaskStateCondition
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeQuestTaskStateCondition : TypedDescription, IBehaviourConditionDescription
    {
        public string QuestId;
        public string TaskId;
        public TaskState State;

        // PORTED_RVA: 0x4a47b34
        public BehaviourNodeQuestTaskStateCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            State = (TaskState)descrNode.GetInt("state", 0);
            QuestId = descrNode.GetString("quest", "");
            TaskId = descrNode.GetString("task", "");
        }

        // PORTED_RVA: 0x4a47c64
        public bool Check(Player player)
        {
            if (!player.QuestsCollection.TryGetActiveQuest(QuestId, out IQuest quest))
            {
                return false;
            }

            if (!quest.Tasks.TryGetValue(TaskId, out ITask task))
            {
                return false;
            }

            return task.State == State;
        }
    }
}
