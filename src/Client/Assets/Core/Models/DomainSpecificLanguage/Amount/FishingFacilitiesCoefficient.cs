// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.FishingFacilitiesCoefficient
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class FishingFacilitiesCoefficient : Amount
    {
        // PORTED_RVA: 0x47d1f08
        public FishingFacilitiesCoefficient(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d1f0c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (arguments == null)
            {
                return 1.0;
            }

            string id = arguments.GetString("fishing_facility_id", string.Empty);
            return entity.Context.References.FishRewardsCalculationDescription.FishingFacilitiesCoefficients.TryGetValue(id, out IAmount amount)
                ? amount.Generate(entity, arguments)
                : 1.0;
        }
    }
}
