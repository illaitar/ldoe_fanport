using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Manager
{
    public sealed class RarityTermsDescription
    {
        public string DefaultRarityTerm { get; }
        public IList<string> TermsPerRarity { get; }

        public RarityTermsDescription(IDictionary<string, object> descrNode)
        {
            TermsPerRarity = descrNode.GetStringList("terms_per_rarity");
            DefaultRarityTerm = descrNode.GetString("default_rarity_term", "");
        }
    }
}
