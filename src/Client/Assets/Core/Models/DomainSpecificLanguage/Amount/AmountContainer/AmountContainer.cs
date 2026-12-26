// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountContainer.AmountContainer
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountContainer
{
    public class AmountContainer : global::Assets.Core.Models.Description.Description, IAmountContainer, IDescription, IIdentified
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x47f7ef0
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x47f7e74
        public AmountContainer(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _amount = BuildTypedDescription<IAmount>(descrNode);
        }
    }
}
