// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeQuestStateCondition
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeQuestStateCondition : TypedDescription, IBehaviourConditionDescription
    {
        public string QuestId;
        public QuestNodeState State;

        // PORTED_RVA: 0x4a47958
        public BehaviourNodeQuestStateCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            State = (QuestNodeState)descrNode.GetInt("state", 0);
            QuestId = descrNode.GetString("quest", "");
        }

        // PORTED_RVA: 0x4a47a48
        public bool Check(Player player)
        {
            if (player.QuestsCollection.TryGetActiveQuest(QuestId, out IQuest quest))
            {
                return quest.State == State;
            }

            return false;
        }
    }
}
