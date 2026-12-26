// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.IsAnyDialogOpenedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class IsAnyDialogOpenedRequirement : Requirement
    {
        // PORTED_RVA: 0x4766e50
        public IsAnyDialogOpenedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4766eb4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.ModelView.DialogsModel.IsAnyDialogOpened;
        }
    }
}
