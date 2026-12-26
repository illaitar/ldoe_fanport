// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ExpandingActsItemDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.Descriptions
{
    public abstract class ExpandingActsItemDescription : Description, IExpandingActsItemDescription
    {
        // PORTED_RVA: 0x52e5fb8
        public IRequirement AccessRequirement { get; }

        // PORTED_RVA: 0x52e5fc0
        public string ChangeStateButtonOpenTerm { get; }

        // PORTED_RVA: 0x52e5fc8
        public string ChangeStateButtonCloseTerm { get; }

        // PORTED_RVA: 0x52e5fd0
        public IList<LockedDescriptionTerm> LockedDescriptionTerms { get; }

        // PORTED_RVA: 0x52e3d58
        protected ExpandingActsItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AccessRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("access_requirement"));
            ChangeStateButtonOpenTerm = descrNode.GetString("change_state_button_open_term", "ui_inventory_open_button");
            ChangeStateButtonCloseTerm = descrNode.GetString("change_state_button_close_term", "ui_close_button");
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("locked_description_terms");
            LockedDescriptionTerms = new List<LockedDescriptionTerm>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                LockedDescriptionTerms.Add(new LockedDescriptionTerm(node));
            }
        }

        // PORTED_RVA: 0x52e6134
        public string GetLockedDescriptionText(IEntity entity, IArguments arguments)
        {
            foreach (LockedDescriptionTerm term in LockedDescriptionTerms)
            {
                if (!term.Requirement.Check(entity, arguments))
                {
                    return term.GetText();
                }
            }
            return string.Empty;
        }
    }
}
