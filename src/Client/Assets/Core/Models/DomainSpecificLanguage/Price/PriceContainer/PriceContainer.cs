// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceContainer.PriceContainer
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.PriceContainer
{
    public class PriceContainer : global::Assets.Core.Models.Description.Description, IPriceContainer, IDescription, IIdentified
    {
        private readonly IPrice _price;

        // PORTED_RVA: 0x4516824
        public IPrice Price => _price;

        // PORTED_RVA: 0x45167a8
        public PriceContainer(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _price = BuildTypedDescription<IPrice>(descrNode);
        }
    }
}
