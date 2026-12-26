// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.OnQuestLocationRequirement
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class OnQuestLocationRequirement : Requirement
    {
        // PORTED_RVA: 0x476b324
        public string Quest { get; }

        // PORTED_RVA: 0x476b32c
        public OnQuestLocationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Quest = descrNode.GetString("quest", "");
        }

        // PORTED_RVA: 0x476b3dc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (!entity.Get<QuestsCollection>("quests_new").ActiveQuests.TryGetValue(Quest, out IQuest quest))
            {
                return false;
            }
            return quest.GetActiveTasks().Any(task => task.CheckLocation());
        }
    }
}
