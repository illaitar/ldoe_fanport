// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationQuestViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public sealed class InvestigationQuestViewDescription : RewardedInvestigationItemViewDescription
    {
        // PORTED_RVA: 0x4f8bc6c
        public IRequirement ShowRequirement { get; }

        // PORTED_RVA: 0x4f8bc74
        public IRequirement EnableRequirement { get; }

        // PORTED_RVA: 0x4f8bc7c
        public string TaskTerm { get; }

        // PORTED_RVA: 0x4f8bc84
        public int TaskCount { get; }

        // PORTED_RVA: 0x4f89b8c
        public InvestigationQuestViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TaskTerm = descrNode.GetString("task_term", string.Empty);
            TaskCount = descrNode.GetInt("task_count", 0);
            ShowRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("show_requirement"));
            EnableRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("enable_requirement"));
        }
    }
}
