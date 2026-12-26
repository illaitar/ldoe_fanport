// PORTED_CLASS: Assets.Core.Models.Ratings.Descriptions.SingleRatingDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Ratings.Descriptions
{
    public class SingleRatingDescription : global::Assets.Core.Models.Description.Description
    {
        public List<float> Percents { get; }
        public List<string> CurveIds { get; }
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5c4a7ac
        public SingleRatingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            Percents = descrNode.GetFloatList("percents");
            CurveIds = descrNode.GetStringList("curve_ids");
        }
    }
}
