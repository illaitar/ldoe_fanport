// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RfmOfferAvailableRequirement
using System.Linq;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class RfmOfferAvailableRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _offerId;

        // PORTED_RVA: 0x4776870
        public RfmOfferAvailableRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _offerId = global::Extensions.RawNodeExtension.GetString(descrNode, "offer_id", string.Empty);
        }

        // PORTED_RVA: 0x4776920
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return entity.Get<global::Assets.Core.Models.Rfm.RfmOfferModel>("rfm_offer").ActiveOffers.Contains(_offerId);
        }
    }
}
