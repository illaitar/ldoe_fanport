// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.QuestMapRadiusComponentDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class QuestMapRadiusComponentDescription : MapRadiusComponentDescription
    {
        // PORTED_RVA: 0x5fb6a40
        public string QuestId { get; }

        // PORTED_RVA: 0x5fb6a48
        public string TaskId { get; }

        // PORTED_RVA: 0x5fb6a50
        public QuestMapRadiusComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            QuestId = descrNode.GetString("quest_id", string.Empty);
            TaskId = descrNode.GetString("task_id", string.Empty);
        }
    }
}
