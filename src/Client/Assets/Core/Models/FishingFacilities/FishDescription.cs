// PORTED_CLASS: Assets.Core.Models.FishingFacilities.FishDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.FishingFacilities
{
    public class FishDescription : global::Assets.Core.Models.Description.Description
    {
        public int Volume { get; }
        public IAmount Weight { get; }
        public IAmount MaxCount { get; }
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5dd33d4
        public FishDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Volume = descrNode.GetInt("volume", 0);
            Weight = BuildTypedDescription<IAmount>(descrNode.GetValue("weight", (object)0));
            MaxCount = BuildTypedDescription<IAmount>(descrNode.GetValue("max_count", (object)0));
            Requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
        }
    }
}
