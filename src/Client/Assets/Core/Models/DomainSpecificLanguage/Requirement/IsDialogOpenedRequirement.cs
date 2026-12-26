// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.IsDialogOpenedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class IsDialogOpenedRequirement : Requirement
    {
        private readonly string _dialogId;

        // PORTED_RVA: 0x4767190
        public IsDialogOpenedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _dialogId = descrNode.GetString("dialog_id", "");
        }

        // PORTED_RVA: 0x4767240
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.ModelView.DialogsModel.IsDialogOpen(_dialogId);
        }
    }
}
