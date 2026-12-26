// PORTED_CLASS: Assets.Core.Models.FishingFacilities.FishRewards.FishRewardsCalculationDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.FishingFacilities.FishRewards
{
    public class FishRewardsCalculationDescription : global::Assets.Core.Models.Description.Description
    {
        public Descriptions<IAmount> FishingFacilitiesCoefficients { get; }
        public Descriptions<FishRaritiesDescription> Fish { get; }

        // PORTED_RVA: 0x5dd40a4
        public FishRewardsCalculationDescription(IDictionary<string, object> descrNode) : base("", descrNode)
        {
            FishingFacilitiesCoefficients = new Descriptions<IAmount>();
            IDictionary<string, object> coeffNode = descrNode.GetNode("fishing_facilities_coefficients");
            foreach (string key in coeffNode.Keys)
            {
                FishingFacilitiesCoefficients.Add(key, BuildTypedDescription<IAmount>(coeffNode.GetValue(key, (object)0)));
            }

            Fish = new Descriptions<FishRaritiesDescription>();
            IDictionary<string, object> fishNode = descrNode.GetNode("fish");
            foreach (KeyValuePair<string, object> pair in fishNode)
            {
                Fish.Add(pair.Key, new FishRaritiesDescription(pair.Key, (IDictionary<string, object>)pair.Value));
            }
        }
    }
}
