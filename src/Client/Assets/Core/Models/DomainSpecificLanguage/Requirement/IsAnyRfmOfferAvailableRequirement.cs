// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.IsAnyRfmOfferAvailableRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Rfm;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class IsAnyRfmOfferAvailableRequirement : Requirement
    {
        // PORTED_RVA: 0x4766f6c
        public IsAnyRfmOfferAvailableRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4766fd0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<RfmOfferModel>("rfm_offer").ActiveOffers.Count > 0;
        }
    }
}
