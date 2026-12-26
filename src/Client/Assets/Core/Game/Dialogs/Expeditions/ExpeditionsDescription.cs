// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionsDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionsDescription : Description
    {
        public string ExpeditionsLabelTerm { get; }
        public string ExpeditionsDescriptionTerm { get; }
        public string SyncGlobalTimerId { get; }
        public List<ExpeditionDescription> Expeditions { get; }
        public ExpeditionsRewardsInfoDialogDescription RewardsInfoDialogDescription { get; }
        public ExpeditionsMercenariesPanelDescription MercenariesPanelDescription { get; }
        public IRequirement TakeButtonRequirement { get; }

        // PORTED_RVA: 0x518cb5c
        public ExpeditionsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            ExpeditionsLabelTerm = descrNode.GetString("expedition_label", "");
            ExpeditionsDescriptionTerm = descrNode.GetString("expedition_description", "");
            SyncGlobalTimerId = descrNode.GetString("sync_global_timer_id", "");

            IList<IDictionary<string, object>> expeditionNodes = descrNode.GetNodeList("expeditions");
            Expeditions = new List<ExpeditionDescription>(expeditionNodes.Count);
            foreach (IDictionary<string, object> node in expeditionNodes)
            {
                Expeditions.Add(new ExpeditionDescription(node));
            }

            RewardsInfoDialogDescription = new ExpeditionsRewardsInfoDialogDescription(descrNode.GetNode("rewards_info_dialog"));
            MercenariesPanelDescription = new ExpeditionsMercenariesPanelDescription(descrNode.GetNode("mercenaries_panel"));
            IDictionary<string, object> takeBtnReqNode = descrNode.TryGetNode("take_button_requirement");
            TakeButtonRequirement = FactoryManager.Factory.Build<IRequirement>(takeBtnReqNode.GetString("type", ""), takeBtnReqNode);
        }
    }
}
