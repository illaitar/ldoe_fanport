// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationDealViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public sealed class InvestigationDealViewDescription : RewardedInvestigationItemViewDescription
    {
        // PORTED_RVA: 0x4f8b5a0
        public IRequirement TimeAvailabilityRequirement { get; }

        // PORTED_RVA: 0x4f8b5a8
        public IRequirement OrderAvailabilityRequirement { get; }

        // PORTED_RVA: 0x4f8b5b0
        public IRequirement ReadyToCompleteRequirement { get; }

        // PORTED_RVA: 0x4f8b5b8
        public IList<string> PagesDescriptionTerms { get; }

        // PORTED_RVA: 0x4f8b5c0
        public IList<string> QuestOrderedIds { get; }

        // PORTED_RVA: 0x4f8b5c8
        public string TimeUnavailableTerm { get; }

        // PORTED_RVA: 0x4f8b5d0
        public string OrderUnavailableTerm { get; }

        // PORTED_RVA: 0x4f8b5d8
        public string PageScrollSound { get; }

        // PORTED_RVA: 0x4f8b5e0
        public string WeekTerm { get; }

        // PORTED_RVA: 0x4f8b5e8
        public string CaseTerm { get; }

        // PORTED_RVA: 0x4f8b5f0
        public IDictionary<string, InvestigationQuestViewDescription> QuestsViewDescriptions { get; }

        // PORTED_RVA: 0x4f89cf0
        public InvestigationDealViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            QuestsViewDescriptions = new Dictionary<string, InvestigationQuestViewDescription>();
            TimeAvailabilityRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("time_availability_requirement"));
            OrderAvailabilityRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("order_availability_requirement"));
            ReadyToCompleteRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("ready_to_complete_requirement"));
            PagesDescriptionTerms = descrNode.GetStringList("pages_description_terms");
            QuestOrderedIds = descrNode.GetStringList("quests_order");
            TimeUnavailableTerm = descrNode.GetString("time_unavailable_term", string.Empty);
            OrderUnavailableTerm = descrNode.GetString("order_unavailable_term", string.Empty);
            WeekTerm = descrNode.GetString("week_term", string.Empty);
            CaseTerm = descrNode.GetString("case_term", string.Empty);
            PageScrollSound = descrNode.GetString("page_scroll_sound", string.Empty);

            foreach (KeyValuePair<string, object> entry in descrNode.GetNode("quests"))
            {
                QuestsViewDescriptions.Add(entry.Key, new InvestigationQuestViewDescription(entry.Key, (IDictionary<string, object>)entry.Value));
            }
        }
    }
}
