// PORTED_CLASS: Assets.Core.Models.Ratings.Descriptions.SingleRatingVariantsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Ratings.Descriptions
{
    public class SingleRatingVariantsDescription : global::Assets.Core.Models.Description.Description
    {
        public Dictionary<string, IAmount> Weights { get; }
        public Descriptions<SingleRatingDescription> Variants { get; }

        // PORTED_RVA: 0x5c4a8d0
        public SingleRatingVariantsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Weights = new Dictionary<string, IAmount>();
            foreach (KeyValuePair<string, object> pair in descrNode.GetNode("weights"))
            {
                Weights.Add(pair.Key, BuildTypedDescription<IAmount>(pair.Value));
            }
            Variants = CreateDescriptions<SingleRatingDescription>(descrNode.GetNode("variants"));
        }
    }
}
