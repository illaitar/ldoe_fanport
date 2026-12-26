// PORTED_CLASS: Assets.Core.Models.Companions.CompanionLevelDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionLevelDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x44f74c4
        public IPrice Price { get; }

        // PORTED_RVA: 0x44f74cc
        public IReadOnlyDictionary<string, double> Stats { get; }

        // PORTED_RVA: 0x44f719c
        public CompanionLevelDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Price = BuildTypedDescription<IPrice>(descrNode.TryGetNode("price"));
            Stats = new Dictionary<string, double>(descrNode.GetDictionaryStringDouble("stats"));
        }
    }
}
